using CommunityToolkit.Mvvm.Input;

namespace packrat.ViewModels;
using System;
using CommunityToolkit;
using CommunityToolkit.Mvvm.ComponentModel;
public partial class HistoryViewModel : ViewModelBase
{
    [ObservableProperty] private ViewModelBase current_page;

    public HistoryViewModel(ViewModelBase cur)
    {
        current_page = cur;
    }
}