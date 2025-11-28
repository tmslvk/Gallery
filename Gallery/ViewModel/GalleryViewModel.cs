using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Gallery.Models;
using Gallery.Services;
using Gallery.View;

public class GalleryViewModel : INotifyPropertyChanged
{
    private readonly UnsplashService _unsplashService;
    private readonly FavoritesService _favoritesService;

    public ObservableCollection<UnsplashPhoto> Photos { get; } = new();
    public ObservableCollection<UnsplashPhoto> FavoritePhotos { get; } = new();
    public ObservableCollection<string> Favorites { get; } = new();

    private bool _isLoading;
    public bool IsLoading
    {
        get => _isLoading;
        set { _isLoading = value; Notify(); }
    }

    private bool _initialized;
    private int _page = 1;

    public ICommand LoadMorePhotosCommand { get; }
    public ICommand OpenPhotoCommand { get; }

    public GalleryViewModel(UnsplashService unsplashService, FavoritesService favoritesService)
    {
        _unsplashService = unsplashService;
        _favoritesService = favoritesService;

        LoadMorePhotosCommand = new Command(async () => await LoadPhotos());

        OpenPhotoCommand = new Command<UnsplashPhoto>(async (p) => await OpenPhoto(p));

        LoadFavorites();
    }

    public async Task InitializeAsync()
    {
        if (_initialized)
            return;

        await _unsplashService.InitializeAsync();

        Debug.WriteLine("UnsplashService initialized");

        await LoadPhotos();

        _initialized = true;
    }

    private async Task OpenPhoto(UnsplashPhoto photo)
    {
        if (photo == null) return;

        var vm = new PhotoDetailViewModel(photo, this);
        var page = new PhotoDetailPage(vm);

        await Shell.Current.Navigation.PushAsync(page);
    }

    public async Task LoadPhotos()
    {
        if (IsLoading) return;

        IsLoading = true;

        try
        {
            var data = await _unsplashService.Get(_page++, 30);

            foreach (var photo in data)
            {
                if (Favorites.Contains(photo.Id))
                    FavoritePhotos.Add(photo);
                else
                    Photos.Add(photo);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine("LoadPhotos error: " + ex.Message);
        }
        finally
        {
            IsLoading = false;
        }
    }

    public void RefreshFavorites()
    {
        FavoritePhotos.Clear();

        foreach (var p in Photos)
        {
            if (Favorites.Contains(p.Id))
                FavoritePhotos.Add(p);
        }
    }

    private void LoadFavorites()
    {
        var list = _favoritesService.LoadFavorites();

        Favorites.Clear();

        foreach (var id in list)
            Favorites.Add(id);
    }

    public event PropertyChangedEventHandler PropertyChanged;
    private void Notify([CallerMemberName] string name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
