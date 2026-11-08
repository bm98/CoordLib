using Microsoft.VisualStudio.TestTools.UnitTesting;

using System;

using CoordLib;
using CoordLib.LLShapes;
using CoordLib.Extensions;
using static CoordLib.ConvConsts;
using CoordLib.LLShapes.Chart;

namespace NTEST_CoordLib
{
  [TestClass]
  public class LLShapesTests
  {
    [TestMethod]
    public void TestLLPoint( )
    {
      // simple Point and Ops

      LLPoint point = LLPoint.Empty;
      LLPoint point2 = new LLPoint( point );

      Assert.IsTrue( point.IsEmpty );
      Assert.IsTrue( point.AsLatLon( ).IsEmpty );

      point = new LLPoint( 0, 0 );
      Assert.AreEqual( 0.0, point.Lon );
      Assert.AreEqual( 0.0, point.Lat );

      point2 = new LLPoint( point );
      bool outcome = (point == point2);
      Assert.IsTrue( outcome );

      point = new LLPoint( 180, 90 );
      Assert.AreEqual( 180.0, point.Lon );
      Assert.AreEqual( 90.0, point.Lat );

      // must wrap around the globe
      point = new LLPoint( 181, 91 );
      Assert.AreEqual( -179.0, point.Lon );
      Assert.AreEqual( 89.0, point.Lat );

      point = new LLPoint( -180, -90 );
      Assert.AreEqual( -180.0, point.Lon );
      Assert.AreEqual( -90.0, point.Lat );

      point = new LLPoint( -181, -91 );
      Assert.AreEqual( 179.0, point.Lon );
      Assert.AreEqual( -89.0, point.Lat );

      // copy constructor
      point = new LLPoint( 16, 77 );
      point2 = new LLPoint( point );
      Assert.AreEqual( point.Lon, point2.Lon );
      Assert.AreEqual( point.Lat, point2.Lat );

      // LatLon constructor
      point2 = new LLPoint( (LatLon)point );
      Assert.AreEqual( point.Lon, point2.Lon );
      Assert.AreEqual( point.Lat, point2.Lat );

      // move with LLSize
      point = new LLPoint( 0, 0 );
      LLSize size = new LLSize( 20, 30 );
      point2 = point + size;
      Assert.AreEqual( 20, point2.Lon );
      Assert.AreEqual( 30, point2.Lat );

      // move with Offset
      point = new LLPoint( 0, 0 );
      point.Offset( 20, 30 );
      Assert.AreEqual( 20, point.Lon );
      Assert.AreEqual( 30, point.Lat );

      point = new LLPoint( 0, 0 );
      point2 = point + size;
      point.Offset( point2 );
      Assert.AreEqual( 20, point.Lon );
      Assert.AreEqual( 30, point.Lat );

      // 
      // move with Offset Must Wrap LON
      point = new LLPoint( 170, 0 );
      point.Offset( 20, 30 );
      Assert.AreEqual( -170, point.Lon );
      Assert.AreEqual( 30, point.Lat );

      // move with Offset Must Wrap LON
      point = new LLPoint( -170, 0 );
      point.Offset( -20, 30 );
      Assert.AreEqual( 170, point.Lon );
      Assert.AreEqual( 30, point.Lat );

      // move with Offset Must Wrap LON
      point = new LLPoint( 90, 0 );
      point.Offset( 180, 30 );
      Assert.AreEqual( -90, point.Lon );
      Assert.AreEqual( 30, point.Lat );

      // move with Offset Must Wrap LAT
      point = new LLPoint( 0, 80 );
      point.Offset( 20, 30 );
      Assert.AreEqual( 20, point.Lon );
      Assert.AreEqual( 70, point.Lat );

      // move with Offset Must Wrap LAT
      point = new LLPoint( 0, -80 );
      point.Offset( 20, -30 );
      Assert.AreEqual( 20, point.Lon );
      Assert.AreEqual( -70, point.Lat );

      // move with Offset Must Wrap LAT
      point = new LLPoint( 0, 45 );
      point.Offset( 20, 90 );
      Assert.AreEqual( 20, point.Lon );
      Assert.AreEqual( 45, point.Lat );

    }


