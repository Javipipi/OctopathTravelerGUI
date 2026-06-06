using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Interactivity;
using OctopathTravelerGUI.Models.DTOs;

namespace OctopathTravelerGUI.Views;

public partial class BeastsSelectionView : UserControl
{
    private List<BeastData> _allBeasts = new();
    private ObservableCollection<string> _beasts = new();
    public Action<string[]>? OnBeastsConfirmed;
    
    public BeastsSelectionView()
    {
        InitializeComponent();
        LoadJson();
        AddedBeastsList.ItemsSource = _beasts;
    }
    
    private void LoadJson()
    {
        try
        {
            string beastsJson = AssetsPath.ReadEmbeddedJson("enemies.json");

            _allBeasts = JsonSerializer.Deserialize<List<BeastData>>(beastsJson) ?? new();
            
            BeastComboBox.ItemsSource = _allBeasts.Select(b => b.Name).ToList();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    
    private void OnAddBeastClick(object? sender, RoutedEventArgs e)
    {
        if (BeastComboBox.SelectedItem == null) return;
    
        string selected = BeastComboBox.SelectedItem.ToString()!;
    
        _beasts.Add(selected);
    }

    private void OnConfirmClick(object? sender, RoutedEventArgs e)
    {
        string[] beasts = _beasts.ToArray();
        OnBeastsConfirmed?.Invoke(beasts);
    }
}