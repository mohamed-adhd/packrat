using CommunityToolkit.Mvvm.Input;

namespace packrat.ViewModels;
using System;
using CommunityToolkit;
using CommunityToolkit.Mvvm.ComponentModel;
public partial class HistoryViewModel : ViewModelBase
{
    [ObservableProperty] private ViewModelBase current_page;
    [ObservableProperty] private int packsDone;
    [ObservableProperty] private int totalminutes;
    [ObservableProperty] private int totalCompressed;


    public HistoryViewModel(ViewModelBase cur)
    {
        Current_page = cur;
        
    }
}