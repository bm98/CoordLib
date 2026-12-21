using Microsoft.VisualStudio.TestTools.UnitTesting;

using System;

using System.Drawing;

using CoordLib.MercatorTiles;

namespace NTEST_CoordLib
{
    /// <summary>
    /// Golden-value tests locking down the CURRENT behavior of the internal QuadOp
    /// helper before any refactoring. If a test fails after a refactor, the refactor
    /// changed observable behavior - that is the point of these tests.
    /// </summary>
    [TestClass]
    public class QuadTests
    {

        #region LastQ / HigherLevel

        [TestMethod]
        public void TestLastQ()
        {
            // current behavior: null/empty/whitespace -> ""
            Assert.AreEqual( "", QuadOp.LastQ( null ) );
            Assert.AreEqual( "", QuadOp.LastQ( "" ) );
            Assert.AreEqual( "", QuadOp.LastQ( " " ) );

            Assert.AreEqual( "0", QuadOp.LastQ( "0" ) );
            Assert.AreEqual( "3", QuadOp.LastQ( "3" ) );
            Assert.AreEqual( "2", QuadOp.LastQ( "12" ) );
            Assert.AreEqual( "3", QuadOp.LastQ( "123" ) );
        }

        [TestMethod]
        public void TestHigherLevel()
        {
            // current behavior: length < 2 -> "" (zoom 0 / zoom 1 have no higher level)
            Assert.AreEqual( "", QuadOp.HigherLevel( "" ) );
            Assert.AreEqual( "", QuadOp.HigherLevel( "0" ) );
            Assert.AreEqual( "", QuadOp.HigherLevel( "3" ) );

            Assert.AreEqual( "1", QuadOp.HigherLevel( "12" ) );
            Assert.AreEqual( "12", QuadOp.HigherLevel( "123" ) );
            Assert.AreEqual( "0123", QuadOp.HigherLevel( "01234" ) );
        }

        #endregion

        #region CheckQuad / ZoomLevel / QuadAtZoom

        [TestMethod]
        public void TestCheckQuad()
        {
            Assert.IsFalse( QuadOp.CheckQuad( null ) );
            Assert.IsTrue( QuadOp.CheckQuad( "" ) );   // empty counts as valid input

            Assert.IsTrue( QuadOp.CheckQuad( "0" ) );
            Assert.IsTrue( QuadOp.CheckQuad( "3" ) );
            Assert.IsTrue( QuadOp.CheckQuad( "12" ) );
            Assert.IsTrue( QuadOp.CheckQuad( "0123" ) );

            Assert.IsFalse( QuadOp.CheckQuad( "4" ) );      // only 0..3 allowed
            Assert.IsFalse( QuadOp.CheckQuad( "1a" ) );
            Assert.IsFalse( QuadOp.CheckQuad( "1 2" ) );
            Assert.IsFalse( QuadOp.CheckQuad( "12-" ) );

            // 23 valid digits exceed the max length of 22
            Assert.IsFalse( QuadOp.CheckQuad( new string( '1', 23 ) ) );
            // 22 valid digits are fine
            Assert.IsTrue( QuadOp.CheckQuad( new string( '1', 22 ) ) );
        }

        [TestMethod]
        public void TestZoomLevel()
        {
            Assert.AreEqual( (ushort)0, QuadOp.ZoomLevel( "" ) );
            Assert.AreEqual( (ushort)1, QuadOp.ZoomLevel( "2" ) );
            Assert.AreEqual( (ushort)2, QuadOp.ZoomLevel( "12" ) );
            Assert.AreEqual( (ushort)22, QuadOp.ZoomLevel( "1234567890123456789012" ) );
        }

        [TestMethod]
        public void TestQuadAtZoom()
        {
            Assert.AreEqual( "12", QuadOp.QuadAtZoom( "123", 2 ) );
            Assert.AreEqual( "1", QuadOp.QuadAtZoom( "123", 1 ) );
            Assert.AreEqual( "", QuadOp.QuadAtZoom( "123", 0 ) );

            // cannot reduce -> returns the argument unchanged
            Assert.AreEqual( "12", QuadOp.QuadAtZoom( "12", 2 ) );
            Assert.AreEqual( "12", QuadOp.QuadAtZoom( "12", 5 ) );

            // empty input
            Assert.AreEqual( "", QuadOp.QuadAtZoom( "", 0 ) );
            Assert.AreEqual( "", QuadOp.QuadAtZoom( "", 3 ) );
        }

