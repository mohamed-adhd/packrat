namespace packrat.ViewModels;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.Generic;
using Models;



public partial class PackViewModel : ViewModelBase
{
    [ObservableProperty] private MainWindowViewModel _main;
    [ObservableProperty] private string sourcePath;
    [ObservableProperty] private string outputFileName;
    [ObservableProperty] private string outputFolder;
    [ObservableProperty] private List<string> algorithms;
    [ObservableProperty] private string selectedAlgorithm;
    private compress _compress;
    

    public PackViewModel(MainWindowViewModel m)
    {
        _main =m;
        Algorithms = ["Brotli (Best)", "Zstd (Balanced)", "LZ4 (Fast)"];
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
    void Pack()
    {
        _compress.compressfile()
    }

    [RelayCommand]
    void BrowseFolder()
    {
        
    }

}