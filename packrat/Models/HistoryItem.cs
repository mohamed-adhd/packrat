using CommunityToolkit.Mvvm.ComponentModel;

namespace packrat.Models;

public partial class HistoryItem : ObservableObject
{
    [ObservableProperty] private string zipName = "";
    [ObservableProperty] private string sourceName = "";
    [ObservableProperty] private bool uploaded;
    [ObservableProperty] private string algorithm = "";
    [ObservableProperty] private string size = "";
}