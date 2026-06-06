using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using OctopathTravelerGUI.Models.Enums;
using OctopathTravelerGUI.Models.Interfaces;
using OctopathTravelerGUI.Views;

namespace OctopathTravelerGUI;

public class OTGUI
{
    private ManualResetEvent _wait = new(false);
    private BlockingCollection<IClickedElement> _clickQueue = new BlockingCollection<IClickedElement>();
    
    private string[]? _travelersTeam;
    private string[]? _beastsTeam;
    public static OTGUI? Instance { get; private set; }

    public OTGUI()
    {
        Instance = this;
    }

    public void Start(Action startProgram)
    {
        Task.Run(() => startProgram());
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(Array.Empty<string>());
    }

    public string[] GetTravelersTeam()
    {
        _wait.Reset();
        _wait.WaitOne();
        return _travelersTeam!;
    }
    
    internal void SetTravelersAndContinue(string[] travelers)
    {
        _travelersTeam = travelers;
        _wait.Set();
    }

    public string[] GetBeastsTeam()
    {
        _wait.Reset();
        _wait.WaitOne();
        return _beastsTeam!;
    }
    
    internal void SetBeastsAndContinue(string[] beasts)
    {
        _beastsTeam = beasts;
        _wait.Set();
    }
    
    public void ShowInvalidTeams()
    {
        Dispatcher.UIThread.Post(() =>
        {
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop && 
                desktop.MainWindow is MainWindow mainWindow)
            {
                mainWindow.MainContentArea.Content = new InvalidTeamsView();
            }
        });
    }
    
    public void Update(IState state)
    {
        Dispatcher.UIThread.Post(() =>
        {
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop && 
                desktop.MainWindow is MainWindow mainWindow)
            {
                mainWindow.MainContentArea.Content = new BoardView(state);
            }
        });
    }
    
    public IClickedElement GetClickedElement()
    {
        return _clickQueue.Take();
    }
    
    internal void RegisterClick(string text, ClickElementType type)
    {
        _clickQueue.Add(new ClickedElement(text, type));
    }
    
    public void ShowWinner(IWinner winner)
    {
        Dispatcher.UIThread.Post(() =>
        {
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop && 
                desktop.MainWindow is MainWindow mainWindow)
            {
                mainWindow.MainContentArea.Content = new WinnerView(winner);
            }
        });
    }
    
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace();
}