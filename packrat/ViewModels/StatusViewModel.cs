using CommunityToolkit.Mvvm.Input;

namespace packrat.ViewModels;
using System.Collections.Generic;
using CommunityToolkit;
using CommunityToolkit.Mvvm.ComponentModel;
using packrat.Models;
public partial class StatusViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _main;
    [ObservableProperty] private string usageText;
    [ObservableProperty] private string freeText;
    [ObservableProperty] private int usedPercent;
    [ObservableProperty] private List<ZipEntry> zips;

    public StatusViewModel(MainWindowViewModel cur)
    {
        _main = cur;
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