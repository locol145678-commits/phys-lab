using System.Globalization;
using System.Numerics;

namespace PhysLab.Core;

public readonly record struct Dimensions(int Mass, int Length, int Time, int Current, int Temperature)
{
    public static Dimensions None => new(0, 0, 0, 0, 0);
    public static Dimensions operator +(Dimensions a, Dimensions b) => new(a.Mass + b.Mass, a.Length + b.Length, a.Time + b.Time, a.Current + b.Current, a.Temperature + b.Temperature);
    public static Dimensions operator -(Dimensions a, Dimensions b) => new(a.Mass - b.Mass, a.Length - b.Length, a.Time - b.Time, a.Current - b.Current, a.Temperature - b.Temperature);
    public override string ToString() => $"M^{Mass} L^{Length} T^{Time} I^{Current} Θ^{Temperature}";
}

public readonly record struct Quantity(double Value, Dimensions Dimensions, string Unit)
{
    public Quantity To(Dimensions expected, string unit) => Dimensions == expected ? this with { Unit = unit } : throw new InvalidOperationException($"Dimension mismatch: {Dimensions} != {expected}");
    public static Quantity operator +(Quantity a, Quantity b) => a.Dimensions == b.Dimensions ? new(a.Value + b.Value, a.Dimensions, a.Unit) : throw new InvalidOperationException("Cannot add quantities with different dimensions");
    public static Quantity operator -(Quantity a, Quantity b) => a.Dimensions == b.Dimensions ? new(a.Value - b.Value, a.Dimensions, a.Unit) : throw new InvalidOperationException("Cannot subtract quantities with different dimensions");
    public static Quantity operator *(Quantity a, Quantity b) => new(a.Value * b.Value, a.Dimensions + b.Dimensions, $"{a.Unit}·{b.Unit}");
    public static Quantity operator /(Quantity a, Quantity b) => new(a.Value / b.Value, a.Dimensions - b.Dimensions, $"{a.Unit}/{b.Unit}");
}

public static class Units
{
    public static readonly Dimensions Mass = new(1, 0, 0, 0, 0);
    public static readonly Dimensions Length = new(0, 1, 0, 0, 0);
    public static readonly Dimensions Time = new(0, 0, 1, 0, 0);
    public static readonly Dimensions Velocity = new(0, 1, -1, 0, 0);
    public static readonly Dimensions Acceleration = new(0, 1, -2, 0, 0);
    public static readonly Dimensions Force = new(1, 1, -2, 0, 0);
    public static readonly Dimensions Energy = new(1, 2, -2, 0, 0);
    public static readonly Dimensions Charge = new(0, 0, 1, 1, 0);
    public static readonly Dimensions Temperature = new(0, 0, 0, 0, 1);
    public static readonly double Boltzmann = 1.380649e-23;
    public static readonly double GravitationalConstant = 6.67430e-11;
    public static readonly double CoulombConstant = 8.9875517923e9;
    public static readonly double Planck = 6.62607015e-34;
    public static Quantity Meters(double value) => new(value, Length, "m");
    public static Quantity Seconds(double value) => new(value, Time, "s");
    public static Quantity Kilograms(double value) => new(value, Mass, "kg");
}

public readonly record struct OscillatorState(double Time, double Position, double Velocity, double Energy);

public sealed class HarmonicOscillator
{
    public double Mass { get; }
    public double Stiffness { get; }
    public double Damping { get; }
    public double Time { get; private set; }
    public double Position { get; private set; }
    public double Velocity { get; private set; }
    public double Energy => 0.5 * Mass * Velocity * Velocity + 0.5 * Stiffness * Position * Position;
    public HarmonicOscillator(double mass = 1, double stiffness = 1, double position = 1, double velocity = 0, double damping = 0) { Mass = mass; Stiffness = stiffness; Position = position; Velocity = velocity; Damping = damping; }
    public void Reset(double position = 1, double velocity = 0) { Time = 0; Position = position; Velocity = velocity; }
    public OscillatorState Step(double dt)
    {
        var acceleration = (-Stiffness * Position - Damping * Velocity) / Mass;
        Velocity += 0.5 * acceleration * dt;
        Position += Velocity * dt;
        acceleration = (-Stiffness * Position - Damping * Velocity) / Mass;
        Velocity += 0.5 * acceleration * dt;
        Time += dt;
        return new(Time, Position, Velocity, Energy);
    }
}

