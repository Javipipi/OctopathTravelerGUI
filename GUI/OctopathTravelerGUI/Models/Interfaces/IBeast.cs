namespace OctopathTravelerGUI.Models.Interfaces;

public interface IBeast
{
    public string Name { get; }
    public int HP { get; }
    public int MaxHP { get; }
    public int Shields { get; }
}