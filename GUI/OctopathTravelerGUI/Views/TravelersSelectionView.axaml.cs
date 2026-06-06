using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using OctopathTravelerGUI.Models.Interfaces;
using OctopathTravelerGUI.Models.DTOs;

namespace OctopathTravelerGUI.Views;

public partial class TravelersSelectionView : UserControl
{
    private List<TravelerData> _allTravelers = new();
    private ObservableCollection<string> _travelers = new();
    private List<SkillsData> _allSkills = new();
    private ObservableCollection<string> _skills = new();
    private List<PassiveSkillsData> _allPassiveSkills = new();
    private ObservableCollection<string> _passiveSkills = new();
    public Action<string[]>? OnTravelersConfirmed;
    public TravelersSelectionView()
    {
        InitializeComponent();
        LoadJson();
        
        AddedTravelersList.ItemsSource = _travelers;
        CurrentActiveSkillsList.ItemsSource = _skills;
        CurrentPassiveSkillsList.ItemsSource = _passiveSkills;
    }

    private void LoadJson()
    {
        try
        {
            string travelersJson = AssetsPath.ReadEmbeddedJson("characters.json");
            string skillsJson = AssetsPath.ReadEmbeddedJson("skills.json");
            string passiveSkillsJson = AssetsPath.ReadEmbeddedJson("passive_skills.json");

            _allTravelers = JsonSerializer.Deserialize<List<TravelerData>>(travelersJson) ?? new();
            _allSkills = JsonSerializer.Deserialize<List<SkillsData>>(skillsJson) ?? new();
            _allPassiveSkills = JsonSerializer.Deserialize<List<PassiveSkillsData>>(passiveSkillsJson) ?? new();
            
            TravelerComboBox.ItemsSource = _allTravelers.Select(t => t.Name).ToList();
            TravelerActiveSkillsBox.ItemsSource = _allSkills.Select(b => b.Name).ToList();
            TravelerPassiveSkillsBox.ItemsSource = _allPassiveSkills.Select(b => b.Name).ToList();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    
    private void OnAddActiveSkillClick(object? sender, RoutedEventArgs e)
    {
        if (TravelerActiveSkillsBox.SelectedItem == null) return;

        string selectedSkill = TravelerActiveSkillsBox.SelectedItem.ToString()!;
        _skills.Add(selectedSkill);

        TravelerActiveSkillsBox.SelectedItem = null;
    }

    private void OnAddPassiveSkillClick(object? sender, RoutedEventArgs e)
    {
        if (TravelerPassiveSkillsBox.SelectedItem == null) return;

        string selectedSkill = TravelerPassiveSkillsBox.SelectedItem.ToString()!;
        _passiveSkills.Add(selectedSkill);

        TravelerPassiveSkillsBox.SelectedItem = null;
    }
    
    private void OnAddTravelerClick(object? sender, RoutedEventArgs e)
    {
        if (TravelerComboBox.SelectedItem == null) return;
    
        string selected = TravelerComboBox.SelectedItem.ToString()!;

        var dataJson = _allTravelers.FirstOrDefault(t => t.Name == selected);
    
        if (dataJson != null)
        {
            var active = GetActiveSkills(_skills.ToList());
            var passive = GetPassiveSkills(_passiveSkills.ToList());
            string traveler = BuildTravelerInfo(dataJson.Name, active, passive);

            _travelers.Add(traveler);
    
            _skills.Clear();
            _passiveSkills.Clear();
            TravelerComboBox.SelectedItem = null;
        }
    }

    private void OnConfirmClick(object? sender, RoutedEventArgs e)
    {
        string[] travelers = _travelers.ToArray();
        OnTravelersConfirmed?.Invoke(travelers);
    }

    private string GetActiveSkills(List<string> activeSkills)
    {
        string skills = "";
        for (int i = 0; i < activeSkills.Count; i++)
        {
            skills += activeSkills[i];
            if (i + 1 != activeSkills.Count)
            {
                skills += ",";
            }
        }

        return skills;
    }

    private string GetPassiveSkills(List<string> passiveSkills)
    {
        string passives = "";
        for (int i = 0; i < passiveSkills.Count; i++)
        {
            passives += passiveSkills[i];
            if (i + 1 != passiveSkills.Count)
            {
                passives += ",";
            }
        }

        return passives;
    }

    private string BuildTravelerInfo(string name, string actives, string passives)
    {
        string travelerInfo = $"{name}";
        if (actives.Length > 0)
        {
            travelerInfo += $" ({actives})";
        }

        if (passives.Length > 0)
        {
            travelerInfo += $" [{passives}]";
        }

        return travelerInfo;
    }
}