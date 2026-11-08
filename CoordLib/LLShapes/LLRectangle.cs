using System;
using System.Globalization;

using CoordLib.LLShapes.Chart;

namespace CoordLib.LLShapes
{
  /// <summary>
  /// Rectangle made from LatLon Coordinate Items
  ///  THE RECTANGLE LOCATION IS LEFT/TOP  (same as Graphic Rectangles)
  ///    WIDTH  to the right (pos Longitude)
  ///    HEIGHT to downwards (neg Latitude)
  ///    SIZE must always be >= 0 i.e. no negative numbers
  ///    
  /// Note: Math operations are performed on the numbers and not in any particular projection
  /// 
  /// Note: all methods go with X,Y (Lon,Lat) parameters
  /// 
  /// </summary>
  [Serializable]
  public struct LLRectangle : IEquatable<LLRectangle>
  {
    /// <summary>
    /// static cTor: init empty field
    /// </summary>
    static LLRectangle( ) => Empty = new LLRectangle( true );

    /// <summary>
    /// Represents a Rectangle structure with its properties left uninitialized.
    /// </summary>
    public static readonly LLRectangle Empty;

    // specific

    /// <summary>
    /// Get a sized LLRectangle around a center point with the dimensions given, default [m]
    ///   use earthRadius for other dimensions
    ///   this will scale along the Latitude of the center point (flattened)
    /// </summary>
    /// <param name="center">Center point</param>
    /// <param name="width">Widht in earthRadius base dimension</param>
    /// <param name="height">Height in earthRadius base dimension</param>
    /// <param name="earthRadius">EarthRadius, default [m]</param>
    public static LLRectangle GetSized( LLPoint center, double width, double height, double earthRadius = ConvConsts.EarthRadiusM )
    {
      var size = new LLSize( ConvConsts.LonDegPerDist( width, center.Lat, earthRadius ), ConvConsts.LatDegPerDist( height, earthRadius ) );
      var leftTop = center;
      // shift leftTop to make the center the Center
      double leftLon = Geo.Wrap180( center.Lon - size.WidthLon / 2.0 );
      double topLat = Geo.Wrap90( center.Lat + size.HeightLat / 2 ); // add to go upwards
      return new LLRectangle( new LLPoint( leftLon, topLat ), size );
    }


    // *** STRUCT

    private LLPoint _location;
    private LLSize _size;

    /// <summary>
    /// Get; Set: Longitude (X, horizontal part) [deg]
    /// </summary>
    public double Lon { get => _location.Lon; set => _location.Lon = value; }  // underlying LatLon Wraps
    /// <summary>
    /// Get; Set: Latitude (Y, vertical part) [deg]
    /// </summary>
    public double Lat { get => _location.Lat; set => _location.Lat = value; }  // underlying LatLon Wraps

    /// <summary>
    /// Get; Set: Longitudinal Distance as angle [deg]
    /// </summary>
    public double WidthLon { get => _size.WidthLon; set => _size.WidthLon = value; }
    /// <summary>
    /// Get; Set: Lateral Distance as angle [deg]
    ///  Positive Direction is starting at +90 and heading towards -90 / LLSize representation
    /// </summary>
    public double HeightLat { get => _size.HeightLat; set => _size.HeightLat = value; }

    /// <summary>
    /// Get: Returns the Location, Left,Top Point
    /// </summary>
    public LLPoint Location => _location;

    /// <summary>
    /// Get: The size of this LLRectangle
    /// </summary>
    public LLSize Size => _size;

    /// <summary>
    /// Get: Returns true if coordinates are not assigned
    /// </summary>
    public bool IsEmpty => !_notEmpty;
    // Property Set tracker
    private bool _notEmpty; // 

    /// <summary>
    /// Get: Left,Top Point
    /// </summary>
    public LLPoint LocationTopLeft => Location;
    /// <summary>
    /// Get: Right,Bottom Point
    /// </summary>
    public LLPoint LocationRightBottom => new LLPoint( RightLon, BottomLat );
    /// <summary>
    /// Get: Center Point of this LLRectangle
    /// </summary>
    public LLPoint LocationMiddle => new LLPoint( Lon + WidthLon / 2.0, Lat - HeightLat / 2.0 ); // LLPoint initializer Wraps accordingly

