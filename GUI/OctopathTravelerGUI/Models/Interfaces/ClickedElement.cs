using OctopathTravelerGUI.Models.Enums;

namespace OctopathTravelerGUI.Models.Interfaces;

public class ClickedElement : IClickedElement
{
    public string Text { get; }
    public ClickElementType Type { get; }

    public ClickedElement(string text, ClickElementType type)
    {
        Text = text;
        Type = type;
    }
}