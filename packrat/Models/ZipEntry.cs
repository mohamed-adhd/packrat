using CommunityToolkit.Mvvm.Input;

namespace packrat.Models;
using CommunityToolkit.Mvvm.ComponentModel;

public partial class ZipEntry : ObservableObject
{
    [ObservableProperty] private string name = "";
    [ObservableProperty] private string sizeText = "";

    
}