using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;

namespace ContentPresenterLab;

public class Employee
{
    public string Name { get; set; }
    public int Age { get; set; }

    public override string ToString()
    {
        return $"Type:{this.GetType().Name},Name:{Name},Age:{Age}";
    }

    public class Converter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value.GetType().FullName;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            ContentPresenter p = new ContentPresenter();
            return p;
        }
    }
}