    [TestMethod]
    public void TestLLSize( )
    {
      // simple Size and Ops

      LLPoint point = new LLPoint( );
      LLSize size = new LLSize( );
      LLSize size2 = new LLSize( );

      size = new LLSize( 20, 30 );
      Assert.AreEqual( 20, size.WidthLon );
      Assert.AreEqual( 30, size.HeightLat );

      size2 = new LLSize( size );
      bool outcome = size == size2;
      Assert.IsTrue( outcome );

      size = new LLSize( 20, 30 );
      size2 = size + new LLSize( 20, 10 );
      Assert.AreEqual( 20 + 20, size2.WidthLon );
      Assert.AreEqual( 30 + 10, size2.HeightLat );

      size = new LLSize( 20, 30 );
      size2 = size - new LLSize( 20, 10 );
      Assert.AreEqual( 20 - 20, size2.WidthLon );
      Assert.AreEqual( 30 - 10, size2.HeightLat );

      point = size.ToLLPoint( );
      Assert.AreEqual( size.WidthLon, point.Lon );
      Assert.AreEqual( size.HeightLat, point.Lat );


    }


    [TestMethod]
    public void TestLLRectagle( )
    {
      // simple Rectangle and Ops
      LLPoint topLeft = new LLPoint( 0, 0 );
      LLPoint topLeft2 = new LLPoint( 0, 0 );
      LLSize size = new LLSize( 10, 20 );
      LLRectangle rect = new LLRectangle( topLeft, size );
      LLRectangle rect2 = new LLRectangle( topLeft, size );

      Assert.AreEqual( 0, rect.LeftLon );
      Assert.AreEqual( 0, rect.TopLat );
      Assert.AreEqual( 10, rect.WidthLon );
      Assert.AreEqual( 20, rect.HeightLat );

      Assert.AreEqual( new LLPoint( 0, 0 ), rect.LocationTopLeft );
      Assert.AreEqual( new LLPoint( 10, -20 ), rect.LocationRightBottom );

      rect = new LLRectangle( topLeft, size );
      rect2 = new LLRectangle( topLeft, new LLSize( size.WidthLon / 2, size.HeightLat / 2 ) );
      Assert.IsTrue( rect.Contains( rect2 ) );

      // move rect 2 but still inside rect 
      topLeft2 = topLeft; topLeft2.Offset( 0.00001, -0.00001 ); // top is below center.Top i.e. inside
      rect2 = new LLRectangle( topLeft2, new LLSize( size.WidthLon / 2, size.HeightLat / 2 ) );
      Assert.IsTrue( rect.Contains( rect2 ) );

      // move rect 2 outside rect 
      topLeft2 = topLeft; topLeft2.Offset( -0.00001, 0 ); // left is left of center.Left i.e. outside
      rect2 = new LLRectangle( topLeft2, new LLSize( size.WidthLon / 2, size.HeightLat / 2 ) );
      Assert.IsFalse( rect.Contains( rect2 ) );

      topLeft2 = topLeft; topLeft2.Offset( 0, +0.00001 ); // top is above center.Top i.e. outside
      rect2 = new LLRectangle( topLeft2, new LLSize( size.WidthLon / 2, size.HeightLat / 2 ) );
      Assert.IsFalse( rect.Contains( rect2 ) );

      // rect2 is larger now
      rect = new LLRectangle( topLeft, size );
      rect2 = new LLRectangle( topLeft, new LLSize( size.WidthLon + 0.0001, size.HeightLat / 2 ) );
      Assert.IsFalse( rect.Contains( rect2 ) );

      rect = new LLRectangle( topLeft, size );
      rect2 = new LLRectangle( topLeft, new LLSize( size.WidthLon / 2, size.HeightLat + 0.0001 ) );
      Assert.IsFalse( rect.Contains( rect2 ) );

    }