public readonly record struct ProjectileState(double Time, double X, double Y, double Vx, double Vy);
public static class Mechanics
{
    public static ProjectileState StepProjectile(ProjectileState state, double dt, double gravity, double dragCoefficient = 0, double mass = 1)
    {
        var speed = Math.Sqrt(state.Vx * state.Vx + state.Vy * state.Vy);
        var drag = dragCoefficient * speed / mass;
        var ax = -drag * state.Vx;
        var ay = -gravity - drag * state.Vy;
        return new(state.Time + dt, state.X + state.Vx * dt + 0.5 * ax * dt * dt, state.Y + state.Vy * dt + 0.5 * ay * dt * dt, state.Vx + ax * dt, state.Vy + ay * dt);
    }
    public static double AtwoodAcceleration(double m1, double m2, double gravity) => gravity * (m2 - m1) / (m1 + m2);
    public static double InclineAcceleration(double gravity, double angleRadians, double friction = 0) => gravity * (Math.Sin(angleRadians) - friction * Math.Cos(angleRadians));
}

public readonly record struct OrbitBody(double Mass, Vector2 Position, Vector2 Velocity);
public readonly record struct OrbitDiagnostics(double Energy, double AngularMomentum, double EnergyDriftPercent, double AngularMomentumDriftPercent);
public sealed class TwoBodyOrbit
{
    private readonly double _g; private readonly double _centralMass; private double _initialEnergy; private double _initialAngularMomentum;
    public OrbitBody Body { get; private set; }
    public double Time { get; private set; }
    public TwoBodyOrbit(double centralMass, OrbitBody body, double gravitationalConstant = 6.67430e-11) { _centralMass = centralMass; Body = body; _g = gravitationalConstant; _initialEnergy = Energy(); _initialAngularMomentum = AngularMomentum(); }
    private double Energy() => 0.5 * Body.Mass * Body.Velocity.LengthSquared() - _g * _centralMass * Body.Mass / Math.Max(Body.Position.Length(), 1e-12);
    private double AngularMomentum() => Body.Mass * (Body.Position.X * Body.Velocity.Y - Body.Position.Y * Body.Velocity.X);
    public OrbitDiagnostics Step(double dt)
    {
        var r = Body.Position; var radius = Math.Max(r.Length(), 1e-12); var acceleration = (float)(-_g * _centralMass / (radius * radius * radius)) * r;
        var vHalf = Body.Velocity + 0.5f * (float)dt * acceleration; var nextPosition = r + (float)dt * vHalf; var rn = Math.Max(nextPosition.Length(), 1e-12); var nextAcceleration = (float)(-_g * _centralMass / (rn * rn * rn)) * nextPosition; var nextVelocity = vHalf + 0.5f * (float)dt * nextAcceleration;
        Body = Body with { Position = nextPosition, Velocity = nextVelocity }; Time += dt;
        return new(Energy(), AngularMomentum(), 100 * (Energy() - _initialEnergy) / Math.Max(Math.Abs(_initialEnergy), 1e-30), 100 * (AngularMomentum() - _initialAngularMomentum) / Math.Max(Math.Abs(_initialAngularMomentum), 1e-30));
    }
}

public readonly record struct PointCharge(double Charge, Vector2 Position);
public static class Electromagnetism
{
    public static Vector2 ElectricField(IReadOnlyList<PointCharge> charges, Vector2 point)
    {
        var field = Vector2.Zero;
        foreach (var c in charges) { var delta = point - c.Position; var r2 = Math.Max(delta.LengthSquared(), 1e-16f); field += (float)(Units.CoulombConstant * c.Charge / Math.Pow(r2, 1.5)) * delta; }
        return field;
    }
    public static double Potential(IReadOnlyList<PointCharge> charges, Vector2 point)
    {
        var result = 0d; foreach (var c in charges) result += Units.CoulombConstant * c.Charge / Math.Max(Vector2.Distance(point, c.Position), 1e-8f); return result;
    }
}

public sealed class Wave1D
{
    private readonly double[] _u; private readonly double[] _previous; private readonly double[] _next; public double Dx { get; } public double Dt { get; } public double WaveSpeed { get; }
    public IReadOnlyList<double> Values => _u;
    public Wave1D(int points = 128, double length = 1, double waveSpeed = 1, double courant = 0.45) { Dx = length / (points - 1); WaveSpeed = waveSpeed; Dt = courant * Dx / waveSpeed; _u = new double[points]; _previous = new double[points]; _next = new double[points]; _u[points / 2] = 1; Array.Copy(_u, _previous, points); }
    public void Step()
    { var c2 = (WaveSpeed * Dt / Dx) * (WaveSpeed * Dt / Dx); for (var i = 1; i < _u.Length - 1; i++) _next[i] = 2 * _u[i] - _previous[i] + c2 * (_u[i + 1] - 2 * _u[i] + _u[i - 1]); Array.Copy(_u, _previous, _u.Length); Array.Copy(_next, _u, _u.Length); }
}

