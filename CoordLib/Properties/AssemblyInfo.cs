using System.Runtime.CompilerServices;

// Expose internals (e.g. QuadOp) to the unit test assembly only.
[assembly: InternalsVisibleTo( "CoordLib.Tests" )]