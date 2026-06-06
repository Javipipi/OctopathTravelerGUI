using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using OctopathTravelerGUI.Models.Enums;
using OctopathTravelerGUI.Models.Interfaces;

namespace OctopathTravelerGUI.Converters;

public class GetWinnerImage : IMultiValueConverter
{
    public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values == null || values.Count < 2) return null;

        string name = values[0] as string ?? string.Empty;
        
        if (string.IsNullOrWhiteSpace(name) || !(values[1] is WinnerOption winnerOption)) 
            return null;

        string cleanName = name.Replace("?", "").Replace(" ", "");
        cleanName = RemoveDiacritics(cleanName);

        string folder = winnerOption switch
        {
            WinnerOption.RunAway => "Sprites/RunAway",
            WinnerOption.Travelers => "Sprites/Travelers",
            WinnerOption.Beasts => "FullBody",
            _ => "FullBody"
        };

        try
        {
            var uri = new Uri($"avares://OctopathTravelerGUI/Assets/{folder}/{cleanName}.png");
            return new Bitmap(AssetLoader.Open(uri));
        }
        catch
        {
            return null;
        }
    }

    private string RemoveDiacritics(string text)
    {
        var normalizedString = text.Normalize(NormalizationForm.FormD);
        var stringBuilder = new StringBuilder(capacity: normalizedString.Length);

        foreach (char c in normalizedString)
        {
            var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
            if (unicodeCategory != UnicodeCategory.NonSpacingMark)
            {
                stringBuilder.Append(c);
            }
        }

        return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
    }
}