using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
namespace packrat.ViewModels;
using System;
using System.Collections.Generic;
using CommunityToolkit;
using packrat.Models;
using System.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
public partial class HistoryViewModel : ViewModelBase
{
    [ObservableProperty] private ObservableCollection<HistoryItem> items = new();
    private readonly MainWindowViewModel _main;
    [ObservableProperty] private bool isOperationVisible;
    [ObservableProperty] private double uploadPercent;
    [ObservableProperty] private bool isOperationRunning;
    [ObservableProperty] private bool isOperationDone;
    [ObservableProperty] private System.Progress<double> progress;   
    [ObservableProperty] private string statusText = "";
    [ObservableProperty] private int packsDone;
    [ObservableProperty] private string totalCompressed;
    [ObservableProperty] private string  mostusedalgo;



    private CancellationTokenSource? _cts;


    
[RelayCommand]
void CancelOperation(){
        
}
    



[RelayCommand]
void CloseOperation()
{
    isOperationVisible = false;
    
}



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
        IsOperationDone = false;
        IsOperationVisible = true;
        IsOperationRunning = true;
        Progress = new Progress<double>(p => UploadPercent = p);
        await _main.client.UploadAsync(item.SourceName, "application/octet-stream",_main.SECRET_KEY,progress);
        item.Uploaded = true;
        IsOperationVisible = true;
        IsOperationRunning = false;
        IsOperationDone = true;

    }

    [RelayCommand]
    private async Task Delete(HistoryItem item)
    {
        
        Items.Remove(item);   
    }
    
    
}