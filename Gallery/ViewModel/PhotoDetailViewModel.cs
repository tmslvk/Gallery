using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Gallery.Models;
using Gallery.Services;

public class PhotoDetailViewModel : INotifyPropertyChanged
{
    private readonly FavoritesService _favoritesService;
    private readonly GalleryViewModel _galleryVm;

    private UnsplashPhoto _photo;
    public UnsplashPhoto Photo
    {
        get => _photo;
        set { _photo = value; Notify(); }
    }

    private bool _isFavorite;
    public bool IsFavorite
    {
        get => _isFavorite;
        set { _isFavorite = value; Notify(); }
    }

    public ICommand ToggleFavoriteCommand { get; }

    public PhotoDetailViewModel(UnsplashPhoto photo, GalleryViewModel galleryVm)
    {
        Photo = photo;
        _galleryVm = galleryVm;
        _favoritesService = new FavoritesService();

        IsFavorite = _galleryVm.Favorites.Contains(photo.Id);

        ToggleFavoriteCommand = new Command(ToggleFavorite);
    }

    private void ToggleFavorite()
    {
        if (IsFavorite)
        {
            _galleryVm.Favorites.Remove(Photo.Id);
            IsFavorite = false;
        }
        else
        {
            _galleryVm.Favorites.Add(Photo.Id);
            IsFavorite = true;
        }

        _favoritesService.SaveFavorites(_galleryVm.Favorites.ToList());

        _galleryVm.RefreshFavorites();
    }

    public event PropertyChangedEventHandler PropertyChanged;
    private void Notify([CallerMemberName] string name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
