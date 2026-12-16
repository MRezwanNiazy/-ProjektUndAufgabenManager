using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using ProjektUndAufgabenManager.Models;

namespace ProjektUndAufgabenManager.Converters;

public class OverdueToBrushConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        // Erwartet: values[0] = DueDate (DateTime?), values[1] = Status (TaskStatus)
        if (values.Length >= 2 && values[0] is DateTime dueDate && values[1] is Models.TaskStatus status)
        {
            if (status != Models.TaskStatus.Done && dueDate.Date < DateTime.Today)
            {
                // Auffällig rot für überfällige Fristen
                return new SolidColorBrush(Color.FromRgb(220, 53, 69));
            }
        }

        // Standard Textfarbe dunkel (gut lesbar auf hellem und selektiertem Hintergrund)
        return new SolidColorBrush(Color.FromRgb(15, 23, 42));
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