    /// <summary>
    /// Get: Left (Longitude)
    /// </summary>
    public double LeftLon => Lon;
    /// <summary>
    /// Get: Top (Latitude)
    /// </summary>
    public double TopLat => Lat;
    /// <summary>
    /// Get: Right (Lon + WidthDeg)
    /// </summary>
    public double RightLon => Geo.Wrap180( Lon + WidthLon );
    /// <summary>
    /// Get: Bottom (Lat - Height)
    /// </summary>
    public double BottomLat => Geo.Wrap90( Lat - HeightLat );

    /// <summary>
    /// Returns as a RectangleC
    /// </summary>
    public static explicit operator RectangleC( LLRectangle p ) => new RectangleC( (PointC)p.Location, (SizeC)p.Size );


    /// <summary>
    /// cTor: Empty (init as Empty)
    /// </summary>
    public LLRectangle( bool _ = true )
    {
      _notEmpty = false;
      _location = new LLPoint( 0, 0 );
      _size = new LLSize( 0, 0 );
    }


    /// <summary>
    /// cTor: from values
    /// </summary>
    /// <param name="leftLon">Longitude Left(X)</param>
    /// <param name="topLat">Latitude Top(Y)</param>
    /// <param name="widthLon">Horizontal size deg Lon</param>
    /// <param name="heightLat">vertical size deg Lat</param>
    public LLRectangle( double leftLon, double topLat, double widthLon, double heightLat )
    {
      _location = new LLPoint( leftLon, topLat );
      _size = new LLSize( widthLon, heightLat );
      _notEmpty = true;
    }
    /// <summary>
    /// cTor: from LLPoint and LLSize
    /// </summary>
    /// <param name="location">Center point</param>
    /// <param name="size">Area</param>
    public LLRectangle( LLPoint location, LLSize size )
    {
      _location = location;
      _size = size;
      _notEmpty = true;
    }
    /// <summary>
    /// Returns an LLRectangle from Left,Top,Right,Bottom points
    /// </summary>
    /// <param name="leftLon">Longitude of the left side</param>
    /// <param name="topLat">Latitude of the top side</param>
    /// <param name="rightLon">Longitude of the right side</param>
    /// <param name="bottomLat">Latitude of the bottom side</param>
    public static LLRectangle FromLTRB(
      double leftLon, double topLat, double rightLon, double bottomLat )
      => new LLRectangle( leftLon, topLat, rightLon - leftLon, topLat - bottomLat );

    /// <summary>
    /// Equality: Tests whether two Rectangle structures have equal location and size.
    /// </summary>
    public static bool operator ==( LLRectangle left, LLRectangle right )
    {
      return left.Lon == right.Lon && left.Lat == right.Lat && left.WidthLon == right.WidthLon &&
             left.HeightLat == right.HeightLat;
    }
    /// <summary>
    /// Inequality: Tests whether two Rectangle structures differ in location or size.
    /// </summary>
    public static bool operator !=( LLRectangle left, LLRectangle right ) => !(left == right);

    /// <summary>
    /// Adjusts the location of this rectangle by the specified amount.
    /// </summary>
    public void Offset( double lonX, double latY ) => _location.Offset( lonX, latY );
    /// <summary>
    /// Adjusts the location of this rectangle by the specified amount.
    /// </summary>
    public void Offset( LLSize distance ) => _location.Offset( distance );
    /// <summary>
    /// Adjusts the location of this rectangle by the specified amount.
    /// </summary>
    public void Offset( LLPoint pos ) => this.Offset( pos.Lon, pos.Lat );


    /// <summary>
    /// Inflate our size by the amount given in both directions, maintaining the original Center
    /// i.e. a size of 50 increased by 20 will result in a size of 20+50+20 = 90
    /// Note: Take care of LLSize constraints (0..360,0..90)
    /// </summary>
    /// <param name="lonX">Width Increase</param>
    /// <param name="latY">Height Increase</param>
    public void Inflate( double lonX, double latY )
    {
      Lon = Lon - lonX;
      Lat = Lat - latY;
      WidthLon = WidthLon + 2.0 * lonX;
      HeightLat = HeightLat + 2.0 * latY;
    }
    /// <summary>
    /// Inflate our size by the amount given in both directions, maintaining the original Center
    /// i.e. a size of 50 increased by 20 will result in a size of 20+50+20 = 90
    /// </summary>
    /// <param name="size">Increase Size</param>
    public void Inflate( LLSize size ) => Inflate( size.HeightLat, size.WidthLon );
    /// <summary>
    /// Return an inflated LLRectangle based on the given rectangle and the amount given in both directions, maintaining the original Center
    /// i.e. a size of 50 increased by 20 will result in a size of 20+50+20 = 90
    /// </summary>
    ///<param name="rect">The source Rectangle</param>
    /// <param name="lonX">Width Increase</param>
    /// <param name="latY">Height Increase</param>
    public static LLRectangle Inflate( LLRectangle rect, double lonX, double latY )
    {
      LLRectangle ret = rect;
      ret.Inflate( lonX, latY );
      return ret;
    }

