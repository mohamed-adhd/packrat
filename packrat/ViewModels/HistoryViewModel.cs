using CommunityToolkit.Mvvm.Input;

namespace packrat.ViewModels;
using System;
using System.Collections.Generic;
using CommunityToolkit;
using packrat.Models;

using CommunityToolkit.Mvvm.ComponentModel;
public partial class HistoryViewModel : ViewModelBase
{
    [ObservableProperty] private List<HistoryItem> items;
    private readonly MainWindowViewModel _main;
    [ObservableProperty] private int packsDone;
    [ObservableProperty] private int totalminutes;
    [ObservableProperty] private int totalCompressed;
    [ObservableProperty] private int totalHours;


    public HistoryViewModel(MainWindowViewModel cur)
    {
        _main = cur;
        
    }

    [RelayCommand]
    public void switchstat()
    {
        _main.GoStatus();
    }
    [RelayCommand]
    public void logout()
    {
        _main.Logout();
    }
    [RelayCommand]
    public void homeswitch()
    {
            
        _main.GoHome();
    }
    
    
}