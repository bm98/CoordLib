using System;
using System.Globalization;

namespace CoordLib.LLShapes.Chart
{
  /// <summary>
  /// A Rectangle used for Chart ops, RectangleC.Size may have negative dimensions
  ///   The Chart namespace has a XY coord sytem with Origin at (0,0) where +X goes to the right and +Y goes upwards
  ///   Size dimensions are constrained with epsilon Min (see below c_epsMin)
  ///   
  ///   ==> ** The Rectangles Origin is the TopLeft Corner **
  ///   
  /// Essentially a copy of RectangleF with doubles but modified for the inverted Y axis (System.Drawing is upside down)
  /// 
  /// </summary>
  [Serializable]
  public struct RectangleC : IEquatable<RectangleC>
  {
    /// <summary>
    ///	Empty Field
    /// </summary>
    public static readonly RectangleC Empty = new RectangleC( PointC.Empty, SizeC.Empty );

    /// <summary>
    ///	Equality Operator
    /// </summary>
    public static bool operator ==( RectangleC left, RectangleC right )
    {
      return (left._location == right._location) && (left._size == right._size);
    }

    /// <summary>
    ///	Inequality Operator
    /// </summary>
    public static bool operator !=( RectangleC left, RectangleC right )
    {
      return (left._location != right._location) || (left._size != right._size);
    }

    /// <summary>
    ///	FromLTRB Method
    ///	Produces a RectangleC structure from left, top, right, and bottom coordinates.
    /// </summary>
    public static RectangleC FromLTRB( double left, double top, double right, double bottom )
    {
      return new RectangleC( left, top, right - left, top - bottom );
    }


    // *** STRUCT


    // local fields
    private PointC _location;
    private SizeC _size;

    /// <summary>
    ///	True when Empty
    /// </summary>
    public bool IsEmpty => _location.IsEmpty || _size.IsEmpty;

    /// <summary>
    ///	Get;Set: The Width of the RectangleC.
    /// </summary>
    public double Width {
      get => _size.Width;
      set => _size.Width = value;
    }

    /// <summary>
    ///	Get;Set: The Height of the RectangleC.
    /// </summary>
    public double Height {
      get => _size.Height;
      set => _size.Height = value;
    }

    /// <summary>
    ///	Get;Set: The X coordinate of the RectangleC.
    /// </summary>
    public double X {
      get => _location.X;
      set => _location.X = value;
    }

    /// <summary>
    ///	Get;Set: The Y coordinate of the RectangleC.
    /// </summary>
    public double Y {
      get => _location.Y;
      set => _location.Y = value;
    }

    /// <summary>
    ///	Get,Set:The Location of the top-left corner of the RectangleC.
    /// </summary>
    public PointC Location {
      get => _location;
      set => _location = value;
    }

    /// <summary>
    ///	Get,Set: The Size of the RectangleC.
    /// </summary>
    public SizeC Size {
      get => _size;
      set => _size = value;
    }

    /// <summary>
    ///	Get: The X coordinate of the left edge of the RectangleC.
    /// </summary>
    public double Left => X;

    /// <summary>
    ///	Get: The X coordinate of the right edge of the RectangleC.
    /// </summary>
    public double Right => X + Width;

    /// <summary>
    ///	Get: The Y coordinate of the top edge of the RectangleC.
    /// </summary>
    public double Top => Y;

    /// <summary>
    ///	Get: The Y coordinate of the bottom edge of the RectangleC.
    /// </summary>
    public double Bottom => Y - Height; // Y is upright now


    /// <summary>
    ///	cTor: Creates a RectangleC from a specified x,y location and width and height values.
    /// </summary>
    public RectangleC( double x, double y, double width, double height )
    {
      this._location = new PointC( x, y );
      this._size = new SizeC( width, height );
    }

    /// <summary>
    ///	cTor: Creates a RectangleC from PointC and SizeC values.
    /// </summary>
    public RectangleC( PointC location, SizeC size )
    {
      _location = location;
      _size = size;
    }


    /// <summary>
    ///	Moves the RectangleC a specified distance.
    /// </summary>
    public void Offset( double x, double y ) => _location.Offset( x, y );

    /// <summary>
    ///	Moves the RectangleC a specified distance.
    /// </summary>
    public void Offset( PointC pos ) => Offset( pos.X, pos.Y );


    /// <summary>
    ///	Produces a new RectangleC by inflating an existing 
    ///	RectangleC by the specified coordinate values.
    /// </summary>
    public static RectangleC Inflate( RectangleC rect, double x, double y )
    {
      RectangleC ir = new RectangleC( rect.X, rect.Y, rect.Width, rect.Height );
      ir.Inflate( x, y );
      return ir;
    }