    #region Contains

    /// <summary>
    /// Determines if the specified point is contained within this Rectangle structure.
    /// Uses GlobeRectangles to delegate all longitude-wrapping edge cases to RectangleC.
    /// </summary>
    public bool Contains( double lon, double lat )
    {
      if (this.IsEmpty) return false;

      var parts = GlobeRectangles( );
      foreach (var r in parts)
        if (r.Contains( lon, lat )) return true;
      return false;
    }

    /// <summary>
    /// Determines if the specified point is contained within this Rectangle structure.
    /// </summary>
    public bool Contains( LLPoint pt ) => Contains( pt.Lon, pt.Lat );
    /// <summary>
    /// Determines if the rectangular region represented by rect is entirely contained within this Rectangle structure.
    /// Uses GlobeRectangles to delegate all longitude-wrapping edge cases to Z_Contains.
    /// </summary>
    public bool Contains( LLRectangle rect )
    {
      if (rect.WidthLon > this.WidthLon) return false;
      if (rect.HeightLat > this.HeightLat) return false;

      var parts = rect.GlobeRectangles( );
      foreach (var r in parts) {
        if (!Contains( r.Left, r.Top )) return false;
        if (!Contains( r.Right, r.Bottom )) return false;
        if (!Contains( r.Left, r.Bottom )) return false;
        if (!Contains( r.Right, r.Top )) return false;
      }
      return true;
    }

    #endregion

    #region Intersect

    /// <summary>
    /// Returns a third LLRectangle that represents the intersection
    ///     of two other LLRectangles. 
    ///     If there is no intersection, an empty LLRectangle is returned.
    ///     Uses GlobeRectangles to delegate all longitude-wrapping edge cases.
    /// </summary>
    /// <param name="rect1">Rectangle 1</param>
    /// <param name="rect2">Rectangle 2</param>
    /// <returns>An LLRectangle</returns>
    public static LLRectangle Intersect( LLRectangle rect1, LLRectangle rect2 )
    {
      if (rect1.IsEmpty || rect2.IsEmpty) return Empty;

      var partsA = rect1.GlobeRectangles( );
      var partsB = rect2.GlobeRectangles( );

      double? minLeft = null, maxRight = null, minTop = null, maxBottom = null;

      for (int i = 0; i < partsA.Length; i++) {
        for (int j = 0; j < partsB.Length; j++) {
          var rc = RectangleC.Intersect( partsA[i], partsB[j] );
          if (rc.IsEmpty) continue;

          if (!minLeft.HasValue || rc.Left < minLeft.Value) minLeft = rc.Left;
          if (!maxRight.HasValue || rc.Right > maxRight.Value) maxRight = rc.Right;
          if (!minTop.HasValue || rc.Bottom < minTop.Value) minTop = rc.Bottom;
          if (!maxBottom.HasValue || rc.Top > maxBottom.Value) maxBottom = rc.Top;
        }
      }

      if (!minLeft.HasValue) return Empty;

      return new LLRectangle( minLeft.Value, maxBottom.Value, maxRight.Value - minLeft.Value, maxBottom.Value - minTop.Value );
    }

    /// <summary>
    /// Intersect this LLRectangle with another LLRectangle
    /// </summary>
    /// <param name="otherRect">LLRectangle to intersect with</param>
    public void Intersect( LLRectangle otherRect )
    {
      LLRectangle ef = Intersect( this, otherRect );
      if (ef.IsEmpty) _notEmpty = false;
      _location = ef.Location;
      _size = ef.Size;
    }


    /// <summary>
    /// True if this Rectangle Intersects with another LLRectangle
    /// i.e. has a common area. Uses GlobeRectangles to delegate all longitude-wrapping edge cases.
    /// </summary>
    public bool IntersectsWith( LLRectangle otherRect )
    {
      if (this.IsEmpty || otherRect.IsEmpty) return false;

      var partsA = this.GlobeRectangles( );
      var partsB = otherRect.GlobeRectangles( );
      for (int i = 0; i < partsA.Length; i++)
        for (int j = 0; j < partsB.Length; j++)
          if (partsA[i].IntersectsWith( partsB[j] )) return true;
      return false;
    }

