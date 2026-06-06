using System.Collections.Generic;
using OctopathTravelerGUI.Models.Enums;

namespace OctopathTravelerGUI.Models.Interfaces;

public interface IState
{
    public IEnumerable<ITraveler> Travelers { get; }
    public IEnumerable<IBeast> Beasts { get; }
    public IEnumerable<string> Options { get; }
    public Option Option { get; }
    public IEnumerable<string> CurrentRoundTurns { get; }
    public IEnumerable<string> NextRoundTurns { get; }
}