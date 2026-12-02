namespace PhysLab.App;

public sealed class App : Application
{
    public App() => MainPage = new NavigationPage(new MainPage()) { BarBackgroundColor = Color.FromArgb("#08111F"), BarTextColor = Color.FromArgb("#F3F7FF") };
}
