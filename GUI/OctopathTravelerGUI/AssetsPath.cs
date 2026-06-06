using System;
using System.IO;
using System.Reflection;
using Avalonia.Platform;

namespace OctopathTravelerGUI;

internal static class AssetsPath
{
    private static readonly Assembly Assembly = typeof(AssetsPath).Assembly;
    private static readonly string AvaresHost = Assembly.GetName().Name!;

    internal static string ReadEmbeddedJson(string fileName)
    {
        var uri = new Uri($"avares://{AvaresHost}/Assets/{fileName}");
        using var stream = AssetLoader.Open(uri);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}