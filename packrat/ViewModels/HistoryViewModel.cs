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
    [ObservableProperty] private ViewModelBase current_page;
    [ObservableProperty] private int packsDone;
    [ObservableProperty] private int totalminutes;
    [ObservableProperty] private int totalCompressed;
    [ObservableProperty] private int totalHours;


    public HistoryViewModel(ViewModelBase cur)
    {
        Current_page = cur;
        
    }

    [RelayCommand]
    public void switchstat()
    {
        Current_page = new StatusViewModel(Current_page);
    }
    [RelayCommand]
    public void logout()
    {
        Current_page = new MainWindowViewModel();
    }
    [RelayCommand]
    public void homeswitch()
    {
        Current_page = new HomeViewModel(Current_page);
    }
}