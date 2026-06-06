using System.Collections.Generic;

namespace OctopathTravelerGUI.Models.Interfaces;

public interface ITraveler
{
    public string Name { get; }
    public int HP { get; }
    public int MaxHP { get; }
    public int SP { get; }
    public int MaxSP { get; }
    public int BoostPoints { get; }
}