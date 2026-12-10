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

}