        #endregion

        #region Includes / IsPartOf

        [TestMethod]
        public void TestIncludes()
        {
            Assert.IsTrue( QuadOp.Includes( "", "" ) );
            Assert.IsTrue( QuadOp.Includes( "", "12" ) );    // empty quad is part of everything
            Assert.IsTrue( QuadOp.Includes( "1", "12" ) );
            Assert.IsTrue( QuadOp.Includes( "12", "123" ) );
            Assert.IsTrue( QuadOp.Includes( "12", "12" ) );  // same zoom counts as included

            Assert.IsFalse( QuadOp.Includes( "12", "1" ) );   // other shorter -> no
            Assert.IsFalse( QuadOp.Includes( "1", "2" ) );
            Assert.IsFalse( QuadOp.Includes( "123", "12" ) ); // other shorter -> no
            Assert.IsFalse( QuadOp.Includes( "12", "13" ) );
        }

        [TestMethod]
        public void TestIsPartOf()
        {
            Assert.IsTrue( QuadOp.IsPartOf( "12", "1" ) );
            Assert.IsTrue( QuadOp.IsPartOf( "123", "12" ) );
            Assert.IsTrue( QuadOp.IsPartOf( "12", "12" ) );

            Assert.IsFalse( QuadOp.IsPartOf( "1", "12" ) );
            Assert.IsFalse( QuadOp.IsPartOf( "2", "1" ) );
        }

        #endregion

        #region LeftQ / RightQ / AboveQ / BelowQ (all 16 zoom-2 keys)

        [TestMethod]
        public void TestLeftQ()
        {
            Assert.AreEqual( "", QuadOp.LeftQ( "" ) );

            // zoom 1: borrow propagates into the (empty) higher level
            Assert.AreEqual( "1", QuadOp.LeftQ( "0" ) );
            Assert.AreEqual( "0", QuadOp.LeftQ( "1" ) );
            Assert.AreEqual( "3", QuadOp.LeftQ( "2" ) );
            Assert.AreEqual( "2", QuadOp.LeftQ( "3" ) );

            // zoom 2
            Assert.AreEqual( "01", QuadOp.LeftQ( "10" ) );
            Assert.AreEqual( "10", QuadOp.LeftQ( "11" ) );
            Assert.AreEqual( "03", QuadOp.LeftQ( "12" ) );
            Assert.AreEqual( "12", QuadOp.LeftQ( "13" ) );
            Assert.AreEqual( "31", QuadOp.LeftQ( "20" ) );
            Assert.AreEqual( "20", QuadOp.LeftQ( "21" ) );
            Assert.AreEqual( "33", QuadOp.LeftQ( "22" ) );
            Assert.AreEqual( "22", QuadOp.LeftQ( "23" ) );
            Assert.AreEqual( "21", QuadOp.LeftQ( "30" ) );
            Assert.AreEqual( "30", QuadOp.LeftQ( "31" ) );
            Assert.AreEqual( "23", QuadOp.LeftQ( "32" ) );
            Assert.AreEqual( "32", QuadOp.LeftQ( "33" ) );
        }

