using System;
using System.Globalization;
using System.Text;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using OctopathTravelerGUI.Models.Interfaces;

namespace OctopathTravelerGUI.Converters;

public class GetBoardImage : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is ITraveler traveler)
        {
            string cleanName = traveler.Name.Replace("?", "");
            cleanName = cleanName.Replace(" ", "");
            cleanName = RemoveDiacritics(cleanName);
            if (traveler.HP == 0)
            {
                try
                {
                    var uri = new Uri($"avares://OctopathTravelerGUI/Assets/Sprites/Dead/{cleanName}.png");
                    return new Bitmap(AssetLoader.Open(uri));
                }
                catch
                {
                    return null;
                }
            }
            else
            {
                value = traveler.Name;
            }
        }
        if (value is string name && !string.IsNullOrWhiteSpace(name))
        {
            string cleanName = name.Replace("?", "");
            cleanName = cleanName.Replace(" ", "");
            cleanName = RemoveDiacritics(cleanName);
            
            try
            {
                var uri = new Uri($"avares://OctopathTravelerGUI/Assets/Board/{cleanName}.png");
                return new Bitmap(AssetLoader.Open(uri));
            }
            catch
            {
                return null;
            }
        }
        return null;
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

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}