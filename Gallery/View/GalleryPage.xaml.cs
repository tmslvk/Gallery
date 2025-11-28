using Gallery.Models;
using Gallery.Services;
using System.Diagnostics;
using System.Windows.Input;

namespace Gallery.View;

public partial class GalleryPage : ContentPage
{
    private readonly GalleryViewModel _viewModel;

    public GalleryPage(FavoritesService favoritesService, UnsplashService unsplashService)
    {
        InitializeComponent();

        _viewModel = new GalleryViewModel(unsplashService, favoritesService);
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            if (!_viewModel.IsLoading)
            {
                await _viewModel.InitializeAsync();
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"OnAppearing error: {ex.Message}");
            await DisplayAlert("Ошибка", "Не удалось загрузить фотографии: " + ex.Message, "OK");
        }
    }

 
    public ICommand OnPhotoTappedCommand => new Command<UnsplashPhoto>(async (photo) =>
    {
        if (photo != null)
        {
            await Shell.Current.GoToAsync(nameof(PhotoDetailPage), true, new Dictionary<string, object>
            {
                { "Photo", photo }
            });
        }
    });

    private void OnLoadMoreButtonClicked(object sender, EventArgs e)
    {
        if (_viewModel.LoadMorePhotosCommand.CanExecute(null))
        {
            _viewModel.LoadMorePhotosCommand.Execute(null);
        }
    }
}
