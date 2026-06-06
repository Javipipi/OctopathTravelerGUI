using OctopathTravelerGUI.Models.Enums;

namespace OctopathTravelerGUI.Models.Interfaces;

public interface IClickedElement
{
    string Text { get; }
    ClickElementType Type { get; }
}