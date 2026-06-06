using System.Collections.Generic;

namespace OctopathTravelerGUI.Models.DTOs;

public class TravelerData
{
    public string Name { get; set; } = string.Empty;
    public StatsData Stats { get; set; } = new();
    public List<string> Weapons { get; set; } = new();
}