    /// <summary>
    ///	Inflates the RectangleC by a specified width and height.
    /// </summary>
    public void Inflate( double x, double y ) => Inflate( new SizeC( x, y ) );


    /// <summary>
    ///	Inflates the RectangleC by a specified Size.
    /// </summary>
    public void Inflate( SizeC size )
    {
      _location.Offset( -size.Width, -size.Height );
      _size += size;
      _size += size;
      /*
        width += size.Width * 2;
        height += size.Height * 2;
      */
    }


    /// <summary>
    ///	Checks if an x,y coordinate lies within this RectangleC.
    /// </summary>
    public bool Contains( double x, double y )
    {
      return x >= Left && x <= Right
          && y <= Top && y >= Bottom; // Y is upright now
    }

    /// <summary>
    ///	Checks if a Point lies within this RectangleC.
    /// </summary>
    public bool Contains( PointC pt ) => Contains( pt.X, pt.Y );

    /// <summary>
    ///	Checks if a RectangleC lies entirely within this RectangleC.
    /// </summary>
    public bool Contains( RectangleC rect )
    {
      return X <= rect.X && Right >= rect.Right
          && Y >= rect.Y && Bottom <= rect.Bottom; // Y is upright now
    }

    /// <summary>
    ///	Checks if a RectangleC intersects with this one.
    /// </summary>
    public bool IntersectsWith( RectangleC rect )
    {
      return !(Left >= rect.Right || Right <= rect.Left
            || Top <= rect.Bottom || Bottom >= rect.Top); // Y is upright now
    }

    // special seems a .NET behavior
    private bool IntersectsWithInclusive( RectangleC r )
    {
      return !(Left > r.Right || Right < r.Left
            || Top < r.Bottom || Bottom > r.Top); // Y is upright now
    }

    /// <summary>
    ///	Produces a new RectangleC by intersecting 2 existing RectangleCs. Returns null if there is no intersection.
    /// </summary>
    public static RectangleC Intersect( RectangleC rect1, RectangleC rect2 )
    {
      // MS.NET returns a non-empty rectangle if the two rectangles
      // touch each other
      if (!rect1.IntersectsWithInclusive( rect2 )) return Empty;

      return FromLTRB(
          Math.Max( rect1.Left, rect2.Left ),
          Math.Min( rect1.Top, rect2.Top ), // Math.Max( a.Top, b.Top ), // Y is upright now
          Math.Min( rect1.Right, rect2.Right ),
          Math.Max( rect1.Bottom, rect2.Bottom )  // Math.Min( a.Bottom, b.Bottom ) 
          );
    }

    /// <summary>
    ///	Replaces the RectangleC with the intersection of itself and another RectangleC.
    /// </summary>
    public void Intersect( RectangleC rect ) => this = Intersect( this, rect );

    /// <summary>
    ///	Produces a new RectangleC from the union of 2 existing RectangleCs.
    /// </summary>
    public static RectangleC Union( RectangleC rect1, RectangleC rect2 )
    {
      return FromLTRB(
          Math.Min( rect1.Left, rect2.Left ),
          Math.Max( rect1.Top, rect2.Top ), // Y is upright now, was Math.Min( a.Top, b.Top ), // 
          Math.Max( rect1.Right, rect2.Right ),
          Math.Min( rect1.Bottom, rect2.Bottom ) //Y is upright now, was Math.Max( a.Bottom, b.Bottom ) 
          );
    }

    /// <summary>
    ///	Inherits the dimensions of the Union of this and the other rectangle
    /// </summary>
    public void Union( RectangleC otherRect )
    {
      var newRect = Union( this, otherRect );
      // set this to new Size and Loc
      _location = newRect.Location;
      _size = newRect.Size;
    }


    /// <summary>
    ///	Formats the RectangleC in (x,y),w,h notation.
    /// </summary>
    public override string ToString( )
    {
      return string.Format( CultureInfo.InvariantCulture, "{({X={0},Y={1}),Width={2},Height={3}}}", _location.X, _location.Y, _size.Width, _size.Height );
    }

    /// <summary>
    ///	Calculates a hashing value.
    /// </summary>
    public override int GetHashCode( ) => IsEmpty ? 0 : _location.GetHashCode( ) ^ _size.GetHashCode( );

    /// <summary>
    ///	Checks equivalence of this RectangleC and an object.
    /// </summary>
    public override bool Equals( object obj )
    {
      if (obj is RectangleC other) {
        return this.Equals( other );
      }
      return false;
    }

    /// <summary>
    ///	Checks equivalence of this RectangleC and an object.
    /// </summary>
    public bool Equals( RectangleC other ) => this == other;

  }
}