    #endregion

    #region Union

    /// <summary>
    /// An LLRectangle that bounds the union of the two LLRectangles
    /// </summary>
    /// <param name="rect1">Rectangle 1</param>
    /// <param name="rect2">Rectangle 2</param>
    /// <returns>An LLRectangle</returns>
    public static LLRectangle Union( LLRectangle rect1, LLRectangle rect2 )
    {
      // establish Union in Eastern and Western part
      // then establish the overall Union based on conditions met

      if (rect1.IsEmpty) return rect2;
      if (rect2.IsEmpty) return rect1;

      var partsA = rect1.GlobeRectangles( );
      var partsB = rect2.GlobeRectangles( );

      // Holds Union of all Eastern parts or No Value
      RectangleC? eastUnion = null;
      // Holds Union of all Western parts or No Value
      RectangleC? westUnion = null;

      foreach (var part in partsA) {
        if (part.IsEastbound( ))
          eastUnion = eastUnion.HasValue ? RectangleC.Union( eastUnion.Value, part ) : part;
        else
          westUnion = westUnion.HasValue ? RectangleC.Union( westUnion.Value, part ) : part;
      }
      foreach (var part in partsB) {
        if (part.IsEastbound( ))
          eastUnion = eastUnion.HasValue ? RectangleC.Union( eastUnion.Value, part ) : part;
        else
          westUnion = westUnion.HasValue ? RectangleC.Union( westUnion.Value, part ) : part;
      }

      // Case 1: One side empty
      if (!eastUnion.HasValue)
        return new LLRectangle( westUnion.Value.Left, westUnion.Value.Top, westUnion.Value.Width, westUnion.Value.Height ); // Eastern is empty
      if (!westUnion.HasValue)
        return new LLRectangle( eastUnion.Value.Left, eastUnion.Value.Top, eastUnion.Value.Width, eastUnion.Value.Height ); // Western is empty

      // need to dig further
      double eastWidth = eastUnion.Value.Width;
      double westWidth = westUnion.Value.Width;
      double top = Math.Max( eastUnion.Value.Top, westUnion.Value.Top );
      double bottom = Math.Min( eastUnion.Value.Bottom, westUnion.Value.Bottom );

      // Case 2: Full globe (both sides span 180°)
      if (eastWidth >= 180 && westWidth >= 180)
        return new LLRectangle( -180, top, 360, top - bottom );

      // Case 3: Touching at 0 deg
      if (eastUnion.Value.Left == 0 && westUnion.Value.Right == 0)
        return new LLRectangle( westUnion.Value.Left, top, eastWidth + westWidth, top - bottom );

      // Case 4: Touching at ±180 deg
      if (eastUnion.Value.Right == 180 && westUnion.Value.Left == -180)
        return new LLRectangle( eastUnion.Value.Left, top, eastWidth + westWidth, top - bottom );

      // Case 5: Gap exists — merge across the shorter gap
      double gapAtZero = eastUnion.Value.Left - westUnion.Value.Right;
      double gapAt180 = (180 - eastUnion.Value.Right) + (westUnion.Value.Left + 180);

      if (gapAtZero <= gapAt180)
        return new LLRectangle( westUnion.Value.Left, top, eastWidth + westWidth + gapAtZero, top - bottom ); // around 9 deg
      else
        return new LLRectangle( eastUnion.Value.Left, top, eastWidth + westWidth + gapAt180, top - bottom ); // around +-180 deg
    }

    /// <summary>
    ///	Inherits the dimensions of the Union of this and the other rectangle
    /// </summary>
    /// <param name="otherRect">LLRectangle to union with</param>
    public void Union( LLRectangle otherRect )
    {
      LLRectangle newLlrect = Union( this, otherRect );
      // set this to new Size and Loc
      _location = newLlrect.Location;
      _size = newLlrect.Size;
    }

    #endregion


    /// <summary>
    /// Converts the attributes of this Rectangle to a human-readable string.
    /// </summary>
    public override string ToString( )
    {
      return "{Lon=" + Lon.ToString( CultureInfo.InvariantCulture ) +
        ",Lat=" + Lat.ToString( CultureInfo.InvariantCulture )
      + ",WidthLon=" + WidthLon.ToString( CultureInfo.InvariantCulture )
      + ",HeightLat=" + HeightLat.ToString( CultureInfo.InvariantCulture )
      + "}";
    }

