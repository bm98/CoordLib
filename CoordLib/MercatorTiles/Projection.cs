using System;
using System.Drawing;

using CoordLib.Extensions;

namespace CoordLib.MercatorTiles
{
  /// <summary>
  /// Web Mercator projection  for Tile based items
  /// 
  /// The projection covers the Earth from −180° to 180° longitude, and 85.05° north and south. 
  /// 
  /// https://en.wikipedia.org/wiki/Web_Mercator_projection
  /// 
  /// PROJCRS["WGS 84 / Pseudo-Mercator",
  ///    BASEGEOGCRS["WGS 84",
  ///        ENSEMBLE["World Geodetic System 1984 ensemble",
  ///            MEMBER["World Geodetic System 1984 (Transit)", ID["EPSG",1166]],
  ///            MEMBER["World Geodetic System 1984 (G730)",    ID["EPSG",1152]],
  ///            MEMBER["World Geodetic System 1984 (G873)",    ID["EPSG",1153]],
  ///            MEMBER["World Geodetic System 1984 (G1150)",   ID["EPSG",1154]],
  ///            MEMBER["World Geodetic System 1984 (G1674)",   ID["EPSG",1155]],
  ///            MEMBER["World Geodetic System 1984 (G1762)",   ID["EPSG",1156]],
  ///            MEMBER["World Geodetic System 1984 (G2139)",   ID["EPSG",1309]],
  ///            ELLIPSOID["WGS 84", 6378137, 298.257223563, LENGTHUNIT["metre", 1, ID["EPSG",9001]], ID["EPSG",7030]],
  ///            ENSEMBLEACCURACY[2], ID["EPSG",6326]],
  ///        ID["EPSG",4326]],
  ///    CONVERSION["Popular Visualisation Pseudo-Mercator",
  ///        METHOD["Popular Visualisation Pseudo Mercator", ID["EPSG",1024]],
  ///        PARAMETER["Latitude of natural origin",  0, ANGLEUNIT["degree", 0.0174532925199433, ID["EPSG",9102]], ID["EPSG",8801]],
  ///        PARAMETER["Longitude of natural origin", 0, ANGLEUNIT["degree", 0.0174532925199433, ID["EPSG",9102]], ID["EPSG",8802]],
  ///        PARAMETER["False easting",               0, LENGTHUNIT["metre", 1,                  ID["EPSG",9001]], ID["EPSG",8806]],
  ///        PARAMETER["False northing",              0, LENGTHUNIT["metre", 1,                  ID["EPSG",9001]], ID["EPSG",8807]],
  ///        ID["EPSG",3856]],
  ///    CS[Cartesian, 2, ID["EPSG",4499]],
  ///    AXIS["Easting (X)", east],
  ///    AXIS["Northing (Y)", north],
  ///    LENGTHUNIT["metre", 1, ID["EPSG",9001]],
  ///    ID["EPSG",3857]]
  /// </summary>
  public static class Projection
  {
    /// <summary>
    /// Minimum Latitude (limited around the S-Pole)
    /// </summary>
    public static readonly double MinLatitude = -85.05112878; // limit around the Pole using the transformation at 0/0 (inv)
    /// <summary>
    /// Maximum Latitude (limited around the N-Pole)
    /// </summary>
    public static readonly double MaxLatitude = 85.05112878;  // limit around the Pole using the transformation at 0/0 
    /// <summary>
    /// Minimum Longitude
    /// </summary>
    public static readonly double MinLongitude = -180.0;
    /// <summary>
    /// Maximum Longitude
    /// </summary>
    public static readonly double MaxLongitude = 180.0;

    /// <summary>
    /// Minimum ZoomLevel
    /// </summary>
    public const ushort MinZoom = 1; // zoom 0 does not exist in the Bing map tile scheme
    /// <summary>
    /// Maximum ZoomLevel
    /// </summary>
    public const ushort MaxZoom = 22; // using 22 here as 23 will not fit the integer anymore for Mappixels size


    /// <summary>
    /// Size of tile
    /// </summary>
    public static Size TileSize => new Size( 256, 256 );

    /// <summary>
    /// Semi-major axis of ellipsoid, in meters
    /// </summary>
    public static double Axis => ConvConsts.EarthRadiusM; //  6378137;

    /// <summary>
    /// Flattening of ellipsoid
    /// </summary>
    public static double Flattening => ConvConsts.EarthFlattening_WGS84; //  f = 1/298.257223563


    /// <summary>
    /// Min. tile in tiles at custom zoom level
    /// </summary>
    public static Point MapMinTileXY( ushort zoom )
    {
      return new Point( 0, 0 );
    }

    /// <summary>
    /// Max. tile in tiles at custom zoom level
    /// </summary>
    /// <param name="zoom">A zoom level</param>
    public static Point MapMaxTileXY( ushort zoom )
    {
      CheckZoom( zoom );
      int xy = 1 << (int)zoom;
      return new Point( xy - 1, xy - 1 );
    }

