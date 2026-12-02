using Microsoft.UI.Xaml;
using Microsoft.Maui;

namespace PhysLab.App.WinUI;

public partial class App : MauiWinUIApplication
{
    protected override MauiApp CreateMauiApp() => PhysLab.App.MauiProgram.CreateMauiApp();
}
