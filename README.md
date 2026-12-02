# PhysLab

PhysLab is an offline virtual physics laboratory for Android and Windows. It combines deterministic SI-unit physics engines with a focused experiment workspace: mechanics, oscillations, orbital dynamics, electrostatics, waves, thermodynamics, quantum wave packets, data analysis, formula solving, and learning tasks.

## Current release

Version **0.0.0** targets .NET 10, Android API 23+, and Windows 10.0.19041+. The Core library is platform independent and is covered by xUnit tests. The UI is a dark, keyboard-friendly MAUI shell with a live experiment canvas, controls, energy/diagnostic readouts, CSV export, and built-in presets.

## Build

```bash
dotnet workload install maui-android
 dotnet restore PhysLab.sln
 dotnet test tests/PhysLab.Tests/PhysLab.Tests.csproj
 dotnet build src/PhysLab.App/PhysLab.App.csproj -f net10.0-android -c Release
 dotnet build src/PhysLab.App/PhysLab.App.csproj -f net10.0-windows10.0.19041.0 -c Release -p:EnableWindowsTargeting=true
```

Android publishing uses the signed keystore supplied by the release workflow. Windows publishing is self-contained and zipped. All simulation code runs locally with no network, telemetry, ads, or cloud dependency.

## Physics implemented in Core

- SI quantities with dimensional exponents and safe conversion.
- Velocity-Verlet harmonic oscillator with energy diagnostics.
- 2D projectile motion with gravity and quadratic drag.
- Symplectic two-body orbital propagation and energy/angular-momentum drift.
- Coulomb field and potential for point charges.
- Finite-difference 1D wave equation.
- Ideal-gas Maxwell-Boltzmann speed sampling and thermodynamic observables.
- Split-step-style-free deterministic 1D quantum packet model with normalized state and observables.
- Linear least squares, polynomial fit, uncertainty estimates, CSV serialization, and parametric learning problems.

See `CHANGELOG.md` for the 0.0.0 scope.
