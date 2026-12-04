using CommunityToolkit.Mvvm.Input;

namespace packrat.ViewModels;
using System.Collections.Generic;
using CommunityToolkit;
using CommunityToolkit.Mvvm.ComponentModel;
using packrat.Models;
public partial class StatusViewModel : ViewModelBase
{
    [ObservableProperty] private ViewModelBase current_page;
    [ObservableProperty] private string usageText;
    [ObservableProperty] private string freeText;
    [ObservableProperty] private int usedPercent;
    [ObservableProperty] private List<ZipEntry> zips;

    public StatusViewModel(ViewModelBase cur)
    {
        Current_page = cur;
    }

    [RelayCommand]
    public void UpgradePlan()
    {
        
    }
    [RelayCommand]
    public void DeleteZip()
    {
        
    }
    [RelayCommand]
    public void logout()
    {
        Current_page = new MainWindowViewModel();
    }
    [RelayCommand]
    public void switchistory()
    {
        Current_page = new HistoryViewModel(Current_page);
    }
    [RelayCommand]
    public void homeswitch()
    {
        Current_page = new HomeViewModel(Current_page);
    }
}