    [TestMethod]
    public void TestLLRectagle_Intersect( )
    {
      // Distance/Degree Rectangle Intersection
      LLPoint center = new LLPoint( 0, 0 );
      LLRectangle rect1 = new LLRectangle( );
      LLRectangle rect2 = new LLRectangle( );
      LLRectangle rect3 = new LLRectangle( );

      // equal ones
      rect1 = new LLRectangle( 1, 3, 3, 2 );
      rect2 = new LLRectangle( 1, 3, 3, 2 );
      Assert.IsTrue( rect1.IntersectsWith( rect2 ) );
      Assert.IsTrue( rect2.IntersectsWith( rect1 ) );
      rect3 = LLRectangle.Intersect( rect1, rect2 );
      Assert.AreEqual( new LLRectangle( 1, 3, 3, 2 ), rect3 );
      rect3 = LLRectangle.Intersect( rect2, rect1 );
      Assert.AreEqual( new LLRectangle( 1, 3, 3, 2 ), rect3 );

      // non intersecting ones
      rect1 = new LLRectangle( 10, 30, 3, 2 );
      rect2 = new LLRectangle( 1, 3, 3, 2 );
      Assert.AreEqual( false, rect1.IntersectsWith( rect2 ) );
      Assert.AreEqual( false, rect2.IntersectsWith( rect1 ) );
      rect3 = LLRectangle.Intersect( rect1, rect2 );
      Assert.AreEqual( LLRectangle.Empty, rect3 );
      rect3 = LLRectangle.Intersect( rect2, rect1 );
      Assert.AreEqual( LLRectangle.Empty, rect3 );


      // base 3x2 at various positions resulting in a 1x1 outcome at various positions
      rect1 = new LLRectangle( 1, 3, 3, 2 );
      rect2 = new LLRectangle( 3, 4, 3, 2 );
      Assert.IsTrue( rect1.IntersectsWith( rect2 ) );
      Assert.IsTrue( rect2.IntersectsWith( rect1 ) );
      rect3 = LLRectangle.Intersect( rect1, rect2 );
      Assert.AreEqual( new LLRectangle( 3, 3, 1, 1 ), rect3 );
      rect3 = LLRectangle.Intersect( rect2, rect1 );
      Assert.AreEqual( new LLRectangle( 3, 3, 1, 1 ), rect3 );

      // ** translate around

      // shift left by 2
      rect1 = new LLRectangle( 1 - 2, 3, 3, 2 );
      rect2 = new LLRectangle( 3 - 2, 4, 3, 2 );
      Assert.IsTrue( rect1.IntersectsWith( rect2 ) );
      rect3 = LLRectangle.Intersect( rect1, rect2 );
      Assert.AreEqual( new LLRectangle( 3 - 2, 3, 1, 1 ), rect3 );

      // shift right by 2
      rect1 = new LLRectangle( 1 + 2, 3, 3, 2 );
      rect2 = new LLRectangle( 3 + 2, 4, 3, 2 );
      Assert.IsTrue( rect1.IntersectsWith( rect2 ) );
      rect3 = LLRectangle.Intersect( rect1, rect2 );
      Assert.AreEqual( new LLRectangle( 3 + 2, 3, 1, 1 ), rect3 );

      // shift up by 2
      rect1 = new LLRectangle( 1, 3 + 2, 3, 2 );
      rect2 = new LLRectangle( 3, 4 + 2, 3, 2 );
      Assert.IsTrue( rect1.IntersectsWith( rect2 ) );
      rect3 = LLRectangle.Intersect( rect1, rect2 );
      Assert.AreEqual( new LLRectangle( 3, 3 + 2, 1, 1 ), rect3 );

      // shift down by 2
      rect1 = new LLRectangle( 1, 3 - 2, 3, 2 );
      rect2 = new LLRectangle( 3, 4 - 2, 3, 2 );
      Assert.IsTrue( rect1.IntersectsWith( rect2 ) );
      rect3 = LLRectangle.Intersect( rect1, rect2 );
      Assert.AreEqual( new LLRectangle( 3, 3 - 2, 1, 1 ), rect3 );

      // shift left,down by 2
      rect1 = new LLRectangle( 1 - 2, 3 - 2, 3, 2 );
      rect2 = new LLRectangle( 3 - 2, 4 - 2, 3, 2 );
      Assert.IsTrue( rect1.IntersectsWith( rect2 ) );
      rect3 = LLRectangle.Intersect( rect1, rect2 );
      Assert.AreEqual( new LLRectangle( 3 - 2, 3 - 2, 1, 1 ), rect3 );

      //** Other side of the globe at Lon 180
      rect1 = new LLRectangle( 1 + 180, 3, 3, 2 );
      rect2 = new LLRectangle( 3 + 180, 4, 3, 2 );
      Assert.IsTrue( rect1.IntersectsWith( rect2 ) );
      rect3 = LLRectangle.Intersect( rect1, rect2 );
      Assert.AreEqual( new LLRectangle( Geo.Wrap180( 3 + 180 ), 3, 1, 1 ), rect3 );
      // shift left by 2
      rect1 = new LLRectangle( 1 + 180 - 2, 3, 3, 2 );
      rect2 = new LLRectangle( 3 + 180 - 2, 4, 3, 2 );
      Assert.IsTrue( rect1.IntersectsWith( rect2 ) );
      rect3 = LLRectangle.Intersect( rect1, rect2 );
      Assert.AreEqual( new LLRectangle( Geo.Wrap180( 3 + 180 - 2 ), 3, 1, 1 ), rect3 );

      // ** apply intersection
      rect1 = new LLRectangle( 1, 3, 3, 2 );
      rect2 = new LLRectangle( 3, 4, 3, 2 );
      Assert.IsTrue( rect1.IntersectsWith( rect2 ) );
      rect1.Intersect( rect2 );
      Assert.AreEqual( new LLRectangle( 3, 3, 1, 1 ), rect1 );

    }