    /// <summary>
    /// Gets whole Map size in TileXY units
    /// </summary>
    /// <param name="zoom">A zoom level</param>
    /// <returns>A Size of [TileXY]</returns>
    public static Size MapSizeTileXY( ushort zoom )
    {
      int tiles = MapTileCount( zoom );
      return new Size( tiles, tiles );
    }

    /// <summary>
    /// Number of tiles per map side at a zoom level (2^zoom), with zoom validation.
    /// A tile count, independent of the pixel TileSize (256 or 512).
    /// </summary>
    /// <param name="zoom">A zoom level</param>
    public static int MapTileCount( ushort zoom )
    {
      CheckZoom( zoom );
      return 1 << zoom;
    }

    /// <summary>
    /// Returns MapPixel Size of the whole Map at zoom level
    /// </summary>
    /// <param name="zoom">A zoom level</param>
    /// <returns>Size of MapPixels</returns>

    public static Size MapPixelSize( ushort zoom )
    {
      CheckZoom( zoom );

      // direct computation (hot path): avoid the Point/Size churn of MapSizeTileXY.
      // long arithmetic keeps the tile count safe; the (int) cast is valid because
      // MaxZoom=22 with the default 256px tiles yields 2^30 < int.MaxValue.
      // NOTE: if TileSize ever becomes 512x512, MaxZoom must drop to 21
      // (2^22 * 512 = 2^31 would overflow int).
      long tiles = 1L << zoom;
      return new Size( (int)(tiles * TileSize.Width), (int)(tiles * TileSize.Height) );
    }

    /// <summary>
    /// Guards the zoom level against the supported range [MinZoom, MaxZoom].
    /// Outside this range the tile/pixel math overflows int silently.
    /// </summary>
    private static void CheckZoom( ushort zoom )
    {
      if ( zoom < MinZoom || zoom > MaxZoom )
        throw new ArgumentOutOfRangeException( nameof( zoom ),
          $"zoom must be between {MinZoom} and {MaxZoom}" );
    }

    /// <summary>
    /// The resolution in meters of a single pixel at a Latitude
    /// </summary>
    /// <param name="zoom">A zoom level</param>
    /// <param name="latitude">Latitude degrees</param>
    /// <returns>Meters</returns>
    public static double MapResolution_mPerPixel( ushort zoom, double latitude )
    {
      return Math.Cos( latitude * (Math.PI / 180.0) ) * 2 * Math.PI * ConvConsts.EarthRadiusM / MapPixelSize( zoom ).Width;
    }

    /// <summary>
    /// The resolution in meters of a single Tile at a Latitude
    /// </summary>
    /// <param name="zoom">A zoom level</param>
    /// <param name="latitude">Latitude degrees</param>
    /// <returns>Meters</returns>
    public static double MapResolution_mPerTile( ushort zoom, double latitude )
    {
      return MapResolution_mPerPixel( zoom, latitude ) * TileSize.Width;
    }

    /// <summary>
    /// Get pixel coordinates from lat/lon as Mercator Projection
    /// </summary>
    public static Point LatLonToMapPixel( double lat, double lon, ushort zoom )
    {
      var ret = Point.Empty;

      lat = Geo.Wrap90( lat ).Clip( MinLatitude, MaxLatitude );
      lon = Geo.Wrap180( lon ).Clip( MinLongitude, MaxLongitude );

      // how much x (0..1) related to the 360° full scale
      double x = (lon + 180d) / 360d;
      // how much y (0..1) related to the 360° full scale
      double sinLatitude = Math.Sin( lat.ToRadians( ) );
      double y = 0.5 - Math.Log( (1d + sinLatitude) / (1d - sinLatitude) ) / (4 * Math.PI);

      var s = MapPixelSize( zoom );
      long mapSizeX = s.Width;
      long mapSizeY = s.Height;

      ret.X = (int)(x * mapSizeX + 0.5).Clip( 0, mapSizeX - 1 );
      ret.Y = (int)(y * mapSizeY + 0.5).Clip( 0, mapSizeY - 1 );

      return ret;
    }

    /// <summary>
    /// Gets lat/lon coordinates from pixel coordinates
    /// </summary>
    public static LatLon MapPixelToLatLon( int x, int y, ushort zoom )
    {
      // algorithm as per the original MS/Bing tile code (incl. the silent clipping
      // of out-of-range x/y); only the return shape differs (LatLon instead of out params)
      var s = MapPixelSize( zoom );
      double mapSizeX = s.Width;
      double mapSizeY = s.Height;

      double xx = x.Clip( 0, mapSizeX - 1.0 ) / mapSizeX - 0.5;
      double yy = 0.5 - y.Clip( 0, mapSizeY - 1.0 ) / mapSizeY;

      double lat = 90d - 360d * Math.Atan( Math.Exp( -yy * 2d * Math.PI ) ) / Math.PI;
      double lon = 360d * xx;

      return new LatLon( lat, lon );
    }


  }
}
