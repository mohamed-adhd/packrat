using System;
using System.Linq;
namespace packrat.ViewModels;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.Generic;
using Models;
using System.Formats.Tar;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.Input;
using Avalonia.Platform.Storage;
using Avalonia.Controls;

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
        _compress = new compress();
        Algorithms = ["Brotli", "Zstd", "LZ4"];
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
    async Task Pack()
    {
        if (!IsFolderMode)
        {
            long sf;
            long sp = _compress.GetTotalFreeSpace("/");
            try
            {
                sf = new FileInfo(SourcePath).Length;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"[{SourcePath}] -> {ex.GetType().Name}: {ex.Message}");
                IsError = true;
                Message = "file not found ! ";
                return;
            }
            
            if (sf > sp)
            {
                IsError = true;
                Message = "not enough free space for new file ! ";
                Console.WriteLine(sp);
                return;
            }

            int s=5098;
            IsCompressing = true;
            if (SelectedAlgorithm == "Brotli")
            {
                s= await Task.Run(() => _compress.BROTLI(OutputFolder,SourcePath,OutputFileName));
            }
            else if (SelectedAlgorithm == "Zstd")
            {
                s= await Task.Run(() => _compress.ZSTD(OutputFolder,SourcePath,OutputFileName));
            }
            else if (SelectedAlgorithm == "LZ4")
            {
                s= await Task.Run(() => _compress.LZ4(OutputFolder,SourcePath,OutputFileName));
            }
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
        else
        {
            long size = new DirectoryInfo(SourcePath)
                .EnumerateFiles("*", SearchOption.AllDirectories)
                .Sum(file => file.Length); 
            long sp = _compress.GetTotalFreeSpace("/");
            if (size > sp)
            {
                IsError = true;
                Message = "not enough free space for new file ! ";
                Console.WriteLine(sp);
                return;
            }
            IsCompressing = true;
            int s=5098;
            if (SelectedAlgorithm == "Brotli")
            {
                s= await Task.Run(() => _compress.BROTLI_FOLDER(OutputFolder,SourcePath,OutputFileName));

            }
            else if (SelectedAlgorithm == "Zstd")
            {
                s= await Task.Run(() => _compress.ZSTD_FOLDER(OutputFolder,SourcePath,OutputFileName));
            }
            else if (SelectedAlgorithm == "LZ4")
            {
                s= await Task.Run(() => _compress.LZ4_FOLDER(OutputFolder,SourcePath,OutputFileName));
            }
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
    private async Task CloseBanner()
    {
        IsSuccess = false;
        IsFailure = false;
        BannerMessage = null;
        await _main.client.record_that_shi(_main.SECRET_KEY);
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
    async Task  SaveAndClose()
    {
        string finalname = "";
        long sf=0;
        string ex = ".br";
        if (selectedAlgorithm == "Zstd")
        {
            ex = ".zst";
        }
        else if (selectedAlgorithm == "LZ4")
        {
            ex = ".lz4";
        }
        if (IsFolderMode)
        {
            ex = ".tar" + ex;
        }
        finalname = Path.Combine(OutputFolder, OutputFileName.EndsWith(ex) ? OutputFileName : OutputFileName + ex);
        sf = new FileInfo(finalname).Length;
        
        
        await _main.client.record_that_shi(_main.SECRET_KEY);
        double sizeMb = sf / (1024.0 * 1024.0);
        

        await _main.client.wifedat(_main.SECRET_KEY,OutputFileName, sizeMb,SourcePath,SelectedAlgorithm,finalname);
        IsSuccess = false;
        IsFailure = false;
        BannerMessage = null;


    }


    private static TopLevel? GetTopLevel()
    {
        var lifetime = Application.Current?.ApplicationLifetime;
        if (lifetime is IClassicDesktopStyleApplicationLifetime desktop)
            return desktop.MainWindow;
        if (lifetime is ISingleViewApplicationLifetime single && single.MainView is not null)
            return TopLevel.GetTopLevel(single.MainView);
        return null;
    }

    [RelayCommand]
    private async Task BrowseFile()
    {
        var topLevel = GetTopLevel();
        if (topLevel is null) return;

        if (!IsFolderMode)
        {
            var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Choose a file",
                AllowMultiple = false
            });
            if (files.Count > 0)
                SourcePath = files[0].TryGetLocalPath() ?? "";
        }
        else
        {
            var folders = await topLevel.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
            {
                Title = "Choose a folder",
                AllowMultiple = false
            });
            if (folders.Count > 0)
                SourcePath = folders[0].TryGetLocalPath() ?? "";
        }
    }

    [RelayCommand]
    private async Task BrowseFolder()
    {
        var topLevel = GetTopLevel();
        if (topLevel is null) return;

        var folders = await topLevel.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Choose the output folder",
            AllowMultiple = false
        });
        if (folders.Count > 0)
            OutputFolder = folders[0].TryGetLocalPath() ?? "";
    }
    


}