    [TestMethod]
    public void TestLLRectagle_Union( )
    {
      // Distance/Degree Rectangle Union
      LLPoint center = new LLPoint( 0, 0 );
      LLRectangle rect1 = new LLRectangle( );
      LLRectangle rect2 = new LLRectangle( );
      LLRectangle rect3 = new LLRectangle( );

      // equal ones
      rect1 = new LLRectangle( 1, 3, 3, 2 );
      rect2 = new LLRectangle( 1, 3, 3, 2 );
      rect3 = LLRectangle.Union( rect1, rect2 );
      Assert.AreEqual( new LLRectangle( 1, 3, 3, 2 ), rect3 );
      rect3 = LLRectangle.Union( rect2, rect1 );
      Assert.AreEqual( new LLRectangle( 1, 3, 3, 2 ), rect3 );

      // base 3x2 at various positions resulting in a 1x1 outcome at various positions
      rect1 = new LLRectangle( 1, 3, 3, 2 );
      rect2 = new LLRectangle( 3, 4, 3, 2 );
      rect3 = LLRectangle.Union( rect1, rect2 );
      Assert.AreEqual( new LLRectangle( 1, 4, 5, 3 ), rect3 );
      rect3 = LLRectangle.Union( rect2, rect1 );
      Assert.AreEqual( new LLRectangle( 1, 4, 5, 3 ), rect3 );

      // ** translate around

      // shift left by 2
      rect1 = new LLRectangle( 1 - 2, 3, 3, 2 );
      rect2 = new LLRectangle( 3 - 2, 4, 3, 2 );
      rect3 = LLRectangle.Union( rect1, rect2 );
      Assert.AreEqual( new LLRectangle( 1 - 2, 4, 5, 3 ), rect3 );

      // shift right by 2
      rect1 = new LLRectangle( 1 + 2, 3, 3, 2 );
      rect2 = new LLRectangle( 3 + 2, 4, 3, 2 );
      rect3 = LLRectangle.Union( rect1, rect2 );
      Assert.AreEqual( new LLRectangle( 1 + 2, 4, 5, 3 ), rect3 );

      // shift up by 2
      rect1 = new LLRectangle( 1, 3 + 2, 3, 2 );
      rect2 = new LLRectangle( 3, 4 + 2, 3, 2 );
      rect3 = LLRectangle.Union( rect1, rect2 );
      Assert.AreEqual( new LLRectangle( 1, 4 + 2, 5, 3 ), rect3 );

      // shift down by 2
      rect1 = new LLRectangle( 1, 3 - 2, 3, 2 );
      rect2 = new LLRectangle( 3, 4 - 2, 3, 2 );
      rect3 = LLRectangle.Union( rect1, rect2 );
      Assert.AreEqual( new LLRectangle( 1, 4 - 2, 5, 3 ), rect3 );

      //** Other side of the globe at Lon 180
      rect1 = new LLRectangle( 1 + 180, 3, 3, 2 );
      rect2 = new LLRectangle( 3 + 180, 4, 3, 2 );
      rect3 = LLRectangle.Union( rect1, rect2 );
      Assert.AreEqual( new LLRectangle( Geo.Wrap180( 1 + 180 ), 4, 5, 3 ), rect3 );
      // shift left by 2
      rect1 = new LLRectangle( 1 + 180 - 2, 3, 3, 2 );
      rect2 = new LLRectangle( 3 + 180 - 2, 4, 3, 2 );
      rect3 = LLRectangle.Union( rect1, rect2 );
      Assert.AreEqual( new LLRectangle( Geo.Wrap180( 1 + 180 - 2 ), 4, 5, 3 ), rect3 );

      // ** apply Union
      rect1 = new LLRectangle( 1, 3, 3, 2 );
      rect2 = new LLRectangle( 3, 4, 3, 2 );
      rect1.Union( rect2 );
      Assert.AreEqual( new LLRectangle( 1, 4, 5, 3 ), rect1 );
    }