    /// <summary>
    /// Returns the hash code for this Rectangle structure. For information about the use of hash codes, see GetHashCode() .
    /// </summary>
    /// <returns></returns>
    public override int GetHashCode( ) => IsEmpty ? 0 : _location.GetHashCode( ) ^ _size.GetHashCode( );


    /// <summary>
    /// Tests whether obj is a Rectangle structure with the same location and size of this Rectangle structure.
    /// </summary>
    public override bool Equals( object obj )
    {
      if (obj is LLRectangle llr) {
        return Equals( llr );
      }
      return false;
    }

    /// <summary>
    /// Tests whether other has the same location and size of this Rectangle structure.
    /// </summary>
    public bool Equals( LLRectangle other )
    {
      return other.Lon == Lon
            && other.Lat == Lat
            && other.WidthLon == WidthLon
            && other.HeightLat == HeightLat;
    }


    /// <summary>
    /// Return the Eastern and Western parts of the Rectangle
    ///  as an array of RectangleC structs containing eastern and western parts of the area
    ///  Eastern parts have X>=0, Western Parts X is less than 0
    ///  For an empty item the array is empty (length=0)
    /// </summary>
    /// <returns>A RectangleC[]  (array)</returns>
#if DEBUG
    public // for Unit testing
#else
    private
#endif
    RectangleC[] GlobeRectangles( )
    {
      RectangleC[] ret = new RectangleC[0];
      // sanity shortcut
      if (IsEmpty) return ret;

      // LeftLon and RightLon are Wraped i.e. are limited at 180 and wrapped around if needed

      // Handle zero-width or full-globe rectangles (RightLon == LeftLon)
      if (RightLon == LeftLon) {
        if (WidthLon > 0) {
          // Full globe: return as a single rectangle spanning the full longitude range
          ret = new RectangleC[1];
          ret[0] = RectangleC.FromLTRB( -180, TopLat, 180, BottomLat );
        }
        // else: zero-width, return empty array
        return ret;
      }

      if ((LeftLon >= 0) && (RightLon > LeftLon)) {
        // complete in Eastern part
        ret = new RectangleC[1];
        ret[0] = RectangleC.FromLTRB( LeftLon, TopLat, RightLon, BottomLat ); // east start and end
      }
      else if ((LeftLon < 0) && (RightLon < 0) && (RightLon > LeftLon)) {
        // complete in Western part
        ret = new RectangleC[1];
        ret[0] = RectangleC.FromLTRB( LeftLon, TopLat, RightLon, BottomLat ); // west start and end
      }

      else if ((LeftLon >= 0) && (RightLon < 0)) {
        // starts in Eastern and ends in Western
        ret = new RectangleC[2];
        ret[0] = RectangleC.FromLTRB( LeftLon, TopLat, 180d, BottomLat ); // east start up to 180
        ret[1] = RectangleC.FromLTRB( -180d, TopLat, RightLon, BottomLat ); // west end from -180 to Right
      }
      else if ((LeftLon < 0) && (RightLon > 0)) {
        // rect starts in Western part and extends into the Eastern part
        ret = new RectangleC[2];
        ret[0] = RectangleC.FromLTRB( LeftLon, TopLat, 0, BottomLat ); // west start up to 0
        ret[1] = RectangleC.FromLTRB( 0, TopLat, RightLon, BottomLat ); // east rest 0 to Right
      }

      else if ((LeftLon >= 0) && (RightLon > 0) && (RightLon < LeftLon)) {
        // starts in Eastern and ends in Eastern but behind the Start (Width>180)
        ret = new RectangleC[3];
        ret[0] = RectangleC.FromLTRB( LeftLon, TopLat, 180d, BottomLat ); // east start up to 180
        ret[1] = RectangleC.FromLTRB( -180d, TopLat, 0, BottomLat ); // covers all west
        ret[2] = RectangleC.FromLTRB( 0, TopLat, RightLon, BottomLat ); // east rest 0 to Right
      }
      else if ((LeftLon < 0) && (RightLon < 0) && (RightLon < LeftLon)) {
        // rect starts in Western part and ends in Western but behind the Start, covers all of the Eastern part
        ret = new RectangleC[3];
        ret[0] = RectangleC.FromLTRB( LeftLon, TopLat, 0, BottomLat ); // west start up to 0
        ret[1] = RectangleC.FromLTRB( 0, TopLat, 180d, BottomLat ); // covers all east
        ret[2] = RectangleC.FromLTRB( -180d, TopLat, RightLon, BottomLat ); // west end -180 to Right
      }
      return ret;
    }


