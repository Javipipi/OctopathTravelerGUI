using System.Collections.Generic;
using OctopathTravelerGUI.Models.Enums;

namespace OctopathTravelerGUI.Models.Interfaces;

public interface IWinner
{
    public WinnerOption WinnerOption { get; }
    public IEnumerable<string> Team { get; }
}