    [TestMethod]
    public void TestLLRectagle_DistDeg( )
    {
      // Distance/Degree Rectangle and Ops
      LLPoint center = new LLPoint( 0, 0 );
      LLRectangle rect = new LLRectangle( );

      double degLon = ConvConsts.LonDegPerDist( 100, center.Lat ); // degree per 100 m
      double degLat = ConvConsts.LatDegPerDist( 100 ); // degree per 100 m

      rect = LLRectangle.GetSized( center, 200, 200 ); // using meter
      Assert.AreEqual( center.Lon - degLon, rect.LeftLon, 0.000000001 ); // left of center 
      Assert.AreEqual( center.Lat + degLat, rect.TopLat, 0.000000001 );   // above center
      Assert.AreEqual( degLon * 2, rect.WidthLon, 0.000000001 );
      Assert.AreEqual( degLat * 2, rect.HeightLat, 0.000000001 );

      // move center to the Npole at 180 deg Lon (which does not really exist...)
      center = new LLPoint( 180, 89 );
      degLon = ConvConsts.LonDegPerDist( 100, center.Lat ); // degree per 100 m
      degLat = ConvConsts.LatDegPerDist( 100 ); // degree per 100 m

      rect = LLRectangle.GetSized( center, 200, 200 ); // using meter
      Assert.AreEqual( center.Lon - degLon, rect.LeftLon, 0.000000001 ); // left of center 
      Assert.AreEqual( center.Lat + degLat, rect.TopLat, 0.000000001 );   // above center
      Assert.AreEqual( degLon * 2, rect.WidthLon, 0.000000001 );
      Assert.AreEqual( degLat * 2, rect.HeightLat, 0.000000001 );

      // use NM as base unit
      center = new LLPoint( 0, 0 );
      degLon = ConvConsts.LonDegPerDist( 100, center.Lat, ConvConsts.EarthRadiusNm ); // degree per 100 nm
      degLat = ConvConsts.LatDegPerDist( 100, ConvConsts.EarthRadiusNm ); // degree per 100 nm

      rect = LLRectangle.GetSized( center, 200, 200, ConvConsts.EarthRadiusNm ); // using nm
      Assert.AreEqual( center.Lon - degLon, rect.LeftLon, 0.000000001 ); // left of center 
      Assert.AreEqual( center.Lat + degLat, rect.TopLat, 0.000000001 );   // above center
      Assert.AreEqual( degLon * 2, rect.WidthLon, 0.000000001 );
      Assert.AreEqual( degLat * 2, rect.HeightLat, 0.000000001 );


    }


