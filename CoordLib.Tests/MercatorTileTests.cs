using System;
using System.Drawing;

using CoordLib.MercatorTiles;

namespace CoordLib.Tests
{
    /// <summary>
    /// Golden-value tests for the MercatorTiles primitives (MapPixel, TileXY, Projection,
    /// TileOp) - Quad items excluded. All tests lock down current behavior as a
    /// safety net for upcoming fixes. Two are regression tests for bugs that
    /// have since been fixed:
    ///   - TestTileBottomCornerMapPixels  (RightBottom/LeftBottom corner-swap bug)
    ///   - TestWrapFarNegativeCoordinates (Wrap broke for coordinates below -mapSize)
    ///
    /// NOTE: the tile system here starts at zoom 1 (Projection.MinZoom = 1), where the
    /// map is already 2x2 tiles (512x512 px). Golden values use zoom 1 accordingly.
    /// </summary>
    [TestClass]
    public class MercatorTileTests
    {
        #region TileXY corner MapPixels (regression: corners were swapped, now fixed)

        [TestMethod]
        public void TestTileCornerMapPixels()
        {
            // tile (1,2) at 256px tiles -> left/top corner at (256, 512)
            var tile = new TileXY( 1, 2 );

            Assert.AreEqual( new MapPixel( 256, 512 ), tile.LeftTopMapPixel );
            Assert.AreEqual( new MapPixel( 512, 512 ), tile.RightTopMapPixel );
        }

        [TestMethod]
        public void TestTileBottomCornerMapPixels()
        {
            // Regression test for the former corner-swap bug (RightBottomMapPixel used to
            // return TileOp.TileLbMapPixel and vice versa). Kept in a separate test so a
            // regression here does not mask the other corner checks.
            var tile = new TileXY( 1, 2 );

            Assert.AreEqual( new MapPixel( 512, 768 ), tile.RightBottomMapPixel );
            Assert.AreEqual( new MapPixel( 256, 768 ), tile.LeftBottomMapPixel );

            // cross-check: bottom-right must equal left/top offset by one tile
            Assert.AreEqual( tile.LeftTopMapPixel.OffsetCopy( 256, 256 ), tile.RightBottomMapPixel );
        }

        #endregion

        #region TileXY Wrap / Offset (KNOWN BUG: negative coords below -dim)

        [TestMethod]
        public void TestWrapCoordinates()
        {
            // zoom 2 -> map is 4x4 tiles; (-1,-1) should wrap to (3,3)
            var t = new TileXY( -1, -1 );
            t.Wrap( 2 );
            Assert.AreEqual( 3, t.X );
            Assert.AreEqual( 3, t.Y );

            // Offset wraps around as well: (0,0) offset by (-1,-1) at zoom 2 -> (3,3)
            var t3 = new TileXY( 0, 0 );
            t3.Offset( -1, -1, 2 );
            Assert.AreEqual( 3, t3.X );
            Assert.AreEqual( 3, t3.Y );

            // positive wrap still works: (5,5) at zoom 2 -> (1,1)
            var t4 = new TileXY( 5, 5 );
            t4.Wrap( 2 );
            Assert.AreEqual( 1, t4.X );
            Assert.AreEqual( 1, t4.Y );
        }

        [TestMethod]
        public void TestWrapFarNegativeCoordinates()
        {
            // Regression test for the former Wrap bug: it added dim only once before %, so
            // values below -dim stayed negative (C# % keeps the sign of the dividend,
            // (-5) % 4 == -1). Kept separate so a regression here does not mask the
            // other wrap checks.
            var t2 = new TileXY( -5, -5 );
            t2.Wrap( 2 );
            Assert.AreEqual( 3, t2.X );
            Assert.AreEqual( 3, t2.Y );
        }

        #endregion

        #region Projection golden values and round trip

        [TestMethod]
        public void TestProjectionGoldenValues()
        {
            // zoom 1 -> map is 512x512 px (2x2 tiles); equator/prime meridian is the center
            Assert.AreEqual( new Point( 256, 256 ), Projection.LatLonToMapPixel( 0, 0, 1 ) );

            // left edge (lon -180) maps to x=0
            Assert.AreEqual( new Point( 0, 256 ), Projection.LatLonToMapPixel( 0, -180, 1 ) );

            // right edge (lon 180) is clipped to the last pixel (mapSize-1 = 511)
            Assert.AreEqual( new Point( 511, 256 ), Projection.LatLonToMapPixel( 0, 180, 1 ) );

            // latitudes are clipped to +-85.05112878 (Web Mercator limit)
            var north = Projection.LatLonToMapPixel( 90, 0, 1 );
            var south = Projection.LatLonToMapPixel( -90, 0, 1 );
            Assert.AreEqual( 0, north.Y );
            Assert.AreEqual( 511, south.Y );

            // map pixel size is 256 * 2^zoom per side (long arithmetic: Size.Width is int
            // and would overflow if MaxZoom were ever raised above 22)
            for ( ushort zoom = 1; zoom <= Projection.MaxZoom; zoom++ )
            {
                var size = Projection.MapPixelSize( zoom );
                Assert.AreEqual( 256L << (int)zoom, size.Width, $"width mismatch at zoom {zoom}" );
                Assert.AreEqual( 256L << (int)zoom, size.Height, $"height mismatch at zoom {zoom}" );
            }
        }

