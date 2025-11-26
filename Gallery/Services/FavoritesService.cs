using Gallery.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Gallery.Services
{
    public class FavoritesService
    {
        private const string key = "photos";
        public List<FavoritePhoto> LoadFavorites()
        {
            var json = Preferences.Get(key, string.Empty);
            return string.IsNullOrEmpty(json)
                ? new List<FavoritePhoto>()
                : JsonSerializer.Deserialize<List<FavoritePhoto>>(json);
        }

        public void SaveFavorites(List<FavoritePhoto> list)
        {
            var json = JsonSerializer.Serialize(list);
            Preferences.Set(key, json);
        }
    }
}
