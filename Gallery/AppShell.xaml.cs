using Gallery.View;

namespace Gallery
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(PhotoDetailPage), typeof(PhotoDetailPage));
        }
    }
}