        [TestMethod]
        public void TestRightQ()
        {
            Assert.AreEqual( "", QuadOp.RightQ( "" ) );

            // zoom 1
            Assert.AreEqual( "1", QuadOp.RightQ( "0" ) );
            Assert.AreEqual( "0", QuadOp.RightQ( "1" ) );
            Assert.AreEqual( "3", QuadOp.RightQ( "2" ) );
            Assert.AreEqual( "2", QuadOp.RightQ( "3" ) );

            // zoom 2
            Assert.AreEqual( "11", QuadOp.RightQ( "10" ) );
            Assert.AreEqual( "00", QuadOp.RightQ( "11" ) );
            Assert.AreEqual( "13", QuadOp.RightQ( "12" ) );
            Assert.AreEqual( "02", QuadOp.RightQ( "13" ) );
            Assert.AreEqual( "21", QuadOp.RightQ( "20" ) );
            Assert.AreEqual( "30", QuadOp.RightQ( "21" ) );
            Assert.AreEqual( "23", QuadOp.RightQ( "22" ) );
            Assert.AreEqual( "32", QuadOp.RightQ( "23" ) );
            Assert.AreEqual( "31", QuadOp.RightQ( "30" ) );
            Assert.AreEqual( "20", QuadOp.RightQ( "31" ) );
            Assert.AreEqual( "33", QuadOp.RightQ( "32" ) );
            Assert.AreEqual( "22", QuadOp.RightQ( "33" ) );
        }

        [TestMethod]
        public void TestAboveQ()
        {
            Assert.AreEqual( "", QuadOp.AboveQ( "" ) );

            // zoom 1: vertical wrap at the map top (AboveQ("0") -> "2") - locked as-is,
            // semantics change is a separate decision (plan item 7)
            Assert.AreEqual( "2", QuadOp.AboveQ( "0" ) );
            Assert.AreEqual( "3", QuadOp.AboveQ( "1" ) );
            Assert.AreEqual( "0", QuadOp.AboveQ( "2" ) );
            Assert.AreEqual( "1", QuadOp.AboveQ( "3" ) );

            // zoom 2
            Assert.AreEqual( "32", QuadOp.AboveQ( "10" ) );
            Assert.AreEqual( "33", QuadOp.AboveQ( "11" ) );
            Assert.AreEqual( "10", QuadOp.AboveQ( "12" ) );
            Assert.AreEqual( "11", QuadOp.AboveQ( "13" ) );
            Assert.AreEqual( "02", QuadOp.AboveQ( "20" ) );
            Assert.AreEqual( "03", QuadOp.AboveQ( "21" ) );
            Assert.AreEqual( "20", QuadOp.AboveQ( "22" ) );
            Assert.AreEqual( "21", QuadOp.AboveQ( "23" ) );
            Assert.AreEqual( "12", QuadOp.AboveQ( "30" ) );
            Assert.AreEqual( "13", QuadOp.AboveQ( "31" ) );
            Assert.AreEqual( "30", QuadOp.AboveQ( "32" ) );
            Assert.AreEqual( "31", QuadOp.AboveQ( "33" ) );
        }

        [TestMethod]
        public void TestBelowQ()
        {
            Assert.AreEqual( "", QuadOp.BelowQ( "" ) );

            // zoom 1: vertical wrap at the map bottom (BelowQ("2") -> "0") - locked as-is
            Assert.AreEqual( "2", QuadOp.BelowQ( "0" ) );
            Assert.AreEqual( "3", QuadOp.BelowQ( "1" ) );
            Assert.AreEqual( "0", QuadOp.BelowQ( "2" ) );
            Assert.AreEqual( "1", QuadOp.BelowQ( "3" ) );

            // zoom 2
            Assert.AreEqual( "12", QuadOp.BelowQ( "10" ) );
            Assert.AreEqual( "13", QuadOp.BelowQ( "11" ) );
            Assert.AreEqual( "30", QuadOp.BelowQ( "12" ) );
            Assert.AreEqual( "31", QuadOp.BelowQ( "13" ) );
            Assert.AreEqual( "22", QuadOp.BelowQ( "20" ) );
            Assert.AreEqual( "23", QuadOp.BelowQ( "21" ) );
            Assert.AreEqual( "00", QuadOp.BelowQ( "22" ) );
            Assert.AreEqual( "01", QuadOp.BelowQ( "23" ) );
            Assert.AreEqual( "32", QuadOp.BelowQ( "30" ) );
            Assert.AreEqual( "33", QuadOp.BelowQ( "31" ) );
            Assert.AreEqual( "10", QuadOp.BelowQ( "32" ) );
            Assert.AreEqual( "11", QuadOp.BelowQ( "33" ) );
        }

