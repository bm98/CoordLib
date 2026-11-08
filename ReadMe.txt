CoordLib V 1.11 - Build 33
(c) M. Burri - Nov-2026

Contains files:

CoordLib.dll	            The Library


For Updates and information visit:
https://github.com/bm98/CoordLib


Scanned for viruses before packing... 
github@burri-web.org

Changelog:
V 1.11:
- Refacture LLShapes to handle meridian crossing 
- Add LLShapes.Charts PointC, SizeC, RectangleC (as upright double structs)
- Refacture parts of the WMM code
- Refacture parts of the JulianDate code

V 1.10:
- Add Extension: AsLL[A](this LatLon)
- Fix LLA method and also return Alt=0 when Alt is NaN

V 1.9:
- Add WMM calculations (WMM2025 coefficients)
- Update Ensure string formats (using and expecting decimal point) for DMS and LLA

V 1.4:
- Add WMM calculations (WMM2020 coefficients)

V 1.3:
- Update to use Visual Studio 2022 Community Edition

V 1.3:
-Add Altitude calculations for LatLons (where appropriate)
-Add Extensions (by: Using LatLon.Extensions;)

V 1.2:
-Add Mercator Tile Projection MapPixel, TileXY, and Quad

V 1.1:
-Update LatLon is now a struct rather than a class
-Add LatLon Primitives (Point, Size, Rectangle)

V 1.0 initial 
