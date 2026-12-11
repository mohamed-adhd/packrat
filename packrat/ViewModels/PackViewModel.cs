namespace packrat.ViewModels;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.Generic;
using Avalonia.Platform.Storage;
using Avalonia.Controls;
public partial class PackViewModel : ViewModelBase
{
    [ObservableProperty] private MainWindowViewModel _main;
    [ObservableProperty] private string sourcePath;
    [ObservableProperty] private string outputFileName;
    [ObservableProperty] private string outputFolder;
    [ObservableProperty] private List<string> algorithms;
    [ObservableProperty] private string selectedAlgorithm;
    
    

    public PackViewModel(MainWindowViewModel m)
    {
        _main =m;
        Algorithms = ["RLE", "LZ77", "Huffman", "lossy quantizer"];
    }
    [RelayCommand]
    public void homeswitch()
    {
        _main.GoHome();
    }
    [RelayCommand]
    public void switchistory()
    {
        _main.GoHistory();
    }
    [RelayCommand]
    public void switchstatus()
    {
        _main.GoStatus();
    }
    [RelayCommand]
    public void logout()
    {
        _main.Logout();
    }

    [RelayCommand]
    async void BrowseFile()
    {
        var topLevel = TopLevel.GetTopLevel();
        if (topLevel is null) return;
        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Choose a file",
            AllowMultiple = false
        });
    }

    [RelayCommand]
    void Pack()
    {
        
    }

    [RelayCommand]
    void BrowseFolder()
    {
        
    }

}