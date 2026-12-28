using System;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
namespace packrat.ViewModels;
using System.Collections.Generic;
using static Math;
using CommunityToolkit;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using packrat.Models;
using System.Globalization;
public partial class StatusViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _main;
    [ObservableProperty] private string usageText;
    [ObservableProperty] private string freeText;
    [ObservableProperty] private int usedPercent;
    [ObservableProperty] private ObservableCollection<HistoryItem> zips;

    public StatusViewModel(MainWindowViewModel cur)
    {
        _main = cur;
        var raw = _main.Total?.Replace(',', '.');

        if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
        {
            var percent = Math.Clamp(number / 200.0 * 100, 0, 100);

            UsedPercent = (int)Math.Round(percent); 
            UsageText = $"{UsedPercent}%";           
        }

        _ = LoadAsync(); 
    }

    private async Task LoadAsync()
    {
        try
        {
            if (_main.Items.Count == 0)
            {
                var list = await _main.client.fetchistory(_main.SECRET_KEY);
                _main.Items = new ObservableCollection<HistoryItem>(list);
            }

            Zips = _main.Items;
        }
        catch (Exception ex)
        {
            UsageText = $"Could not load dat shi: {ex.Message}";
        }
    }


    [RelayCommand]
    public void UpgradePlan()
    {
        
    }
    [RelayCommand]
    public void logout()
    {
        _main.Logout();
        }
    [RelayCommand]
    public async  void switchistory()
    {
        
        _main.GoHistory();
    }
    [RelayCommand]
    public void homeswitch()
    {
        _main.GoHome();
    }
}