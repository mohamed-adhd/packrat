using CommunityToolkit.Mvvm.Input;

namespace packrat.ViewModels;
using System;
using CommunityToolkit;
using CommunityToolkit.Mvvm.ComponentModel;
public partial class HomeViewModel : ViewModelBase
{
    [ObservableProperty] private ViewModelBase current_page;

    public HomeViewModel(ViewModelBase cur)
    {
        current_page = cur;
    }

    [RelayCommand]
    void switchistory()
    {
        current_page = new HistoryViewModel(current_page);
    }
}