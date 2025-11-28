using Gallery.Services;
using Microsoft.Extensions.Logging;

namespace Gallery;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddHttpClient();
        builder.Services.AddSingleton<UnsplashService>();

        builder.Services.AddSingleton<FavoritesService>();
        builder.Services.AddSingleton<GalleryViewModel>();
        builder.Services.AddTransient<PhotoDetailViewModel>();
        Preferences.Clear();
#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