        [TestMethod]
        public void TestZoomGuard()
        {
            // zoom 0 does not exist in the Bing tile scheme -> must throw
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => Projection.MapPixelSize( 0 ) );
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => Projection.MapMaxTileXY( 0 ) );

            // above MaxZoom the int math would overflow silently -> must throw
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => Projection.MapPixelSize( Projection.MaxZoom + 1 ) );
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => Projection.MapMaxTileXY( Projection.MaxZoom + 1 ) );

            // TileXY.Wrap must keep enforcing the zoom guard as well
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => new TileXY( 0, 0 ).Wrap( 0 ) );
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => new TileXY( 0, 0 ).Wrap( Projection.MaxZoom + 1 ) );

            // valid bounds work and do not overflow
            Assert.AreEqual( new Size( 512, 512 ), Projection.MapPixelSize( Projection.MinZoom ) );
            Assert.AreEqual( new Size( 256 << Projection.MaxZoom, 256 << Projection.MaxZoom ),
                             Projection.MapPixelSize( Projection.MaxZoom ) );
            Assert.AreEqual( new Point( (1 << Projection.MaxZoom) - 1, (1 << Projection.MaxZoom) - 1 ),
                             Projection.MapMaxTileXY( Projection.MaxZoom ) );
        }

        [TestMethod]
        public void TestProjectionRoundTrip()
        {
            // MapPixelToLatLon(LatLonToMapPixel(p)) must return (approximately) p
            var samples = new (double lat, double lon, ushort zoom)[]
            {
                ( 0, 0, 1 ),
                ( 52.52, 13.4, 15 ),      // Berlin
                ( 40.71, -74.01, 10 ),    // New York
                ( -33.87, 151.21, 12 ),   // Sydney
                ( 64.1, -21.9, 8 ),       // Reykjavik
                ( 85.0, 179.9, 20 ),      // near the projection limit
                ( -85.0, -179.9, 5 ),
            };

            foreach ( var (lat, lon, zoom) in samples )
            {
                var pixel = Projection.LatLonToMapPixel( lat, lon, zoom );
                var back = Projection.MapPixelToLatLon( pixel.X, pixel.Y, zoom );

                // one pixel of error at high zoom can be a large degree delta;
                // tolerance scales with zoom: ~360 / mapSize degrees per pixel
                double tolDeg = 360.0 / ( 256.0 * ( 1 << (int)zoom ) ) + 1e-9;

                Assert.AreEqual( lon, back.Lon, tolDeg, $"lon round trip failed for ({lat},{lon}) @ z{zoom}" );
                Assert.AreEqual( lat, back.Lat, tolDeg * 2, $"lat round trip failed for ({lat},{lon}) @ z{zoom}" );
            }
        }

        #endregion

        #region MapPixel -> TileXY and quadrant (golden values)

        [TestMethod]
        public void TestMapPixelToTileXYAndQuadrant()
        {
            // TileOp uses integer floor division (Bing Maps semantics) - pin the boundaries
            Assert.AreEqual( new Point( 0, 0 ), TileOp.MapPixelToTileXY( new Point( 255, 255 ) ) );
            Assert.AreEqual( new Point( 1, 1 ), TileOp.MapPixelToTileXY( new Point( 256, 256 ) ) );
            Assert.AreEqual( new Point( 1, 1 ), TileOp.MapPixelToTileXY( new Point( 257, 300 ) ) );

            // negative pixels must floor (toward -inf), not truncate toward zero:
            // plain C# division would give 0 for -1/256 instead of -1
            Assert.AreEqual( new Point( -1, -1 ), TileOp.MapPixelToTileXY( new Point( -1, -1 ) ) );
            Assert.AreEqual( new Point( -1, -1 ), TileOp.MapPixelToTileXY( new Point( -256, -256 ) ) );
            Assert.AreEqual( new Point( -2, -2 ), TileOp.MapPixelToTileXY( new Point( -257, -257 ) ) );

            // public path through MapPixel must agree
            Assert.AreEqual( new TileXY( 1, 1 ), new MapPixel( 257, 300 ).ToTileXY() );

            // quadrant boundaries within tile (0,0) at zoom 1 (tile spans 0..255 px):
            // the tile center pixel (128,128) belongs to the left/top side (<= comparison)
            Assert.AreEqual( TileQuadrant.LeftTop, TileOp.QuadrantFromMapPixel( new Point( 0, 0 ) ) );
            Assert.AreEqual( TileQuadrant.LeftTop, TileOp.QuadrantFromMapPixel( new Point( 127, 127 ) ) );
            Assert.AreEqual( TileQuadrant.LeftTop, TileOp.QuadrantFromMapPixel( new Point( 128, 128 ) ) );
            Assert.AreEqual( TileQuadrant.RightTop, TileOp.QuadrantFromMapPixel( new Point( 129, 128 ) ) );
            Assert.AreEqual( TileQuadrant.LeftBottom, TileOp.QuadrantFromMapPixel( new Point( 128, 129 ) ) );
            Assert.AreEqual( TileQuadrant.RightBottom, TileOp.QuadrantFromMapPixel( new Point( 200, 200 ) ) );

            // public path through MapPixel must agree
            Assert.AreEqual( TileQuadrant.RightBottom, new MapPixel( 200, 200 ).Quadrant() );
        }

        #endregion

        #region Equality / hash / Empty

        [TestMethod]
        public void TestTileXYEqualityAndHash()
        {
            var a = new TileXY( 1, 2 );
            var b = new TileXY( 1, 2 );
            var c = new TileXY( 2, 1 );

            Assert.IsTrue( a == b );
            Assert.IsFalse( a != b );
            Assert.IsTrue( a.Equals( (object)b ) );
            Assert.AreEqual( a.GetHashCode(), b.GetHashCode() );

            Assert.IsTrue( a != c );
            Assert.IsFalse( a == c );

            Assert.AreEqual( -1, TileXY.Empty.X );
            Assert.AreEqual( -1, TileXY.Empty.Y );
        }

        [TestMethod]
        public void TestMapPixelEqualityAndHash()
        {
            var a = new MapPixel( 1, 2 );
            var b = new MapPixel( 1, 2 );
            var c = new MapPixel( 2, 1 );

            Assert.IsTrue( a == b );
            Assert.IsFalse( a != b );
            Assert.IsTrue( a.Equals( (object)b ) );
            Assert.AreEqual( a.GetHashCode(), b.GetHashCode() );

            Assert.IsTrue( a != c );
            Assert.IsFalse( a == c );

            Assert.AreEqual( -1, MapPixel.Empty.X );
            Assert.AreEqual( -1, MapPixel.Empty.Y );
        }

        #endregion

        #region Resolution golden values

        [TestMethod]
        public void TestResolutionGoldenValues()
        {
            // Web Mercator resolution at the equator, zoom 1:
            // 2*pi*6378137 / (256*2^1) ~= 78271.517 m/px
            const double expected = 78271.517;
            Assert.AreEqual( expected, Projection.MapResolution_mPerPixel( 1, 0 ), 0.001 );

            // per tile = per pixel * 256
            Assert.AreEqual( expected * 256, Projection.MapResolution_mPerTile( 1, 0 ), 0.25 );

            // resolution halves per zoom level
            Assert.AreEqual( Projection.MapResolution_mPerPixel( 1, 0 ) / 2,
                             Projection.MapResolution_mPerPixel( 2, 0 ), 1e-6 );

            // resolution shrinks by cos(lat)
            Assert.AreEqual( Math.Cos( 60 * Math.PI / 180.0 ),
                             Projection.MapResolution_mPerPixel( 1, 60 ) /
                             Projection.MapResolution_mPerPixel( 1, 0 ), 1e-9 );

            // public paths must agree with the projection values
            // (map center at zoom 1 is pixel (256,256) -> lat 0)
            // tolerance >= 1 float ULP at this magnitude (~0.0078) to avoid flakiness
            Assert.AreEqual( (float)expected, new MapPixel( 256, 256 ).Resolution_m( 1 ), 0.01f );

            // tile (0,0) center pixel is (128,128) -> lat ~= 66.5133 deg at zoom 1
            // (golden value from the current MapPixelToLatLon implementation).
            // This pins CURRENT behavior; revisit together with the
            // resolution-semantics review item.
            var tileCenterLat = new TileXY( 0, 0 ).CenterLatLon( 1 ).Lat;
            Assert.AreEqual( 66.5133, tileCenterLat, 0.001 );

            // TileXY.Resolution_m returns the resolution of a single TILE in meters
            // (MapResolution_mPerTile = per-pixel * 256), NOT per pixel.
            // Independent golden value: 78271.517 * 256 * cos(66.5133 deg) ~= 7985685 m.
            // A per-pixel implementation would be off by a factor of 256.
            var tileRes = new TileXY( 0, 0 ).Resolution_m( 1 );
            // tolerance >= 1 float ULP at this magnitude (~0.5) to avoid flakiness
            Assert.AreEqual( 7985685f, tileRes, 2f );
        }

        #endregion
    }

    /// <summary>
    /// Small helper: MapPixel.Offset mutates in place; this returns a copy so tests
    /// can compare without side effects.
    /// </summary>
    internal static class MercatorTileTestExtensions
    {
        public static MapPixel OffsetCopy( this MapPixel p, int dx, int dy )
        {
            var copy = p;
            copy.Offset( dx, dy );
            return copy;
        }
    }
}