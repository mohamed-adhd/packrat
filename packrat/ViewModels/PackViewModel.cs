namespace packrat.ViewModels;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.Generic;
using Models;
using System.IO;



public partial class PackViewModel : ViewModelBase
{
    [ObservableProperty] private MainWindowViewModel _main;
    [ObservableProperty] private bool isFolderMode;  
    [ObservableProperty] private string sourcePath;
    [ObservableProperty] private string outputFileName;
    [ObservableProperty] private string outputFolder;
    [ObservableProperty] private List<string> algorithms;
    [ObservableProperty] private bool isError;
    [ObservableProperty] private string message = "";
    [ObservableProperty] private string selectedAlgorithm;
    [ObservableProperty] private bool _isCompressing;
    [ObservableProperty] private bool _isSuccess;
    [ObservableProperty] private bool _isFailure;
    [ObservableProperty] private string? _bannerMessage;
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
        if (!IsFolderMode)
        {
            long sf;
            int sp = (int)_compress.GetTotalFreeSpace("/");
            try
            {
                sf = new FileInfo(SourcePath).Length;
            }
            catch (IOException ex)
            {
                IsError = true;
                Message = "file not found ! ";
                return;
            }
            
            if (sf > sp)
            {
                IsError = true;
                Message = "not enough free space for new file ! ";
                return;
            }

            IsCompressing = true;
            int s =_compress.BROTLI(OutputFolder,SourcePath,OutputFileName);
            switch (s)
            {
                case 97 :
                    IsCompressing = false;
                    IsFailure = true;
                    BannerMessage = " file not found ! ";
                    return;
                case 98:
                    IsCompressing = false;
                    IsFailure = true;
                    BannerMessage = " file permission denied !";
                    return;
                case 99:
                    IsCompressing = false;
                    IsFailure = true;
                    BannerMessage = " something went wrong ! ";
                    return;
                case 0 :
                    IsCompressing = false;
                    IsSuccess = true;
                    BannerMessage = " file compressed successfully ! ";
                    return;
                    
            }
            
        }
        
        
    }
    [RelayCommand]
    private void CloseBanner()
    {
        IsSuccess = false;
        IsFailure = false;
        BannerMessage = null;
    }
    [RelayCommand]
    void SetFileMode()
    {
        IsFolderMode = false;
        
    }

    [RelayCommand]
    void SetFolderMode()
    {
        IsFolderMode = true;
        
    }

    [RelayCommand]
    void BrowseFolder()
    {
        
    }

}