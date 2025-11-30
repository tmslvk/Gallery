using Gallery.Models;

namespace Gallery.View
{
    public partial class PhotoDetailPage : ContentPage, IQueryAttributable
    {
        public PhotoDetailViewModel ViewModel { get; private set; }

        public PhotoDetailPage()
        {
            InitializeComponent();
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            var photo = query["Photo"] as UnsplashPhoto;

            ViewModel = new PhotoDetailViewModel(photo, App._services.GetService<GalleryViewModel>());
            BindingContext = ViewModel;
        }
    }
}
