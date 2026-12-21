using static CoordLib.WMM.MagVarEx;
using CoordLib.Extensions;

namespace CoordLib.Tests
{
  /// <summary>
  /// Regression tests for the date-bucketed lookup cache in <see cref="MagVarEx"/>.
  ///
  /// Before the fix, MagVarEx used a single static QuadLookup keyed only by spatial
  /// quad (no date component). The first caller's date was baked into each cell and
  /// every later caller — regardless of the requested date — silently received the
  /// stale value. Under MSTest ClassLevel parallelization, BasicTests / Model2025Tests
  /// / BearingTests shared that cache with different dates (2025-01-01 vs _now), so
  /// the tight round-trip assertions (delta 0.000001) could fail intermittently.
  ///
  /// The fix keys the cache by a half-month bucket (Year*100 + Month*2 + (Day<=15?0:1))
  /// so each bucket is filled and returned independently, and forwards the caller's date
  /// to the intermediate point in the two-point overloads.
  /// </summary>
  [TestClass]
  public class MagVarExDateTests
  {
    // KSFO area — a mid-latitude point with meaningful, smoothly-varying declination.
    private static LatLon Ksfo =>
      new LatLon( Dms.ParseDMS( "N37° 37.13'" ), Dms.ParseDMS( "W122° 22.53'" ) );

    /// <summary>
    /// Two dates that fall in OPPOSITE half-month buckets AND years apart must not
    /// contaminate each other. The dates are chosen so the true declination differs by
    /// roughly half a degree (>> the assertion tolerance), which means a date-blind cache
    /// serving one bucket's value to the other would FAIL this test. Each bucket must
    /// return its own date's value within a tight tolerance.
    /// </summary>
    [TestMethod]
    public void BucketIsolation_DifferentHalfMonths_AreNotCrossContaminated( )
    {
      var pt = Ksfo;

      // Same half of month (first half, suffix 0) but years apart, vs a date in the
      // OPPOSITE half of a different year. The ~5 year span gives a secular-variation
      // difference of roughly 0.5 deg at KSFO — far above the 0.05 deg tolerance below,
      // so cross-contamination between buckets cannot slip through.
      var dateA = new DateTime( 2020, 6, 5 );   // 2020-06-05 -> first half of 2020
      var dateB = new DateTime( 2025, 6, 25 );  // 2025-06-25 -> second half of 2025 (opposite half, 5 yrs later)

      // Sanity: the two dates must actually differ measurably, otherwise the test is vacuous.
      var refA = MagVar_deg( pt, dateA, false );
      var refB = MagVar_deg( pt, dateB, false );
      Assert.IsTrue( System.Math.Abs( refA - refB ) > 0.05,
        $"Test precondition failed: declinations too close ({refA} vs {refB}); pick dates further apart." );

      // Force both buckets to be populated, in an order that would expose contamination
      // if the cache were still date-blind: fill B first, then A.
      var lookB1 = MagVar_deg( pt, dateB, true );
      var lookA1 = MagVar_deg( pt, dateA, true );

      // Each bucket must match its OWN date's reference. The tolerance (0.05 deg) covers
      // the lookup-vs-direct offset (the cache uses the quad center, the reference the exact
      // point; the existing WMMTest uses 0.1 deg for the same reason) while staying ~10x
      // below the ~0.5 deg inter-date difference, so a date-blind cache serving refB to A
      // (or refA to B) would still fail here.
      Assert.AreEqual( refA, lookA1, 0.05, "Bucket A (2020 first half) returned a value inconsistent with dateA." );
      Assert.AreEqual( refB, lookB1, 0.05, "Bucket B (2025 second half) returned a value inconsistent with dateB." );

      // Re-read after both buckets are warm: values must be stable and still date-correct.
      var lookA2 = MagVar_deg( pt, dateA, true );
      var lookB2 = MagVar_deg( pt, dateB, true );
      Assert.AreEqual( lookA1, lookA2, 1e-9, "Bucket A value changed between reads." );
      Assert.AreEqual( lookB1, lookB2, 1e-9, "Bucket B value changed between reads." );
    }