        #endregion

        #region Around9 / Around49EX

        [TestMethod]
        public void TestAround9Zoom1()
        {
            // degenerate ring at zoom 1 - locked as-is
            string[] ret = QuadOp.Around9( "1" );
            CollectionAssert.AreEqual(
                new[] { "1", "0", "2", "3", "2", "0", "2", "3", "2" }, ret );
        }

        [TestMethod]
        public void TestAround9Zoom2()
        {
            string[] ret = QuadOp.Around9( "12" );
            CollectionAssert.AreEqual(
                new[] { "12", "03", "01", "10", "11", "13", "31", "30", "21" }, ret );
        }

        [TestMethod]
        public void TestAround49EX()
        {
            // input at zoom 3 -> 16 quads at zoom 2
            string[] ret = QuadOp.Around49EX( "123" );
            CollectionAssert.AreEqual(
                new[] {
                    "12", "03", "01", "10", "11", "13", "31", "30", "21",
                    "00", "02", "20", "22", "33", "32", "23"
                }, ret );
        }

        #endregion

        #region LastDigit / invalid digits

        [TestMethod]
        public void TestLastDigit()
        {
            // contract: '\0' for null/empty/whitespace - never equals '0'..'3'
            Assert.AreEqual( '\0', QuadOp.LastDigit( null ) );
            Assert.AreEqual( '\0', QuadOp.LastDigit( "" ) );
            Assert.AreEqual( '\0', QuadOp.LastDigit( " " ) );

            Assert.AreEqual( '0', QuadOp.LastDigit( "0" ) );
            Assert.AreEqual( '3', QuadOp.LastDigit( "3" ) );
            Assert.AreEqual( '2', QuadOp.LastDigit( "12" ) );
            Assert.AreEqual( '3', QuadOp.LastDigit( "123" ) );
        }

        [TestMethod]
        public void TestInvalidDigits()
        {
            // locked behavior for invalid input (old recursion semantics):
            // an invalid digit in the prefix is dropped, borrow digits are kept

            // invalid digit as the last character -> whole call returns ""
            Assert.AreEqual( "", QuadOp.LeftQ( "x" ) );
            Assert.AreEqual( "", QuadOp.LeftQ( "1x" ) );
            Assert.AreEqual( "", QuadOp.RightQ( "x" ) );
            Assert.AreEqual( "", QuadOp.AboveQ( "x" ) );
            Assert.AreEqual( "", QuadOp.BelowQ( "x" ) );

            // invalid digit after borrow digits -> prefix dropped, borrow digits kept
            Assert.AreEqual( "1", QuadOp.LeftQ( "x0" ) );
            Assert.AreEqual( "31", QuadOp.LeftQ( "x20" ) );
            Assert.AreEqual( "0", QuadOp.RightQ( "x1" ) );
            Assert.AreEqual( "2", QuadOp.AboveQ( "x0" ) );
            Assert.AreEqual( "0", QuadOp.BelowQ( "x2" ) );

            // invalid digit before a stop digit -> kept in the unchanged prefix
            Assert.AreEqual( "x0", QuadOp.LeftQ( "x1" ) );

            // whitespace digit after a borrow digit behaves like an invalid digit
            Assert.AreEqual( "1", QuadOp.LeftQ( " 0" ) );
        }

        #endregion

        #region Null handling

