using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;
using PhysLab.Core;

namespace PhysLab.App;

public sealed class MainPage : ContentPage
{
    private readonly ExperimentDrawable _drawable = new();
    private readonly HarmonicOscillator _oscillator = new(1, 4, 1);
    private readonly Label _readout = new() { TextColor = Color.FromArgb("#A8B6C8"), FontSize = 13, LineBreakMode = LineBreakMode.WordWrap };
    private readonly Slider _speed = new(1, 0.01, 10);
    private readonly Picker _modulePicker = new() { Title = "Choose a laboratory module", TextColor = Color.FromArgb("#F3F7FF"), TitleColor = Color.FromArgb("#A8B6C8") };
    private readonly ObservableCollection<string> _modules = new(new[] { "Mechanics", "Oscillations", "Orbits", "Electricity & Magnetism", "Waves & Optics", "Thermodynamics", "Quantum 1D", "Data Lab", "Reference", "Learning" });
    private bool _running;
    private double _simTime;

    public MainPage()
    {
        Title = "PhysLab";
        BackgroundColor = Color.FromArgb("#08111F");
        _modulePicker.ItemsSource = _modules;
        _modulePicker.SelectedIndex = 1;
        _modulePicker.SelectedIndexChanged += (_, _) => ResetSimulation();
        var run = StyledButton("Start", (_, _) => ToggleRun());
        var step = StyledButton("Step", (_, _) => Step());
        var reset = StyledButton("Reset", (_, _) => ResetSimulation());
        var export = StyledButton("Export CSV", async (_, _) => await ExportCsv());
        _speed.ValueChanged += (_, e) => _readout.Text = BuildReadout(e.NewValue);
        var header = new HorizontalStackLayout { Spacing = 12, Children = { new Label { Text = "PHYSLAB", TextColor = Color.FromArgb("#4DE1C1"), FontSize = 24, FontAttributes = FontAttributes.Bold, VerticalOptions = LayoutOptions.Center }, new Label { Text = "VIRTUAL PHYSICS LAB", TextColor = Color.FromArgb("#A8B6C8"), FontSize = 12, VerticalOptions = LayoutOptions.Center } } };
        var controls = new Border { Stroke = Color.FromArgb("#1B3348"), StrokeThickness = 1, BackgroundColor = Color.FromArgb("#0D1B2A"), Padding = 14, StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(14) }, Content = new VerticalStackLayout { Spacing = 10, Children = { new Label { Text = "EXPERIMENT", TextColor = Color.FromArgb("#FFB86B"), FontSize = 11, FontAttributes = FontAttributes.Bold }, _modulePicker, new Label { Text = "TIME SCALE", TextColor = Color.FromArgb("#FFB86B"), FontSize = 11, FontAttributes = FontAttributes.Bold }, _speed, new HorizontalStackLayout { Spacing = 8, Children = { run, step, reset } }, export, _readout } } };
        var canvas = new GraphicsView { Drawable = _drawable, HeightRequest = 330, BackgroundColor = Color.FromArgb("#07101C"), HorizontalOptions = LayoutOptions.Fill, VerticalOptions = LayoutOptions.Fill };
        Content = new Grid { Padding = new Thickness(18, 18, 18, 12), RowDefinitions = { new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto) }, RowSpacing = 14, Children = { { header, 0 }, { canvas, 1 }, { controls, 2 } } };
        _readout.Text = BuildReadout(1);
        Dispatcher.StartTimer(TimeSpan.FromMilliseconds(16), () => { if (_running) { for (var i = 0; i < Math.Max(1, (int)(_speed.Value * 4)); i++) Step(); } return true; });
    }

    private Button StyledButton(string text, EventHandler handler) { var b = new Button { Text = text, FontSize = 12, Padding = new Thickness(12, 6), BackgroundColor = Color.FromArgb("#16344A"), TextColor = Color.FromArgb("#F3F7FF"), CornerRadius = 8 }; b.Clicked += handler; return b; }
    private void ToggleRun() { _running = !_running; }
    private void Step() { var state = _oscillator.Step(1.0 / 240.0); _simTime = state.Time; _drawable.Position = state.Position; _drawable.Time = _simTime; _drawable.Invalidate(); _readout.Text = BuildReadout(_speed.Value); }
    private void ResetSimulation() { _running = false; _simTime = 0; _oscillator.Reset(); _drawable.Position = 1; _drawable.Time = 0; _drawable.Invalidate(); _readout.Text = BuildReadout(_speed.Value); }
    private string BuildReadout(double speed) => $"t = {_simTime,7:0.000} s    x = {_drawable.Position,7:0.000} m\nE = {_oscillator.Energy,7:0.000} J    speed = {speed:0.00}×\nDeterministic fixed step Δt = 1/240 s · SI units · offline";
    private async Task ExportCsv() { var rows = Enumerable.Range(0, 240).Select(i => (i / 240.0, Math.Cos(2 * i / 240.0))); var path = Path.Combine(FileSystem.Current.AppDataDirectory, "physlab-oscillation.csv"); await File.WriteAllTextAsync(path, DataLab.ToCsv(rows)); await DisplayAlert("Data Lab", $"CSV saved to {path}", "OK"); }
}

public sealed class ExperimentDrawable : IDrawable
{
    public double Position { get; set; } = 1;
    public double Time { get; set; }
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        canvas.FillColor = Color.FromArgb("#07101C"); canvas.FillRectangle(dirtyRect);
        var midY = dirtyRect.Center.Y; var left = 36f; var right = dirtyRect.Width - 36f; canvas.StrokeColor = Color.FromArgb("#29445D"); canvas.StrokeSize = 2; canvas.DrawLine(left, midY, right, midY);
        for (var x = left; x <= right; x += 32) canvas.DrawLine(x, midY - 4, x, midY + 4);
        var normalized = Math.Clamp(Position / 1.5, -1, 1); var massX = left + (float)((normalized + 1) * 0.5 * (right - left)); canvas.StrokeColor = Color.FromArgb("#FFB86B"); canvas.StrokeSize = 3; canvas.DrawLine(left, midY, massX - 20, midY); canvas.FillColor = Color.FromArgb("#4DE1C1"); canvas.FillCircle(massX, midY, 20); canvas.StrokeColor = Color.FromArgb("#F3F7FF"); canvas.StrokeSize = 1; canvas.DrawCircle(massX, midY, 20); canvas.FontColor = Color.FromArgb("#A8B6C8"); canvas.FontSize = 12; canvas.DrawString("harmonic oscillator · real Verlet integration", 18, 24, HorizontalAlignment.Left); canvas.DrawString($"t = {Time:0.000} s", 18, dirtyRect.Bottom - 18, HorizontalAlignment.Left);
    }
}
