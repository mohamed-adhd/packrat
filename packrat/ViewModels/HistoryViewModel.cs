using System.Net.Mime;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
namespace packrat.ViewModels;
using System;
using System.Collections.Generic;
using CommunityToolkit;
using packrat.Models;
using Avalonia.Controls;
using System.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using System;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.Generic;
using Models;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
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
    [ObservableProperty] private string  outputFolder;



    private CancellationTokenSource? _cts;


    
[RelayCommand]
void CancelOperation(){
        
}
    



[RelayCommand]
void CloseOperation()
{
    IsOperationVisible = false;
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
    private static TopLevel? GetTopLevel()
    {
        var lifetime = Application.Current?.ApplicationLifetime;
        if (lifetime is IClassicDesktopStyleApplicationLifetime desktop)
            return desktop.MainWindow;
        if (lifetime is ISingleViewApplicationLifetime single && single.MainView is not null)
            return TopLevel.GetTopLevel(single.MainView);
        return null;
    }[RelayCommand]
    private async Task Download(HistoryItem item)
    {
        var topLevel = GetTopLevel();
        if (topLevel is null) return;

        var folders = await topLevel.StorageProvider.OpenFolderPickerAsync(
            new FolderPickerOpenOptions { Title = "Save to dis folder", AllowMultiple = false });
        var folder = folders.Count > 0 ? folders[0].TryGetLocalPath() : null;
        if (folder is null) return;

        UploadPercent = 0;
        StatusText = "Download";
        IsOperationDone = false;
        IsOperationRunning = true;
        IsOperationVisible = true;

        _cts = new CancellationTokenSource();
        var progress = new Progress<double>(p => UploadPercent = p);

        try
        {
            await _main.client.DownloadAsync(item.ZipName, item.Size, item.Algorithm,
                item.SourceName, item.Finalname, _main.SECRET_KEY, folder, progress, _cts.Token);
            UploadPercent = 100;
            StatusText = "Download complete";
        }
        catch (OperationCanceledException)
        {
            StatusText = "Download cancelled twin";
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            StatusText = "Download failed bitch";
        }
        finally
        {
            IsOperationRunning = false;
            IsOperationDone = true;  
        }
    }
    [RelayCommand]
    private async Task Upload(HistoryItem item)
    {
        IsOperationDone = false;
        IsOperationVisible = true;
        IsOperationRunning = true;
        Progress = new Progress<double>(p => UploadPercent = p);
        await _main.client.UploadAsync(item, "application/octet-stream", _main.SECRET_KEY, Progress);        item.Uploaded = true;
        IsOperationVisible = true;
        IsOperationRunning = false;
        IsOperationDone = true;

    }

    [RelayCommand]
    private async Task Delete(HistoryItem item)
    {
        IsOperationDone = false;
        IsOperationVisible = true;
        IsOperationRunning = true;
        StatusText = "deleting";
            _cts = new CancellationTokenSource();

            await _main.client.DeleteAsync(item.ZipName, item.Size, item.Algorithm,
                item.SourceName, item.Finalname, _main.SECRET_KEY, _cts.Token);
            UploadPercent = 100;
            IsOperationDone = true;
            IsOperationRunning = false;
            IsOperationVisible = true;
            StatusText = "Delete complete";
        
        
        Items.Remove(item);   
    }
    
    
}