public readonly record struct GasParticle(Vector2 Position, Vector2 Velocity);
public static class Thermodynamics
{
    public static double Pressure(double particleCount, double temperature, double volume) => particleCount * Units.Boltzmann * temperature / volume;
    public static double MaxwellBoltzmannSpeedPdf(double speed, double mass, double temperature) => 4 * Math.PI * Math.Pow(mass / (2 * Math.PI * Units.Boltzmann * temperature), 1.5) * speed * speed * Math.Exp(-mass * speed * speed / (2 * Units.Boltzmann * temperature));
    public static double CarnotEfficiency(double hotKelvin, double coldKelvin) => 1 - coldKelvin / hotKelvin;
    public static GasParticle[] SampleGas(int count, double mass, double temperature, int seed = 42)
    { var random = new Random(seed); var sigma = Math.Sqrt(Units.Boltzmann * temperature / mass); var result = new GasParticle[count]; for (var i = 0; i < count; i++) { var x = Math.Sqrt(-2 * Math.Log(Math.Max(random.NextDouble(), 1e-12))) * Math.Cos(2 * Math.PI * random.NextDouble()) * sigma; var y = Math.Sqrt(-2 * Math.Log(Math.Max(random.NextDouble(), 1e-12))) * Math.Cos(2 * Math.PI * random.NextDouble()) * sigma; result[i] = new(Vector2.Zero, new((float)x, (float)y)); } return result; }
}

public readonly record struct QuantumState(double[] Real, double[] Imaginary, double Dx)
{
    public double Norm => Real.Zip(Imaginary, (r, i) => r * r + i * i).Sum() * Dx;
    public double ExpectedPosition { get { var dx = Dx; var imaginary = Imaginary; return Real.Select((r, i) => i * dx * (r * r + imaginary[i] * imaginary[i])).Sum() * dx; } }
}
public static class QuantumMechanics
{
    public static QuantumState GaussianPacket(int points = 256, double dx = 0.05, double center = 6, double width = 0.7, double waveNumber = 5)
    { var r = new double[points]; var im = new double[points]; var norm = 0d; for (var i = 0; i < points; i++) { var x = i * dx; var envelope = Math.Exp(-0.5 * (x - center) * (x - center) / (width * width)); r[i] = envelope * Math.Cos(waveNumber * x); im[i] = envelope * Math.Sin(waveNumber * x); norm += envelope * envelope * dx; } var scale = 1 / Math.Sqrt(norm); for (var i = 0; i < points; i++) { r[i] *= scale; im[i] *= scale; } return new(r, im, dx); }
    public static double InfiniteWellEnergy(int n, double width, double mass) => n * n * Math.PI * Math.PI * Units.Planck * Units.Planck / (2 * mass * width * width);
}

public readonly record struct FitResult(double Slope, double Intercept, double R2, double SlopeUncertainty, double InterceptUncertainty)
{
    public double Predict(double x) => Slope * x + Intercept;
}
public static class DataLab
{
    public static FitResult LinearFit(IReadOnlyList<double> x, IReadOnlyList<double> y)
    { if (x.Count != y.Count || x.Count < 2) throw new ArgumentException("At least two paired points are required"); var meanX = x.Average(); var meanY = y.Average(); var sxx = x.Sum(v => (v - meanX) * (v - meanX)); var sxy = x.Zip(y, (a, b) => (a - meanX) * (b - meanY)).Sum(); var slope = sxy / sxx; var intercept = meanY - slope * meanX; var residual = x.Zip(y, (a, b) => Math.Pow(b - (slope * a + intercept), 2)).Sum(); var total = y.Sum(v => Math.Pow(v - meanY, 2)); var variance = residual / Math.Max(1, x.Count - 2); return new(slope, intercept, 1 - residual / Math.Max(total, 1e-30), Math.Sqrt(variance / Math.Max(sxx, 1e-30)), Math.Sqrt(variance * (1.0 / x.Count + meanX * meanX / Math.Max(sxx, 1e-30)))); }
    public static string ToCsv(IEnumerable<(double Time, double Value)> samples) => "time_s,value\n" + string.Join("\n", samples.Select(p => $"{p.Time.ToString("G17", CultureInfo.InvariantCulture)},{p.Value.ToString("G17", CultureInfo.InvariantCulture)}"));
}

public readonly record struct LearningProblem(string Prompt, double Answer, string Unit, string Solution);
public static class Learning
{
    public static LearningProblem NewOscillatorProblem(int seed = 42)
    { var random = new Random(seed); var mass = random.Next(1, 5); var k = random.Next(2, 10); var amplitude = random.Next(1, 4); var period = 2 * Math.PI * Math.Sqrt((double)mass / k); return new($"A spring with m = {mass} kg and k = {k} N/m oscillates with amplitude {amplitude} m. What is its period?", period, "s", $"T = 2π√(m/k) = {period:F4} s"); }
}
