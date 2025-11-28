using Gallery.Models;
using Microsoft.Maui.Storage;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace Gallery.Services
{
    public class FavoritesService
    {
        private const string Key = "photos";

        public List<string> LoadFavorites()
        {
            var json = Preferences.Get(Key, string.Empty);

            if (string.IsNullOrEmpty(json))
                return new List<string>();

            try
            {
                var list = JsonSerializer.Deserialize<List<FavoritePhoto>>(json);
                return list?.Select(f => f.Id).ToList() ?? new List<string>();
            }
            catch
            {
                return new List<string>();
            }
        }

        public void AddFavorite(UnsplashPhoto photo)
        {
            var favorites = LoadFavorites();
            if (!favorites.Contains(photo.Id))
            {
                favorites.Add(photo.Id);
                SaveFavorites(favorites);
            }
        }

        public void RemoveFavorite(UnsplashPhoto photo)
        {
            var favorites = LoadFavorites();
            if (favorites.Contains(photo.Id))
            {
                favorites.Remove(photo.Id);
                SaveFavorites(favorites);
            }
        }

        public void SaveFavorites(List<string> favorites)
        {
            var list = favorites.Select(id => new FavoritePhoto { Id = id }).ToList();
            var json = JsonSerializer.Serialize(list);
            Preferences.Set(Key, json);
        }
    }
}
