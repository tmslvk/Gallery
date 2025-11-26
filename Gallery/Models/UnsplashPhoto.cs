using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gallery.Models
{
    public class UnsplashPhoto
    {
        public string Id { get;set; }
        public Urls Urls { get; set; }
        public string Description { get; set; }
        public string AltDescription { get; set; }
        public User User { get; set; }
    }

    public class Urls
    {
        public string Thumb {  get; set; }
        public string Regular { get; set; }
    }

    public class User
    {
        public string Username { get; set; }
    }
}
