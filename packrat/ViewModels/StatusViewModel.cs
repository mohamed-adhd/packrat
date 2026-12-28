using System;
using CommunityToolkit.Mvvm.Input;

namespace packrat.ViewModels;
using System.Collections.Generic;
using static Math;
using CommunityToolkit;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using packrat.Models;
using System.Globalization;
public partial class StatusViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _main;
    [ObservableProperty] private string usageText;
    [ObservableProperty] private string freeText;
    [ObservableProperty] private int usedPercent;
    [ObservableProperty] private ObservableCollection<HistoryItem> zips;

    public StatusViewModel(MainWindowViewModel cur)
    {
        _main = cur;
        var raw = _main.Total?.Replace(',', '.');  

        if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
        {
            UsedPercent = Convert.ToInt32(number);  
        }

        Zips = _main.Items;

    }

    [RelayCommand]
    public void UpgradePlan()
    {
        
    }
    [RelayCommand]
    public void logout()
    {
        _main.Logout();
        }
    [RelayCommand]
    public void switchistory()
    {
        _main.GoHistory();
    }
    [RelayCommand]
    public void homeswitch()
    {
        _main.GoHome();
    }
}