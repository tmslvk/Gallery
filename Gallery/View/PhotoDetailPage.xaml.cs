namespace Gallery.View
{
    public partial class PhotoDetailPage : ContentPage
    {
        public PhotoDetailPage(PhotoDetailViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}