        [TestMethod]
        public void TestNullHandling()
        {
            // developer-bug cases -> throw (a missing Quad is a programming error)
            Assert.Throws<ArgumentNullException>( () => QuadOp.ZoomLevel( null ) );
            Assert.Throws<ArgumentNullException>( () => QuadOp.QuadAtZoom( null, 2 ) );

            // runtime-tolerant cases -> 'None' sentinel values
            Assert.AreEqual( "", QuadOp.HigherLevel( null ) );

            Assert.IsFalse( QuadOp.Includes( null, "12" ) );
            Assert.IsFalse( QuadOp.Includes( "12", null ) );
            Assert.IsFalse( QuadOp.Includes( null, null ) );
            Assert.IsFalse( QuadOp.IsPartOf( null, "12" ) );
            Assert.IsFalse( QuadOp.IsPartOf( "12", null ) );
            Assert.IsFalse( QuadOp.IsPartOf( null, null ) );

            // Around49EX inherits null-safety from HigherLevel - no throw
            string[] ret = QuadOp.Around49EX( null );
            Assert.AreEqual( 16, ret.Length );
            Assert.AreEqual( "", ret[0] );  // self
            Assert.AreEqual( "", ret[8] );  // ring entries are empty
            Assert.IsNull( ret[9] );        // extension slots stay null (LastDigit matches no branch)

            // paired assertions: normal behavior unchanged
            Assert.AreEqual( (ushort)3, QuadOp.ZoomLevel( "123" ) );
            Assert.AreEqual( "12", QuadOp.QuadAtZoom( "123", 2 ) );
            Assert.AreEqual( "12", QuadOp.HigherLevel( "123" ) );
            Assert.IsTrue( QuadOp.Includes( "12", "123" ) );
            Assert.IsTrue( QuadOp.IsPartOf( "123", "12" ) );
        }

        #endregion

        #region Empty quad

        [TestMethod]
        public void TestEmptyQuad()
        {
            // an empty Quad is a legit runtime value (constructors sanitize to "") -> 'None' sentinels
            var emptyTile = QuadOp.QuadKeyToTileXY( Quad.Empty );
            Assert.AreEqual( -1, emptyTile.X );
            Assert.AreEqual( -1, emptyTile.Y );

            Assert.IsTrue( QuadOp.Center( Quad.Empty ).IsEmpty );

            // paired assertions: valid quads unchanged
            var tile = QuadOp.QuadKeyToTileXY( new Quad( "12" ) );
            Assert.AreEqual( 2, tile.X );
            Assert.AreEqual( 1, tile.Y );
            Assert.IsFalse( QuadOp.Center( new Quad( "12" ) ).IsEmpty );
        }

        #endregion

        #region TileXYToQuad bounds

        [TestMethod]
        public void TestTileXYToQuadBounds()
        {
            // zoom 2 -> valid tile coords are 0..3 (2^2 - 1)
            // in-range edge tiles produce correct quads
            Assert.AreEqual( "00", QuadOp.TileXYToQuad( new Point( 0, 0 ), 2 ) );
            Assert.AreEqual( "33", QuadOp.TileXYToQuad( new Point( 3, 3 ), 2 ) );
            // paired round-trip with QuadKeyToTileXY (see TestEmptyQuad)
            Assert.AreEqual( "12", QuadOp.TileXYToQuad( new Point( 2, 1 ), 2 ) );

            // out-of-range (previously silently truncated) -> "" sentinel
            Assert.AreEqual( "", QuadOp.TileXYToQuad( new Point( 4, 0 ), 2 ) );
            Assert.AreEqual( "", QuadOp.TileXYToQuad( new Point( 0, 4 ), 2 ) );
            Assert.AreEqual( "", QuadOp.TileXYToQuad( new Point( 5, 5 ), 2 ) );

            // negative still ""
            Assert.AreEqual( "", QuadOp.TileXYToQuad( new Point( -1, 0 ), 2 ) );

            // Quad ctor with out-of-range coords -> empty Quad
            Assert.IsTrue( new Quad( new Point( 4, 0 ), 2 ).IsEmpty );
            // MaxZoom boundary: the max tile at zoom 22 is in range (and 1<<22 does not overflow)
            Assert.AreEqual( new string( '3', 22 ), QuadOp.TileXYToQuad( new Point( (1 << 22) - 1, (1 << 22) - 1 ), 22 ) );
        }

        #endregion
        #region Sphere helpers (B7)

