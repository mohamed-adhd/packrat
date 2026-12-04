using CommunityToolkit.Mvvm.Input;

namespace packrat.ViewModels;
using System;
using CommunityToolkit;
using CommunityToolkit.Mvvm.ComponentModel;
public partial class StatusViewModel : ViewModelBase
{
    [ObservableProperty] private ViewModelBase current_page;
    [ObservableProperty] private string usageText;
    [ObservableProperty] private string freeText;
    [ObservableProperty] private int usedPercent;

    public StatusViewModel(ViewModelBase cur)
    {
        Current_page = cur;
    }

    [RelayCommand]
    public void UpgradePlan()
    {
        
    }
}