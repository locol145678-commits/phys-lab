using Microsoft.Extensions.Logging;

namespace PhysLab.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        builder.Logging.AddDebug();
        return builder.Build();
    }
}
