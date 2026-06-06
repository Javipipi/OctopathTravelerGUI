using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System.Text;

namespace OctopathTravelerGUI.Converters;

public class GetFaceImage : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string name && !string.IsNullOrWhiteSpace(name))
        {
            string cleanName = name.Replace("?", "");
            cleanName = cleanName.Replace(" ", "");
            cleanName = RemoveDiacritics(cleanName);
            
            try
            {
                var uri = new Uri($"avares://OctopathTravelerGUI/Assets/Faces/{cleanName}.png");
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