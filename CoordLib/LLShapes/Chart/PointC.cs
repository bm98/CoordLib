using System;

using System.ComponentModel;
using System.Globalization;

namespace CoordLib.LLShapes.Chart
{
  /// <summary>
  /// A Point used for Chart ops
  ///   The Chart namespace has a XY coord sytem with Origin at (0,0) where +X goes to the right and +Y goes upwards
  /// 
  /// Essentially a copy of System.Drawing.PointF with doubles with some modifications
  /// 
  /// </summary>
  [Serializable]
  public struct PointC : IEquatable<PointC>
  {
    /// <summary>
    ///	Empty  Field
    /// </summary>
    public static readonly PointC Empty = new PointC { _x = double.NaN, _y = double.NaN };

    /// <summary>
    ///	Addition of two PointC
    /// </summary>
    public static PointC operator +( PointC pt1, PointC pt2 ) => new PointC( pt1.X + pt2.X, pt1.Y + pt2.Y );

    /// <summary>
    ///	Subtraction of two PointC (pt1 - pt2)
    /// </summary>
    public static PointC operator -( PointC pt1, PointC pt2 ) => new PointC( pt1.X - pt2.X, pt1.Y - pt2.Y );

    /// <summary>
    /// Add a SizeC dimension to a PointC where width displaces X and height displaces Y
    /// </summary>
    public static PointC Add( PointC pt, SizeC sz ) => new PointC( pt.X + sz.Width, pt.Y + sz.Height );

    /// <summary>
    ///	Addition: returns the Point pt offset by Size sz 
    /// </summary>
    public static PointC operator +( PointC pt, SizeC sz ) => new PointC( pt.X + sz.Width, pt.Y + sz.Height );

    /// <summary>
    /// Subtract a SizeC dimension from a PointC where width displaces X and height displaces Y
    /// </summary>
    public static PointC Subtract( PointC pt, SizeC sz ) => new PointC( pt.X - sz.Width, pt.Y - sz.Height );

    /// <summary>
    ///	Subtraction: returns the Point pt negative offset by Size sz 
    /// </summary>
    public static PointC operator -( PointC pt, SizeC sz ) => new PointC( pt.X - sz.Width, pt.Y - sz.Height );

    /// <summary>
    ///	Equality Operator
    /// </summary>
    public static bool operator ==( PointC left, PointC right ) => left.X == right.X && left.Y == right.Y;

    /// <summary>
    ///	Inequality Operator
    /// </summary>
    public static bool operator !=( PointC left, PointC right ) => left.X != right.X || left.Y != right.Y;

    /// <summary>
    ///	PointC to SizeC Conversion, x -> Width, x -> Height
    /// </summary>
    public static explicit operator SizeC( PointC p ) => new SizeC( p.X, p.Y );



    // local fields
    private double _x;
    private double _y;


    /// <summary>
    ///	cTor: Creates a PointC from a specified x,y coordinate pair.
    /// </summary>
    public PointC( double x, double y )
    {
      this._x = x;
      this._y = y;
    }
    /// <summary>
    ///	cTor: Creates a PointC from a specified x,y coordinate pair.
    /// </summary>
    public PointC( int x, int y )
    {
      this._x = x;
      this._y = y;
    }

    /// <summary>
    ///	cTor: Creates a PointC from a Size value.
    /// </summary>
    public PointC( SizeC sz )
    {
      _x = sz.Width;
      _y = sz.Height;
    }


    /// <summary>
    ///	Get: Indicates Empty struct i.e. if either X or Y is NaN.
    /// </summary>
    public bool IsEmpty => double.IsNaN( _x ) || double.IsNaN( _y );

    /// <summary>
    ///	Get;Set: The X coordinate of the PointC.
    /// </summary>
    public double X {
      get => _x;
      set => _x = value;
    }

    /// <summary>
    ///	Get;Set: The Y coordinate of the PointC.
    /// </summary>
    public double Y {
      get => _y;
      set => _y = value;
    }


    /// <summary>
    ///	Moves the PointC a specified distance.
    /// </summary>
    public void Offset( double dx, double dy )
    {
      _x += dx;
      _y += dy;
    }

    /// <summary>
    ///	Moves the PointC a specified distance.
    /// </summary>
    public void Offset( int dx, int dy ) => Offset( (double)dx, (double)dy );

    /// <summary>
    /// Offset this PointC by the values of the given PointC
    /// </summary>
    /// <param name="p">PointC argument</param>
    public void Offset( PointC p ) => Offset( p.X, p.Y );


    /// <summary>
    ///	Formats the PointC as a string in coordinate notation.
    /// </summary>
    public override string ToString( )
    {
      return string.Format( CultureInfo.InvariantCulture, "{{X={0},Y={1}}}", _x, _y );
    }

    /// <summary>
    ///	Calculates a hashing value.
    /// </summary>
    public override int GetHashCode( ) => IsEmpty ? 0 : _x.GetHashCode( ) ^ _y.GetHashCode( );

    /// <summary>
    ///	Checks equivalence of this PointC and another object.
    /// </summary>
    public override bool Equals( object obj )
    {
      if (obj is PointC other) {
        return this.Equals( other );
      }
      return false;
    }

    /// <summary>
    ///	Checks equivalence of this PointC and another PointC.
    /// </summary>
    public bool Equals( PointC other ) => this == other;

  }
}

