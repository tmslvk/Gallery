using System;
using Microsoft.Maui.Controls;
using System.Globalization;

namespace Gallery.Converter
{
    public class BoolToFavoriteTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isFavorite)
            {
                return isFavorite ? "❤️ Remove from Favorites" : "🤍 Add to Favorites";
            }
            return "❤️ Favorite"; 
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
