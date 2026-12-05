using CommunityToolkit.Mvvm.Input;

namespace packrat.ViewModels;
using System;
using CommunityToolkit;
using CommunityToolkit.Mvvm.ComponentModel;
public partial class HomeViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _main;

    public HomeViewModel(MainWindowViewModel cur)
    {   
        _main=cur;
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
    void logout()
    {
        _main.Logout();
        
    }
}