    /// <summary>
    /// Pins the date-forwarding behavior of the two-point overloads: the intermediate
    /// point MUST be evaluated at the caller's date, not at _now. We use two endpoints
    /// far apart (so the intermediate MagVar differs measurably between a historical date
    /// and _now) and assert the dated overload matches a reference built from the
    /// date-based intermediate point. If the intermediate point regressed to _now, the
    /// result would shift by the (large) difference between the two dates' declinations
    /// and fail this assertion.
    /// </summary>
    [TestMethod]
    public void TwoPointOverload_IntermediatePoint_UsesCallerDate_NotNow( )
    {
      // Two points far apart so the intermediate point's declination is sensitive to date.
      var p1 = new LatLon( Dms.ParseDMS( "N37° 37.13'" ), Dms.ParseDMS( "W122° 22.53'" ) ); // KSFO
      var p2 = new LatLon( Dms.ParseDMS( "N51° 28.65'" ), Dms.ParseDMS( "W000° 27.68'" ) ); // EGLL
      var mid = p1.IntermediatePointTo( p2, 0.5 );

      // A historical date far from _now (the class-load time). The intermediate declination
      // at this date differs from _now's by a measurable amount.
      var date = new DateTime( 2020, 6, 5 );
      const double trueBearing = 47.0;

      // Reference: compute the two-point correction explicitly using the DATE-based
      // intermediate point (this is what the fixed implementation does internally).
      double midVarDate = MagVar_deg( mid, date, false );
      double expected = Geo.Wrap360(
        trueBearing - ( midVarDate + MagVar_deg( p1, date, false ) + MagVar_deg( p2, date, false ) ) / 3.0 );

      // The dated overload (no lookup, so it computes directly) must match the reference.
      double actual = MagFromTrueBearing( trueBearing, p1, p2, date, false );
      Assert.AreEqual( expected, actual, 1e-9,
        "MagFromTrueBearing did not use the caller's date for the intermediate point." );

      // Guard against a vacuous test: the date-based intermediate must differ from _now's
      // by more than the tolerance, otherwise this test could not catch a _now regression.
      double midVarNow = MagVar_deg( mid, false );
      Assert.IsTrue( System.Math.Abs( midVarDate - midVarNow ) > 1e-6,
        "Test precondition failed: intermediate declination at date equals _now; pick a date further from now." );
    }

    /// <summary>
    /// Reproduces the original ClassLevel-parallel failure: many concurrent tasks hit the
    /// shared cache with DIFFERENT dates and assert the round-trip
    /// TrueFromMagBearing( MagFromTrueBearing( brg ) ) == brg within 0.000001.
    ///
    /// With a date-blind cache the intermediate point used _now while endpoints used the
    /// passed date, and cells filled by one date were served to another — breaking the
    /// round-trip. After the fix each date is isolated and the date is forwarded to the
    /// intermediate point, so the round-trip holds.
    /// </summary>
    [TestMethod]
    public void ParallelMultiDate_RoundTrip_HoldsWithinEpsilon( )
    {
      var pt = Ksfo;
      const double bearing = 47.0;

      // A spread of dates across different months/years -> different buckets.
      var dates = new[]
      {
        new DateTime( 2020, 1, 5 ),
        new DateTime( 2020, 1, 25 ),
        new DateTime( 2021, 6, 5 ),
        new DateTime( 2021, 6, 25 ),
        new DateTime( 2022, 11, 5 ),
        new DateTime( 2022, 11, 25 ),
        new DateTime( 2023, 3, 15 ),
        new DateTime( 2023, 3, 16 ),
      };

      var failures = new System.Collections.Concurrent.ConcurrentBag<string>( );

      System.Threading.Tasks.Parallel.ForEach( dates, date =>
      {
        for ( int i = 0; i < 200; i++ )
        {
          double mag = MagFromTrueBearing( bearing, pt, pt, date, true );
          double back = TrueFromMagBearing( mag, pt, pt, date, true );
          if ( System.Math.Abs( back - bearing ) > 1e-6 )
          {
            failures.Add( $"date={date:yyyy-MM-dd} iter={i} round-trip error={System.Math.Abs( back - bearing )}" );
          }
        }
      } );

      Assert.AreEqual( 0, failures.Count,
        "Round-trip failed for some date(s): " + string.Join( "; ", failures.Take( 5 ) ) );
    }
  }
}