    [TestMethod]
    public void TestLLRectagle_Contains( )
    {
      // simple Rectangle and Ops
      LLPoint topLeft = new LLPoint( 0, 0 );
      LLPoint topLeft2 = new LLPoint( 0, 0 );
      LLSize size = new LLSize( 10, 20 );
      LLRectangle rect = new LLRectangle( topLeft, size );
      LLRectangle rect2 = new LLRectangle( topLeft, size );

      rect = new LLRectangle( topLeft, size );
      rect2 = new LLRectangle( topLeft, new LLSize( size.WidthLon / 2, size.HeightLat / 2 ) );
      Assert.IsTrue( rect.Contains( rect2 ) );

      // move rect 2 but still inside rect 
      topLeft2 = topLeft; topLeft2.Offset( 0.00001, -0.00001 ); // top is below center.Top i.e. inside
      rect2 = new LLRectangle( topLeft2, new LLSize( size.WidthLon / 2, size.HeightLat / 2 ) );
      Assert.IsTrue( rect.Contains( rect2 ) );

      // move rect 2 outside rect 
      topLeft2 = topLeft; topLeft2.Offset( -0.00001, 0 ); // left is left of center.Left i.e. outside
      rect2 = new LLRectangle( topLeft2, new LLSize( size.WidthLon / 2, size.HeightLat / 2 ) );
      Assert.IsFalse( rect.Contains( rect2 ) );

      topLeft2 = topLeft; topLeft2.Offset( 0, +0.00001 ); // top is above center.Top i.e. outside
      rect2 = new LLRectangle( topLeft2, new LLSize( size.WidthLon / 2, size.HeightLat / 2 ) );
      Assert.IsFalse( rect.Contains( rect2 ) );

      // rect2 is larger now
      rect = new LLRectangle( topLeft, size );
      rect2 = new LLRectangle( topLeft, new LLSize( size.WidthLon + 0.0001, size.HeightLat / 2 ) );
      Assert.IsFalse( rect.Contains( rect2 ) );

      rect = new LLRectangle( topLeft, size );
      rect2 = new LLRectangle( topLeft, new LLSize( size.WidthLon / 2, size.HeightLat + 0.0001 ) );
      Assert.IsFalse( rect.Contains( rect2 ) );

    }

    #region Test Contains around Meridian

    [TestMethod]
    public void TestLLRectagle_Contains_Antimeridian( )
    {
      // Rectangle wrapping across ±180°: left at 170°, width 20° → spans [170, 180] ∪ [-180, -170]
      LLRectangle rect = new LLRectangle( 170, 0, 20, 20 );
      // leftLon=170, rightLon=Wrap180(190)=-170 → wraps
      // Valid: lon>=170 || lon<=-170

      // lon=0 is NOT in [170,180] ∪ [-180,-170]
      Assert.IsFalse( rect.Contains( 0, 0 ) );
      // lon=-10 is NOT in [170,180] ∪ [-180,-170]
      Assert.IsFalse( rect.Contains( -10, 0 ) );
      // lon=169 is NOT in [170,180] ∪ [-180,-170]
      Assert.IsFalse( rect.Contains( 169, 0 ) );

      // lon=175 is inside [170, 180]
      Assert.IsTrue( rect.Contains( 175, 0 ) );
      // lon=-175 is inside [-180, -170]
      Assert.IsTrue( rect.Contains( -175, 0 ) );
      // lon=180 = -180, boundary
      Assert.IsTrue( rect.Contains( 180, 0 ) );
      Assert.IsTrue( rect.Contains( -180, 0 ) );

      // Latitude check still works (rect spans lat [0, -20])
      Assert.IsFalse( rect.Contains( 175, 1 ) );    // above top edge
      Assert.IsFalse( rect.Contains( 175, -21 ) );  // below bottom edge
      Assert.IsTrue( rect.Contains( 175, -11 ) );   // inside lat range
    }

