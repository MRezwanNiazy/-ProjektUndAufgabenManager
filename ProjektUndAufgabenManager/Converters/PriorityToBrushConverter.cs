using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using ProjektUndAufgabenManager.Models;

namespace ProjektUndAufgabenManager.Converters;

public class PriorityToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is TaskPriority priority)
        {
            return priority switch
            {
                TaskPriority.High => new SolidColorBrush(Color.FromRgb(220, 53, 69)),     // Rot
                TaskPriority.Medium => new SolidColorBrush(Color.FromRgb(255, 152, 0)),   // Orange
                TaskPriority.Low => new SolidColorBrush(Color.FromRgb(40, 167, 69)),      // Grün
                _ => new SolidColorBrush(Colors.Gray)
            };
        }

        return new SolidColorBrush(Colors.Gray);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