        [TestMethod]
        public void TestIsNorthernmost()
        {
            // zoom 1: '0'/'1' are the northern row, '2'/'3' the southern row
            Assert.IsTrue( QuadOp.IsNorthernmost( "0" ) );
            Assert.IsTrue( QuadOp.IsNorthernmost( "1" ) );
            Assert.IsFalse( QuadOp.IsNorthernmost( "2" ) );
            Assert.IsFalse( QuadOp.IsNorthernmost( "3" ) );

            // zoom 2: all digits must be '0'/'1'
            Assert.IsTrue( QuadOp.IsNorthernmost( "00" ) );
            Assert.IsTrue( QuadOp.IsNorthernmost( "11" ) );
            Assert.IsTrue( QuadOp.IsNorthernmost( "10" ) );
            Assert.IsFalse( QuadOp.IsNorthernmost( "02" ) ); // straddles the equator
            Assert.IsFalse( QuadOp.IsNorthernmost( "21" ) );
            Assert.IsFalse( QuadOp.IsNorthernmost( "33" ) );

            // null/empty/whitespace/invalid -> false
            Assert.IsFalse( QuadOp.IsNorthernmost( null ) );
            Assert.IsFalse( QuadOp.IsNorthernmost( "" ) );
            Assert.IsFalse( QuadOp.IsNorthernmost( "  " ) );
            Assert.IsFalse( QuadOp.IsNorthernmost( "x" ) );
            Assert.IsFalse( QuadOp.IsNorthernmost( "0x" ) );
        }

        [TestMethod]
        public void TestIsSouthernmost()
        {
            // zoom 1
            Assert.IsTrue( QuadOp.IsSouthernmost( "2" ) );
            Assert.IsTrue( QuadOp.IsSouthernmost( "3" ) );
            Assert.IsFalse( QuadOp.IsSouthernmost( "0" ) );
            Assert.IsFalse( QuadOp.IsSouthernmost( "1" ) );

            // zoom 2: all digits must be '2'/'3'
            Assert.IsTrue( QuadOp.IsSouthernmost( "22" ) );
            Assert.IsTrue( QuadOp.IsSouthernmost( "33" ) );
            Assert.IsTrue( QuadOp.IsSouthernmost( "23" ) );
            Assert.IsFalse( QuadOp.IsSouthernmost( "12" ) );
            Assert.IsFalse( QuadOp.IsSouthernmost( "00" ) );

            // null/empty/whitespace/invalid -> false
            Assert.IsFalse( QuadOp.IsSouthernmost( null ) );
            Assert.IsFalse( QuadOp.IsSouthernmost( "" ) );
            Assert.IsFalse( QuadOp.IsSouthernmost( "  " ) );
            Assert.IsFalse( QuadOp.IsSouthernmost( "x" ) );
            Assert.IsFalse( QuadOp.IsSouthernmost( "2x" ) );
        }

        [TestMethod]
        public void TestAboveQOnSphere()
        {
            // zoom 1: northernmost row flips the X bit of the first digit and stays north
            Assert.AreEqual( "1", QuadOp.AboveQOnSphere( "0" ) );
            Assert.AreEqual( "0", QuadOp.AboveQOnSphere( "1" ) );
            // southern rows delegate to AboveQ (cylinder behavior, locked in TestAboveQ)
            Assert.AreEqual( "0", QuadOp.AboveQOnSphere( "2" ) );
            Assert.AreEqual( "1", QuadOp.AboveQOnSphere( "3" ) );

            // zoom 2: northernmost quads flip the first digit only
            Assert.AreEqual( "10", QuadOp.AboveQOnSphere( "00" ) );
            Assert.AreEqual( "01", QuadOp.AboveQOnSphere( "11" ) );
            Assert.AreEqual( "00", QuadOp.AboveQOnSphere( "10" ) );
            Assert.AreEqual( "11", QuadOp.AboveQOnSphere( "01" ) );

            // non-northernmost quads delegate to AboveQ (values locked in TestAboveQ)
            Assert.AreEqual( "02", QuadOp.AboveQOnSphere( "20" ) );
            Assert.AreEqual( "31", QuadOp.AboveQOnSphere( "33" ) );
            Assert.AreEqual( "10", QuadOp.AboveQOnSphere( "12" ) );

            // null/empty/invalid fall through to AboveQ semantics
            Assert.AreEqual( "", QuadOp.AboveQOnSphere( "" ) );
            Assert.AreEqual( "", QuadOp.AboveQOnSphere( null ) );
            Assert.AreEqual( "", QuadOp.AboveQOnSphere( "x" ) );
            Assert.AreEqual( "", QuadOp.AboveQOnSphere( "0x" ) );
        }