    [TestMethod]
    public void TestLLRectagle_Contains_Antimeridian_Boundary( )
    {
      // Rectangle wrapping across ±180°: left at 175°, width 10° → [175,180] ∪ [-180,-175]
      LLRectangle rect = new LLRectangle( 175, 0, 10, 20 );
      // leftLon=175, rightLon=Wrap180(185)=-175 → wraps
      // Valid: lon>=175 || lon<=-175

      Assert.IsTrue( rect.Contains( 175, 0 ) );
      Assert.IsTrue( rect.Contains( 180, 0 ) );
      Assert.IsTrue( rect.Contains( -180, 0 ) );
      Assert.IsTrue( rect.Contains( -175, 0 ) );
      Assert.IsFalse( rect.Contains( 174, 0 ) );
      Assert.IsFalse( rect.Contains( -174, 0 ) );
      // lon=0 is NOT in [175,180] ∪ [-180,-175]
      Assert.IsFalse( rect.Contains( 0, 0 ) );
    }

    [TestMethod]
    public void TestLLRectagle_Contains_Antimeridian_Rectangle( )
    {
      // Outer rect wraps ±180°: [170, 180] ∪ [-180, -170], lat [0, -20]
      LLRectangle outer = new LLRectangle( 170, 0, 20, 20 );

      // Inner rect entirely inside the wrapped portion: [175, 179], lat [-5, -15]
      LLRectangle inner = new LLRectangle( 175, -5, 4, 10 );
      Assert.IsTrue( outer.Contains( inner ) );

      // Inner rect entirely inside the other wrapped portion: [-179, -175], lat [-5, -15]
      inner = new LLRectangle( -179, -5, 4, 10 );
      Assert.IsTrue( outer.Contains( inner ) );

      // Inner rect crossing the boundary: [178, -178], lat [-5, -15]
      inner = new LLRectangle( 178, -5, 4, 10 );
      Assert.IsTrue( outer.Contains( inner ) );

      // Inner rect partially outside: [160, 165] — entirely outside
      inner = new LLRectangle( 160, -5, 5, 10 );
      Assert.IsFalse( outer.Contains( inner ) );
    }

    [TestMethod]
    public void TestLLRectagle_Contains_FullGlobe( )
    {
      // WidthLon >= 360 should contain any longitude
      LLRectangle rect = new LLRectangle( 0, 0, 360, 20 );

      Assert.IsTrue( rect.Contains( 0, 0 ) );
      Assert.IsTrue( rect.Contains( 179, 0 ) );
      Assert.IsTrue( rect.Contains( -179, 0 ) );
      Assert.IsTrue( rect.Contains( 180, 0 ) );
      Assert.IsTrue( rect.Contains( -180, 0 ) );
      Assert.IsTrue( rect.Contains( 90, 0 ) );

      // Latitude: rect spans lat [0, -20]
      Assert.IsTrue( rect.Contains( 0, -1 ) );     // inside lat range
      Assert.IsTrue( rect.Contains( 0, -10 ) );    // inside lat range
      Assert.IsFalse( rect.Contains( 0, 1 ) );     // above top edge
      Assert.IsFalse( rect.Contains( 0, -21 ) );   // below bottom edge
    }

    [TestMethod]
    public void TestLLRectagle_Contains_Edges( )
    {
      // Rect at lon=0, width=10, lat=0, height=10
      // leftLon=0, rightLon=10 → no wrap
      LLRectangle rect = new LLRectangle( 0, 0, 10, 10 );

      // Edge cases
      Assert.IsTrue( rect.Contains( 0, 0 ) );     // left edge
      Assert.IsTrue( rect.Contains( 10, 0 ) );    // right edge
      Assert.IsTrue( rect.Contains( 0, 0 ) );     // top edge (lat)
      Assert.IsTrue( rect.Contains( 0, -10 ) );   // bottom edge (lat)
      Assert.IsTrue( rect.Contains( 5, -5 ) );    // center
      Assert.IsFalse( rect.Contains( -0.001, 0 ) ); // just outside left
      Assert.IsFalse( rect.Contains( 10.001, 0 ) ); // just outside right
    }

