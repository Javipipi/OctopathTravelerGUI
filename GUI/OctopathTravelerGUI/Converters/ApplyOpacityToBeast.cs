using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace OctopathTravelerGUI.Converters;

public class ApplyOpacityToBeast : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int hp)
        {
            if (hp <= 0) return 0.5; 
            
            return 1.0; 
        }
        
        return 1.0;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}