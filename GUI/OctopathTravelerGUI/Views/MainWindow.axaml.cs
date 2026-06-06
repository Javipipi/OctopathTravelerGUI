using System.Collections.Generic;
using Avalonia.Controls;

namespace OctopathTravelerGUI.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        LoadTravelersView();
    }

    private void LoadTravelersView()
    {
        var travelersView = new TravelersSelectionView();

        travelersView.OnTravelersConfirmed = OnTravelersTeamConfirmed;

        MainContentArea.Content = travelersView;
    }

    private void OnTravelersTeamConfirmed(string[] selectedTravelers)
    {
        var beastsView = new BeastsSelectionView();
        beastsView.OnBeastsConfirmed = OnBeastsTeamConfirmed;

        MainContentArea.Content = beastsView;

        OTGUI.Instance?.SetTravelersAndContinue(selectedTravelers);
    }

    private void OnBeastsTeamConfirmed(string[] selectedBeasts)
    {
        OTGUI.Instance?.SetBeastsAndContinue(selectedBeasts);
    }
}