    #endregion


#if DEBUG

    // GlobeRectangles( ) is only visible when in DEBUG

    [TestMethod]
    public void TestLLRectagle_GlobeRectangles( )
    {
      // empty
      var rect1 = new LLRectangle( );
      var rects = rect1.GlobeRectangles( );
      Assert.IsTrue( rects.Length == 0 );

      // Full globe (WidthLon >= 360)
      rect1 = new LLRectangle( 10, 3, 360, 2 );
      rects = rect1.GlobeRectangles( );
      Assert.IsTrue( rects.Length == 1 );
      Assert.AreEqual<RectangleC>( new RectangleC( -180, 3, 360, 2 ), rects[0] );

      // Zero-width rectangle (WidthLon == 0)
      rect1 = new LLRectangle( 10, 3, 0, 2 );
      rects = rect1.GlobeRectangles( );
      Assert.IsTrue( rects.Length == 0 );

      // all in East
      rect1 = new LLRectangle( 1, 3, 10, 2 );
      rects = rect1.GlobeRectangles( );
      Assert.IsTrue( rects.Length == 1 );
      Assert.AreEqual<RectangleC>( (RectangleC)rect1, rects[0] );

      // all in West
      rect1 = new LLRectangle( -20, 3, 10, 2 );
      rects = rect1.GlobeRectangles( );
      Assert.IsTrue( rects.Length == 1 );
      Assert.AreEqual<RectangleC>( new RectangleC( -20, 3, 10, 2 ), rects[0] );

      // Starts in East and ends in West
      rect1 = new LLRectangle( 10, 3, 180, 2 );
      rects = rect1.GlobeRectangles( );
      Assert.IsTrue( rects.Length == 2 );
      Assert.AreEqual<RectangleC>( new RectangleC( 10, 3, 180 - 10, 2 ), rects[0] );
      Assert.AreEqual<RectangleC>( new RectangleC( -180, 3, 10, 2 ), rects[1] );

      // starts in Eastern and ends in Eastern but behind the Start (Width>180)
      rect1 = new LLRectangle( 170, 3, 180 + 20, 2 );
      rects = rect1.GlobeRectangles( );
      Assert.IsTrue( rects.Length == 3 );
      Assert.AreEqual<RectangleC>( new RectangleC( 170, 3, 10, 2 ), rects[0] );
      Assert.AreEqual<RectangleC>( new RectangleC( -180, 3, 180, 2 ), rects[1] );
      Assert.AreEqual<RectangleC>( new RectangleC( 0, 3, 10, 2 ), rects[2] );

      // rect starts in Western part and extends into the Eastern part
      rect1 = new LLRectangle( -10, 3, 50, 2 );
      rects = rect1.GlobeRectangles( );
      Assert.IsTrue( rects.Length == 2 );
      Assert.AreEqual<RectangleC>( new RectangleC( -10, 3, 10, 2 ), rects[0] );
      Assert.AreEqual<RectangleC>( new RectangleC( 0, 3, 50 - 10, 2 ), rects[1] );

      // rect starts in Western part and covers all of the Eastern part
      rect1 = new LLRectangle( -10, 3, 180 + 50, 2 );
      rects = rect1.GlobeRectangles( );
      Assert.IsTrue( rects.Length == 3 );
      Assert.AreEqual<RectangleC>( new RectangleC( -10, 3, 10, 2 ), rects[0] );
      Assert.AreEqual<RectangleC>( new RectangleC( 0, 3, 180, 2 ), rects[1] );
      Assert.AreEqual<RectangleC>( new RectangleC( -180, 3, 40, 2 ), rects[2] );

    }

#endif

  }

}






