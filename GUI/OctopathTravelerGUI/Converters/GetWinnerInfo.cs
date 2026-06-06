using System;
using System.Globalization;
using Avalonia.Data.Converters;
using OctopathTravelerGUI.Models.Enums;
using OctopathTravelerGUI.Models.Interfaces;

namespace OctopathTravelerGUI.Converters;

public class GetWinnerInfo : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is IWinner winner)
        {
            return winner.WinnerOption switch
            {
                WinnerOption.Travelers => "¡Gana equipo del jugador!",
                WinnerOption.Beasts => "¡Gana equipo del enemigo!",
                WinnerOption.RunAway => "¡El equipo de viajeros ha huido!",
                _ => "¡Gana equipo del jugador!"
            };
        }

        return "Acciones";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}