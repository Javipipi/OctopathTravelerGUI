using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using OctopathTravelerGUI.Models.Interfaces;

namespace OctopathTravelerGUI.Views;

public partial class WinnerView : UserControl
{
    public WinnerView()
    {
        InitializeComponent();
    }
    
    public WinnerView(IWinner winner)
    {
        InitializeComponent();
        this.DataContext = winner;
    }
}