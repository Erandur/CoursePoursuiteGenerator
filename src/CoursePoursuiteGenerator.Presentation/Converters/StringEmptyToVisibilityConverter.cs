using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace CoursePoursuiteGenerator.Presentation.Converters;

/// <summary>Masque l'élément quand la chaîne liée est vide.</summary>
public class StringEmptyToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        string.IsNullOrEmpty(value as string) ? Visibility.Collapsed : Visibility.Visible;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
