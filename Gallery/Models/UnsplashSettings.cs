using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gallery.Models
{
    public class UnsplashSettings
    {
        public string AccessKey { get; set; }
        public string SecretKey { get; set; }
    }

    public class AppSettings
    {
        public UnsplashSettings Unsplash { get; set; }
    }
}
