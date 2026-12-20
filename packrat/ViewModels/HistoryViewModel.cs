using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
namespace packrat.ViewModels;
using System;
using System.Collections.Generic;
using CommunityToolkit;
using packrat.Models;

using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
public partial class HistoryViewModel : ViewModelBase
{
    [ObservableProperty] private ObservableCollection<HistoryItem> items = new();
    private readonly MainWindowViewModel _main;
    [ObservableProperty] private int packsDone;
    [ObservableProperty] private string totalCompressed;
    [ObservableProperty] private string  mostusedalgo;


    public HistoryViewModel(MainWindowViewModel cur)
    {
        _main = cur;
        packsDone = _main.Packs;
        Mostusedalgo=_main.Mostusedalgo;
        TotalCompressed = _main.Total+" MB";
        Items=_main.Items;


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
    [RelayCommand]
    private async Task Download(HistoryItem item)
    {
       
    }

    [RelayCommand]
    private async Task Upload(HistoryItem item)
    {
        item.Uploaded = true;
    }

    [RelayCommand]
    private async Task Delete(HistoryItem item)
    {
        
        Items.Remove(item);   
    }
    
    
}