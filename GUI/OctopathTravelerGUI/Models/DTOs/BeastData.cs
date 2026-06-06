using System.Collections.Generic;

namespace OctopathTravelerGUI.Models.DTOs;

public class BeastData
{
    public string Name { get; set; } = string.Empty;
    public StatsData Stats { get; set; } = new();
    public string Skill { get; set; } = string.Empty;
    public int Shields { get; set; }
    public List<string> Weaknesses { get; set; } = new();
}