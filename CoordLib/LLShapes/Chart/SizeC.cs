using System;
using System.Globalization;

namespace CoordLib.LLShapes.Chart
{
  /// <summary>
  /// 
  /// A Size used for Chart ops, SizeC may have negative dimensions
  ///   The Chart namespace has a XY coord sytem with Origin at (0,0) where +X goes to the right and +Y goes upwards
  ///   Size dimensions are constrained with epsilon Min (see below c_epsMin)
  ///   
  /// Essentially a copy of System.Drawing.SizeF with doubles
  /// 
  /// </summary>
  [Serializable]
  public struct SizeC : IEquatable<SizeC>, IComparable<SizeC>
  {
    /// <summary>
    ///	Empty Field
    /// </summary>
    public static readonly SizeC Empty; // 0,0 is an empty SizeC

    /// <summary>
    /// Add sz1 and sz2
    /// </summary>
    /// <returns>The resulting SizeC</returns>
    public static SizeC Add( SizeC sz1, SizeC sz2 ) => new SizeC( sz1.Width + sz2.Width, sz1.Height + sz2.Height );

    /// <summary>
    ///	Addition of two SizeC
    /// </summary>
    public static SizeC operator +( SizeC sz1, SizeC sz2 ) => Add( sz1, sz2 );

    /// <summary>
    /// Subtract sz2 from sz1
    /// </summary>
    /// <returns>The resulting SizeC</returns>
    public static SizeC Subtract( SizeC sz1, SizeC sz2 ) => new SizeC( sz1.Width - sz2.Width, sz1.Height - sz2.Height );

    /// <summary>
    ///	Subtraction of two SizeC (sz1 - sz2)
    /// </summary>
    public static SizeC operator -( SizeC sz1, SizeC sz2 ) => Subtract( sz1, sz2 );

    /// <summary>
    ///	Equality
    /// </summary>
    public static bool operator ==( SizeC sz1, SizeC sz2 ) => (sz1.Width == sz2.Width) && (sz1.Height == sz2.Height);

    /// <summary>
    ///	Inequality
    /// </summary>
    public static bool operator !=( SizeC sz1, SizeC sz2 ) => (sz1.Width != sz2.Width) || (sz1.Height != sz2.Height);


    /// <summary>
    ///	SizeC to PointC Conversion, X-> width, Y-> height
    /// </summary>
    public static explicit operator PointC( SizeC size ) => new PointC( size.Width, size.Height );


    // *** STRUCT

    // local fields
    private double _width;
    private double _height;

    // minimum, less is to be considered as zero
    private const double c_epsMin = 1e-8;

    // constrain values to +-c_epsMin
    private static double Constrain( double v )
    {
      if (v == 0d) return v;
      if (v > 0) { if (v < c_epsMin) return 0d; else return v; }
      else { if (v < -c_epsMin) return 0d; else return v; }
    }

    /// <summary>
    ///	cTor:
    /// </summary>
    public SizeC( double width, double height )
    {
      this._width = Constrain( width );
      this._height = Constrain( height );
    }

    /// <summary>
    ///	cTor:
    /// </summary>
    public SizeC( int width, int height )
    {
      // int does not need to be constrained
      this._width = width; 
      this._height = height;
    }

    /// <summary>
    ///	cTor:
    /// </summary>
    public SizeC( PointC pt )
    {
      _width = Constrain( pt.X );
      _height = Constrain( pt.Y );
    }


    /// <summary>
    ///	Get: IsEmpty Property
    /// </summary>
    public bool IsEmpty => (_width == 0d) && (_height == 0d); // interns are already constrained, no further check needed

    /// <summary>
    ///	Get;Set: Width Property
    /// </summary>
    public double Width {
      get => _width;
      set => _width = Constrain( value );
    }

    /// <summary>
    ///	Get;Set: Height Property
    /// </summary>
    public double Height {
      get => _height;
      set => _height = Constrain( value );
    }


    /// <summary>
    ///	ToString Method
    /// </summary>
    ///
    /// <remarks>
    ///	Formats the SizeD as a string in coordinate notation.
    /// </remarks>
    public override string ToString( ) => string.Format( CultureInfo.InvariantCulture, "{{Width={0},Height={1}}}", _width, _height );

    /// <summary>
    ///	GetHashCode Method
    /// </summary>
    ///
    /// <remarks>
    ///	Calculates a hashing value.
    /// </remarks>
    public override int GetHashCode( ) => IsEmpty ? 0 : _width.GetHashCode( ) ^ _height.GetHashCode( );

    /// <summary>
    ///	Equals Method
    /// </summary>
    ///
    /// <remarks>
    ///	Checks equivalence of this SizeC and another object.
    /// </remarks>
    public override bool Equals( object obj )
    {
      if (obj is SizeC other) {
        return this.Equals( other );
      }
      return false;
    }

    /// <summary>
    ///	Equals Method
    /// </summary>
    ///
    /// <remarks>
    ///	Checks equivalence of this SizeC and another SizeC.
    /// </remarks>
    public bool Equals( SizeC other ) => this == other;

    /// <summary>
    /// Compare the size and return the result based on the area contained
    /// </summary>
    public int CompareTo( SizeC other )
    {
      // sanity shortcuts
      if (IsEmpty && other.IsEmpty) return 0;
      if (other.IsEmpty) return 1;
      if (IsEmpty) return -1;

      return (Width * Height).CompareTo( other.Width * other.Height );
    }
  }
}