        [TestMethod]
        public void TestBelowQOnSphere()
        {
            // zoom 1: southernmost row flips the X bit of the first digit and stays south
            Assert.AreEqual( "3", QuadOp.BelowQOnSphere( "2" ) );
            Assert.AreEqual( "2", QuadOp.BelowQOnSphere( "3" ) );
            // northern rows delegate to BelowQ (cylinder behavior, locked in TestBelowQ)
            Assert.AreEqual( "2", QuadOp.BelowQOnSphere( "0" ) );
            Assert.AreEqual( "3", QuadOp.BelowQOnSphere( "1" ) );

            // zoom 2: southernmost quads flip the first digit only
            Assert.AreEqual( "32", QuadOp.BelowQOnSphere( "22" ) );
            Assert.AreEqual( "23", QuadOp.BelowQOnSphere( "33" ) );
            Assert.AreEqual( "33", QuadOp.BelowQOnSphere( "23" ) );
            Assert.AreEqual( "22", QuadOp.BelowQOnSphere( "32" ) );

            // non-southernmost quads delegate to BelowQ (values locked in TestBelowQ)
            Assert.AreEqual( "20", QuadOp.BelowQOnSphere( "02" ) );
            Assert.AreEqual( "33", QuadOp.BelowQOnSphere( "31" ) );
            Assert.AreEqual( "12", QuadOp.BelowQOnSphere( "10" ) );

            // null/empty/invalid fall through to BelowQ semantics
            Assert.AreEqual( "", QuadOp.BelowQOnSphere( "" ) );
            Assert.AreEqual( "", QuadOp.BelowQOnSphere( null ) );
            Assert.AreEqual( "", QuadOp.BelowQOnSphere( "x" ) );
            Assert.AreEqual( "", QuadOp.BelowQOnSphere( "2x" ) );
        }

        #endregion

        #region Quad public API wrappers (B7)

        [TestMethod]
        public void TestQuadSphereWrappers()
        {
            // predicates delegate to QuadOp
            Assert.IsTrue( new Quad( "0" ).IsNorthernmost );
            Assert.IsTrue( new Quad( "11" ).IsNorthernmost );
            Assert.IsFalse( new Quad( "12" ).IsNorthernmost );
            Assert.IsTrue( new Quad( "3" ).IsSouthernmost );
            Assert.IsTrue( new Quad( "22" ).IsSouthernmost );
            Assert.IsFalse( new Quad( "02" ).IsSouthernmost );
            // empty Quad: no row membership
            Assert.IsFalse( Quad.Empty.IsNorthernmost );
            Assert.IsFalse( Quad.Empty.IsSouthernmost );

            // steppers: border flips stay in the same hemisphere
            Assert.AreEqual( "1", new Quad( "0" ).AboveQOnSphere( ).ToString( ) );
            Assert.AreEqual( "0", new Quad( "1" ).AboveQOnSphere( ).ToString( ) );
            Assert.AreEqual( "3", new Quad( "2" ).BelowQOnSphere( ).ToString( ) );
            Assert.AreEqual( "2", new Quad( "3" ).BelowQOnSphere( ).ToString( ) );

            // non-border quads delegate to the cylinder ops
            Assert.AreEqual( new Quad( "20" ).AboveQ( ), new Quad( "20" ).AboveQOnSphere( ) );
            Assert.AreEqual( new Quad( "10" ).BelowQ( ), new Quad( "10" ).BelowQOnSphere( ) );

            // empty Quad delegates to the cylinder ops -> stays empty
            Assert.IsTrue( Quad.Empty.AboveQOnSphere( ).IsEmpty );
            Assert.IsTrue( Quad.Empty.BelowQOnSphere( ).IsEmpty );
        }

        #endregion
    }
}