    //***************

    #region Legacy Code

    /*
     * 
     
    /// <summary>
    /// Determines if the specified point is contained within this Rectangle structure.
    /// </summary>
    /// <param name="lon">Lon or X of point</param>
    /// <param name="lat">Lat or Y of point</param>
    public bool Contains( double lon, double lat )
    {
      // Latitude check
      var dy = this.HeightLat - Lat;
      var ly = Geo.Wrap90( lat + dy );
      if (ly < 0) return false;
      if (ly > _size.HeightLat) return false;

      // Longitude check — handles rectangles that wrap across ±180°
      lon = Geo.Wrap180( lon );
      double leftLon = Geo.Wrap180( Lon );
      double rightLon = Geo.Wrap180( Lon + WidthLon );

      if (WidthLon >= 360) return true; // covers entire globe

      if (leftLon <= rightLon)
        return lon >= leftLon && lon <= rightLon;
      // Wraps around ±180°: valid in [leftLon, 180] or [-180, rightLon]
      return lon >= leftLon || lon <= rightLon;
    }
    /// <summary>
    /// Determines if the specified point is contained within this Rectangle structure.
    /// </summary>
    public bool Contains( LLPoint pt ) => Contains( pt.Lon, pt.Lat );

    /// <summary>
    /// Determines if the rectangular region represented by rect is entirely contained within this Rectangle structure.
    /// </summary>
    public bool Contains( LLRectangle rect )
    {
      // size exceeds our size, cannot be contained
      if (rect.WidthLon > this.WidthLon) return false;
      if (rect.HeightLat > this.HeightLat) return false;

      var tl = rect.LocationTopLeft;
      var rb = rect.LocationRightBottom;

      // All four corners must be inside (handles ±180° wrapping)
      if (!this.Contains( tl.Lon, tl.Lat )) return false;
      if (!this.Contains( rb.Lon, rb.Lat )) return false;
      if (!this.Contains( tl.Lon, rb.Lat )) return false;
      if (!this.Contains( rb.Lon, tl.Lat )) return false;

      return true;
    }

    /// <summary>
    /// True if this Rectangle Intersects with another LLRectangle
    /// i.e. has a common area
    /// </summary>§
    /// <param name="otherRect"></param>
    /// <returns>True on intersection</returns>
    public bool IntersectsWith( LLRectangle otherRect )
    {
      LLRectangle ef = Intersect( this, otherRect );
      return !ef.IsEmpty;
    }

    /// <summary>
    /// Returns a third LLRectangle that represents the intersection
    ///     of two other LLRectangles. 
    ///     If there is no intersection, an empty LLRectangle is returned.
    /// </summary>
    /// <param name="rect1">Rectangle 1</param>
    /// <param name="rect2">Rectangle 2</param>
    /// <returns>An LLRectangle</returns>
    public static LLRectangle Intersect( LLRectangle rect1, LLRectangle rect2 )
    {
      // calc defaults
      double dx = 0;
      double leftLon = Math.Max( rect1.Lon, rect2.Lon );
      double rightLon = Math.Min( rect1.Lon + rect1.WidthLon, rect2.Lon + rect2.WidthLon );

      double topLlat = Math.Min( rect1.Lat, rect2.Lat );
      double bottomLat = Math.Max( rect1.Lat - rect1.HeightLat, rect2.Lat - rect2.HeightLat );
      // check for crossing 0 or 180 - then shift all using the positive Lon 
      if ((rect1.Lon >= 0) && (rect2.Lon < 0)) {
        dx = -rect1.Lon;
        leftLon = Math.Max( Geo.Wrap180( rect1.Lon + dx ), Geo.Wrap180( rect2.Lon + dx ) );
        rightLon = Math.Min( Geo.Wrap180( rect1.Lon + dx ) + rect1.WidthLon, Geo.Wrap180( rect2.Lon + dx ) + rect2.WidthLon );
      }
      else if ((rect2.Lon >= 0) && (rect1.Lon < 0)) {
        dx = -rect2.Lon;
        leftLon = Math.Max( Geo.Wrap180( rect1.Lon + dx ), Geo.Wrap180( rect2.Lon + dx ) );
        rightLon = Math.Min( Geo.Wrap180( rect1.Lon + dx ) + rect1.WidthLon, Geo.Wrap180( rect2.Lon + dx ) + rect2.WidthLon );
      }
      // translate back to rect space
      leftLon -= dx; rightLon -= dx;

      if (rightLon >= leftLon && topLlat >= bottomLat) {
        return new LLRectangle( leftLon, topLlat, rightLon - leftLon, topLlat - bottomLat );
      }

      return Empty;
    }

    /// <summary>
    /// Intersect this LLRectangle with another LLRectangle
    /// </summary>
    /// <param name="otherRect">LLRectangle to intersect with</param>
    public void Intersect( LLRectangle otherRect )
    {
      LLRectangle ef = Intersect( this, otherRect );
      if (ef.IsEmpty) _notEmpty = false;
      _location = ef.Location;
      _size = ef.Size;
    }

    /// <summary>
    /// An LLRectangle that bounds the union of the two LLRectangles
    /// </summary>
    /// <param name="rect1">Rectangle 1</param>
    /// <param name="rect2">Rectangle 2</param>
    /// <returns>An LLRectangle</returns>
    public static LLRectangle Union( LLRectangle rect1, LLRectangle rect2 )
    {
      // calc defaults
      double dx = 0;
      double leftLon = Math.Min( rect1.Lon, rect2.Lon );
      double rightLon = Math.Max( rect1.Lon + rect1.WidthLon, rect2.Lon + rect2.WidthLon );

      double topLlat = Math.Max( rect1.Lat, rect2.Lat );
      double bottomLat = Math.Min( rect1.Lat - rect1.HeightLat, rect2.Lat - rect2.HeightLat );
      // check for crossing 0 or 180 - then shift all using the positive Lon 
      if ((rect1.Lon >= 0) && (rect2.Lon < 0)) {
        dx = -rect1.Lon;
        leftLon = Math.Min( Geo.Wrap180( rect1.Lon + dx ), Geo.Wrap180( rect2.Lon + dx ) );
        rightLon = Math.Max( Geo.Wrap180( rect1.Lon + dx ) + rect1.WidthLon, Geo.Wrap180( rect2.Lon + dx ) + rect2.WidthLon );
      }
      else if ((rect2.Lon >= 0) && (rect1.Lon < 0)) {
        dx = -rect2.Lon;
        leftLon = Math.Min( Geo.Wrap180( rect1.Lon + dx ), Geo.Wrap180( rect2.Lon + dx ) );
        rightLon = Math.Max( Geo.Wrap180( rect1.Lon + dx ) + rect1.WidthLon, Geo.Wrap180( rect2.Lon + dx ) + rect2.WidthLon );
      }
      // translate back to rect space
      leftLon -= dx; rightLon -= dx;

      return new LLRectangle( leftLon, topLlat, rightLon - leftLon, topLlat - bottomLat );
    }

    /// <summary>
    /// Union this LLRectangle with another LLRectangle
    /// </summary>
    /// <param name="otherRect">LLRectangle to union with</param>
    public void Union( LLRectangle otherRect )
    {
      LLRectangle ef = Union( this, otherRect );
      _location = ef.Location;
      _size = ef.Size;
    }


    // V2 of Operations using a transpose mapping

    // move everything by this amount
    private const double c_tx = 1000.0;

    // transpose a point into map by an amount and also wrap negative Lon points to the right side of the map
    // to use a 360x180 map
    private static PointC Transpose( LLPoint otherPoint, double tx )
    {
      var dx = otherPoint.Lon + tx;
      // map neg deg to the end of the map and move further by tx
      // -179 -> 181, -1 -> 359 (+tx)
      if (otherPoint.Lon < 0d)
        dx = 180d + (180d + otherPoint.Lon) + tx;

      var dy = otherPoint.Lat + tx;
      //*
      if (otherPoint.Lat < 0)
        dy = 90 + otherPoint.Lat + tx; // map neg deg to the end of the map
      //* /
      return new PointC( dx, dy );
    }

    // transpose an LLPoint back into our map by an amount and also wrap negative Lon points back to the left side of the map
    // from the 360x180 map
    private static LLPoint Transpose( PointC otherPoint, double tx )
    {
      var dLon = otherPoint.X - tx;

      // map points of the >180 deg part back to West (left of origin)
      // 181 -> -179, 359 -> -1 (-tx)
      if (dLon > 180)
        dLon = otherPoint.X - tx - 360d;

      var dLat = otherPoint.Y - tx;

      return new LLPoint( dLon, dLat ); // this will be wrapped my the underlying LatLon
    }


    // transpose a rectangle into map by an amount and also wrap negative Lon areas to the right side of the map
    // to use a 360x180 map
    private static RectangleC Transpose( LLRectangle otherRect, double tx )
    {
      return new RectangleC(
       Transpose( otherRect.Location, tx ),
        new SizeC( otherRect.WidthLon, otherRect.HeightLat ) );
    }

    // transpose a rectangle into map by an amount and also wrap negative Lon areas to the right side of the map
    // to use a 360x180 map
    private static LLRectangle Transpose( RectangleC otherRect, double tx )
    {
      return new LLRectangle(
       Transpose( otherRect.Location, tx ),
        new LLSize( otherRect.Width, otherRect.Height ) );
    }


    // *** V2 of Contains using a transpose mapping

    /// <summary>
    /// Determines if the specified point is contained within this Rectangle structure.
    /// </summary>
    public bool X_Contains( LLPoint coord )
    {
      // sanity shortcuts
      if (this.IsEmpty) return false;
      if (coord.IsEmpty) return false;

      var rd = Transpose( this, c_tx );
      var pd = Transpose( coord, c_tx );

      return rd.Contains( pd );
    }

    /// <summary>
    /// Determines if the specified point is contained within this Rectangle structure.
    /// </summary>
    /// <param name="lonX">Lon or X of point</param>
    /// <param name="latY">Lat or Y of point</param>
    public bool X_Contains( double lonX, double latY ) => X_Contains( new LLPoint( lonX, latY ) );


    /// <summary>
    /// Determines if the rectangular region represented by rect is entirely contained within this Rectangle structure.
    /// </summary>
    public bool X_Contains( LLRectangle otherRect )
    {
      // sanity shortcuts
      if (this.IsEmpty) return false;
      if (otherRect.IsEmpty) return false;

      RectangleC rd = Transpose( this, c_tx );
      RectangleC rcd = Transpose( otherRect, c_tx );

      return rd.Contains( rcd );
    }

    // *** V2 of Intersect using a transpose mapping

    /// <summary>
    /// Returns a third LLRectangle that represents the intersection
    ///     of two other LLRectangles. 
    ///     If there is no intersection, an empty LLRectangle is returned.
    /// </summary>
    /// <param name="rect1">Rectangle 1</param>
    /// <param name="rect2">Rectangle 2</param>
    /// <returns>An LLRectangle</returns>
    public static LLRectangle X_Intersect( LLRectangle rect1, LLRectangle rect2 )
    {
      // sanity shortcuts
      if (rect1.IsEmpty) return Empty;
      if (rect1.IsEmpty) return Empty;

      RectangleC rc1 = Transpose( rect1, c_tx );
      RectangleC rc2 = Transpose( rect2, c_tx );

      var rcOut = RectangleC.Intersect( rc1, rc2 );
      if (rcOut.IsEmpty) return Empty;

      // now we need to transpose it back to the original system and return the LLRectangle
      return Transpose( rcOut, c_tx );
    }

    /// <summary>
    /// True if this Rectangle Intersects with another LLRectangle
    /// i.e. has a common area
    /// </summary>§
    /// <param name="otherRect"></param>
    /// <returns>True on intersection</returns>
    public bool X_IntersectsWith( LLRectangle otherRect )
    {
      // sanity shortcuts
      if (this.IsEmpty) return false;
      if (otherRect.IsEmpty) return false;

      RectangleC rd = Transpose( this, c_tx );
      RectangleC rcd = Transpose( otherRect, c_tx );

      return rd.IntersectsWith( rcd );
    }

    /// <summary>
    /// Intersect this LLRectangle with another LLRectangle
    /// </summary>
    /// <param name="otherRect">LLRectangle to intersect with</param>
    public void X_Intersect( LLRectangle otherRect )
    {
      // sanity shortcuts
      if (this.IsEmpty) return;
      if (otherRect.IsEmpty) return;

      var rcNew = Intersect( this, otherRect );
      if (rcNew.IsEmpty) _notEmpty = false;
      _location = rcNew.Location;
      _size = rcNew.Size;
    }

    */


    #endregion

  }

  /// <summary>
  /// Helper to know if a RectangleC is East or West bound in our coordinate system
  /// </summary>
  internal static class RectangleC_Extensions
  {
    /// <summary>
    /// Eastbound Rect >=0 deg LON
    /// </summary>
    public static bool IsEastbound( this RectangleC rect ) => rect.X >= 0;

    /// <summary>
    /// Westbound Rect less than 0 deg LON
    /// </summary>
    /// <param name="rect"></param>
    /// <returns></returns>
    public static bool IsWestbound( this RectangleC rect ) => rect.X < 0;

  }


}
