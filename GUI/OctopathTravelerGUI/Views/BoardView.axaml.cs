using System.Collections.Generic;
using Avalonia.Input;
using Avalonia.Controls;
using Avalonia.Interactivity;
using OctopathTravelerGUI.Models.Enums;
using OctopathTravelerGUI.Models.Interfaces;

namespace OctopathTravelerGUI.Views;

public partial class BoardView : UserControl
{
    public BoardView()
    {
        InitializeComponent();
    }

    public BoardView(IState state)
    {
        InitializeComponent();
        this.DataContext = state;
    }

    private void OnOptionClicked(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Content is string optionSelected)
        {
            OTGUI.Instance?.RegisterClick(optionSelected, ClickElementType.Button);
        }
    }
    
    private void OnBeastClicked(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Border border && border.DataContext is IBeast beast)
        {
            OTGUI.Instance?.RegisterClick(beast.Name, ClickElementType.Beast);
        }
    }
    
    private void OnTravelerClicked(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Border border && border.DataContext is ITraveler traveler)
        {
            OTGUI.Instance?.RegisterClick(traveler.Name, ClickElementType.Traveler);
        }
    }
}