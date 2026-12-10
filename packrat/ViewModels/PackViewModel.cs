namespace packrat.ViewModels;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
public partial class PackViewModel : ViewModelBase
{
    [ObservableProperty] private MainWindowViewModel _main;

    public PackViewModel(MainWindowViewModel m)
    {
        _main =m;
    }
    [RelayCommand]
    public void homeswitch()
    {
        _main.GoHome();
    }

}