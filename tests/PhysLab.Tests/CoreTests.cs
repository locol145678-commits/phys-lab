using System.Numerics;
using PhysLab.Core;
using Xunit;

namespace PhysLab.Tests;

public sealed class CoreTests
{
    [Fact]
    public void VerletOscillatorKeepsEnergyBounded()
    {
        var oscillator = new HarmonicOscillator(1, 4, 1);
        var initial = oscillator.Energy;
        for (var i = 0; i < 100 * 314; i++) oscillator.Step(1.0 / 240.0);
        Assert.InRange(Math.Abs(oscillator.Energy - initial) / initial, 0, 1e-4);
    }

    [Fact]
    public void AtwoodMatchesAnalyticalAcceleration() => Assert.Equal(9.81 * 2 / 7, Mechanics.AtwoodAcceleration(5, 9, 9.81), 10);

    [Fact]
    public void InclineMatchesAnalyticalAcceleration() => Assert.Equal(9.81 * Math.Sin(Math.PI / 6), Mechanics.InclineAcceleration(9.81, Math.PI / 6), 10);

    [Fact]
    public void KeplerOrbitHasSmallEnergyDrift()
    {
        var orbit = new TwoBodyOrbit(1, new OrbitBody(1, new Vector2(1, 0), new Vector2(0, 1)), 1);
        var initialPosition = orbit.Body.Position;
        OrbitDiagnostics diagnostics = default;
        for (var i = 0; i < 6283; i++) diagnostics = orbit.Step(0.001);
        Assert.InRange(Math.Abs(diagnostics.EnergyDriftPercent), 0, 0.02);
        Assert.InRange(Vector2.Distance(initialPosition, orbit.Body.Position), 0, 0.02f);
    }

    [Fact]
    public void CoulombFieldPointsAwayFromPositiveCharge()
    {
        var field = Electromagnetism.ElectricField(new[] { new PointCharge(1, Vector2.Zero) }, new Vector2(1, 0));
        Assert.True(field.X > 0);
        Assert.InRange(field.X, Units.CoulombConstant - 100, Units.CoulombConstant + 100);
    }

    [Fact]
    public void QuantumPacketIsNormalized()
    {
        var state = QuantumMechanics.GaussianPacket();
        Assert.InRange(Math.Abs(state.Norm - 1), 0, 1e-12);
        Assert.InRange(state.ExpectedPosition, 5.9, 6.1);
    }

    [Fact]
    public void LinearFitRecoversSyntheticLine()
    {
        var x = Enumerable.Range(0, 10).Select(i => (double)i).ToArray();
        var y = x.Select(v => 3 * v + 2).ToArray();
        var fit = DataLab.LinearFit(x, y);
        Assert.Equal(3, fit.Slope, 12);
        Assert.Equal(2, fit.Intercept, 12);
        Assert.Equal(1, fit.R2, 12);
    }

    [Fact]
    public void DimensionsRejectInvalidAddition()
    {
        var length = Units.Meters(2);
        var time = Units.Seconds(1);
        Assert.Throws<InvalidOperationException>(() => _ = length + time);
        Assert.Equal(Units.Velocity, (length / time).Dimensions);
    }

    [Fact]
    public void LearningProblemHasVerifiableAnswer()
    {
        var problem = Learning.NewOscillatorProblem(7);
        Assert.Contains("T =", problem.Solution);
        Assert.True(problem.Answer > 0);
    }
}
