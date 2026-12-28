using CommunityToolkit.Mvvm.Input;
using System.Globalization;
namespace packrat.ViewModels;
using System;
using CommunityToolkit;
using CommunityToolkit.Mvvm.ComponentModel;
public partial class HomeViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _main;
    [ObservableProperty] private int packscounter;
    [ObservableProperty] private string statpercent;
    
    [ObservableProperty] private double sweepAngle;

    public HomeViewModel(MainWindowViewModel cur)
    {   
        _main=cur;
        Packscounter = _main.Packs;
          
        var raw = _main.Total?.Replace(',', '.');  

        if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
        {
            Statpercent = $"{number:0}%";
            SweepAngle = Math.Clamp(number, 0, 100) * 1.8;
        }
        else
        {
            Statpercent = "-1%";
            SweepAngle = 0;
        }
        

    }

    [RelayCommand]
    void switchistory()
    {
        _main.GoHistory();
    }
    [RelayCommand]
    void switchstatus()
    {
        _main.GoStatus();
    }

    [RelayCommand]
    void switchpack()
    {
        _main.GoPack();
    }

    [RelayCommand]
    void logout()
    {
        _main.Logout();
        
    }
}