using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NTEST_CoordLib
{
  [TestClass]
  public class QuadLookupTests
  {
    [TestMethod]
    public void TestAddAndPartOf()
    {
      // tree from L3 to L4, branchLimit 4
      var lookup = new CoordLib.MercatorTiles.QuadLookup<string>( 3, 4, 4 );

      lookup.Add( new CoordLib.MercatorTiles.Quad( "0031" ), "A" );
      lookup.Add( new CoordLib.MercatorTiles.Quad( "0032" ), "B" );
      lookup.Add( new CoordLib.MercatorTiles.Quad( "1210" ), "C" );

      Assert.AreEqual( 3, lookup.Count );

      // query at L2 "00" contains both A and B
      var partOf = lookup.GetItemsWhichArePartOf( new CoordLib.MercatorTiles.Quad( "00" ) );
      Assert.AreEqual( 2, partOf.Count );
      CollectionAssert.Contains( (System.Collections.ICollection)partOf, "A" );
      CollectionAssert.Contains( (System.Collections.ICollection)partOf, "B" );

      // query at L3 "12" contains C only
      var partOf2 = lookup.GetItemsWhichArePartOf( new CoordLib.MercatorTiles.Quad( "12" ) );
      Assert.AreEqual( 1, partOf2.Count );
      CollectionAssert.Contains( (System.Collections.ICollection)partOf2, "C" );

      // query outside any stored region
      var none = lookup.GetItemsWhichArePartOf( new CoordLib.MercatorTiles.Quad( "33" ) );
      Assert.AreEqual( 0, none.Count );
    }

    [TestMethod]
    public void TestGetItemWhichIncludes()
    {
      var lookup = new CoordLib.MercatorTiles.QuadLookup<string>( 3, 4, 4 );
      lookup.Add( new CoordLib.MercatorTiles.Quad( "0031" ), "A" );

      // a more detailed quad inside "0031" resolves to A
      var found = lookup.GetItemWhichIncludes( new CoordLib.MercatorTiles.Quad( "00312" ) );
      Assert.AreEqual( "A", found );

      // a quad outside resolves to null
      var missing = lookup.GetItemWhichIncludes( new CoordLib.MercatorTiles.Quad( "12100" ) );
      Assert.IsNull( missing );

      // a quad at exactly maxZoom that matches resolves to A
      var exact = lookup.GetItemWhichIncludes( new CoordLib.MercatorTiles.Quad( "0031" ) );
      Assert.AreEqual( "A", exact );
    }

    [TestMethod]
    public void TestTryGetItemWhichIncludes()
    {
      // value type T: a stored 0 must be distinguishable from "not found"
      var lookup = new CoordLib.MercatorTiles.QuadLookup<int>( 3, 4, 4 );
      lookup.Add( new CoordLib.MercatorTiles.Quad( "0031" ), 0 );
      lookup.Add( new CoordLib.MercatorTiles.Quad( "1210" ), 42 );

      int item;

      // found with default value: TryGet returns true, GetItemWhichIncludes returns 0
      Assert.IsTrue( lookup.TryGetItemWhichIncludes( new CoordLib.MercatorTiles.Quad( "00312" ), out item ) );
      Assert.AreEqual( 0, item );
      Assert.AreEqual( 0, lookup.GetItemWhichIncludes( new CoordLib.MercatorTiles.Quad( "00312" ) ) );

      // found with non-default value
      Assert.IsTrue( lookup.TryGetItemWhichIncludes( new CoordLib.MercatorTiles.Quad( "12101" ), out item ) );
      Assert.AreEqual( 42, item );

      // not found: TryGet returns false, out is default
      Assert.IsFalse( lookup.TryGetItemWhichIncludes( new CoordLib.MercatorTiles.Quad( "33333" ), out item ) );
      Assert.AreEqual( 0, item );
    }

    [TestMethod]
    public void TestBranchExpansion()
    {
      // 5 items under the same L3 prefix exceed the branchLimit of 4
      // -> the root must expand into a branch level and queries must still resolve
      var lookup = new CoordLib.MercatorTiles.QuadLookup<string>( 3, 4, 4 );
      lookup.Add( new CoordLib.MercatorTiles.Quad( "0030" ), "A" );
      lookup.Add( new CoordLib.MercatorTiles.Quad( "0031" ), "B" );
      lookup.Add( new CoordLib.MercatorTiles.Quad( "0032" ), "C" );
      lookup.Add( new CoordLib.MercatorTiles.Quad( "0033" ), "D" );
      lookup.Add( new CoordLib.MercatorTiles.Quad( "0030" ), "E" ); // duplicate quad, forces expansion

      Assert.AreEqual( 5, lookup.Count );

      // PartOf query still finds all 5
      var partOf = lookup.GetItemsWhichArePartOf( new CoordLib.MercatorTiles.Quad( "003" ) );
      Assert.AreEqual( 5, partOf.Count );

      // Includes query resolves through the branch
      var found = lookup.GetItemWhichIncludes( new CoordLib.MercatorTiles.Quad( "00312" ) );
      Assert.AreEqual( "B", found );

      // a query outside the branch finds nothing
      var missing = lookup.GetItemWhichIncludes( new CoordLib.MercatorTiles.Quad( "12100" ) );
      Assert.IsNull( missing );
    }

    [TestMethod]
    public void TestAddTooShallowThrows()
    {
      var lookup = new CoordLib.MercatorTiles.QuadLookup<string>( 3, 4, 4 );
      bool threw = false;
      try {
        lookup.Add( new CoordLib.MercatorTiles.Quad( "003" ), "X" ); // zoom 3 < maxZoom 4
      }
      catch (ArgumentException) {
        threw = true;
      }
      Assert.IsTrue( threw, "Expected ArgumentException for a quad shallower than MaxZoom" );
    }
  }
}