using System;
using System.Globalization;
using System.Linq;
using Avalonia.Data.Converters;
using OctopathTravelerGUI.Models.Enums;
using OctopathTravelerGUI.Models.Interfaces;

namespace OctopathTravelerGUI.Converters;

public class GetStateInfo : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is IState state)
        {
            string currentCharacter = state.CurrentRoundTurns?.FirstOrDefault() ?? "Desconocido";

            return state.Option switch
            {
                Option.Action => $"Turno de {currentCharacter}",
                Option.Weapon => $"Seleccione un arma",
                Option.Skill => $"Selecciona una habilidad",
                Option.BoostPoints => "Selecciona cuántos Boost Points utilizar",
                Option.Target => $"Selecciona un objetivo para {currentCharacter}",
                _ => "Acciones"
            };
        }
        
        return "Acciones";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}