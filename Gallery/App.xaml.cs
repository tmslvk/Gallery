using Gallery.Services;
using Gallery;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;

namespace Gallery;

public partial class App : Application
{
    public static IServiceProvider _services { get; private set; }

    public App(IServiceProvider services)
    {
        InitializeComponent();

        _services = services;

        _ = InitializeAsync();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }

    private async Task InitializeAsync()
    {
        try
        {
            var unsplashService = _services.GetRequiredService<UnsplashService>();
            var galleryVM = _services.GetRequiredService<GalleryViewModel>();

            await unsplashService.InitializeAsync();
            Debug.WriteLine("App started");
            await galleryVM.InitializeAsync();
            Debug.WriteLine("App finished");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка инициализации: {ex}");
        }
    }
}
