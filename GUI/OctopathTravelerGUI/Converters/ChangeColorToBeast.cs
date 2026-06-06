using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace OctopathTravelerGUI.Converters;

public class ChangeColorToBeast : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int hp)
        {
            if (hp <= 0) return "#333333"; 
            
            return "#dcbfbe"; 
        }
        
        return "#dcbfbe";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}