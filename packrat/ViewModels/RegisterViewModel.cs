using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace packrat.ViewModels;
using CommunityToolkit.Mvvm;

public partial  class RegisterViewModel : ViewModelBase
{
    [ObservableProperty] private MainWindowViewModel _main;
    [ObservableProperty] public string message = "";
    [ObservableProperty] public bool isError = false ;
    [ObservableProperty] public bool acceptedTerms = false;
    [ObservableProperty] public string password = "";
    [ObservableProperty] public string confirmPassword = "";
    [ObservableProperty] public string email = "";
    [ObservableProperty] public string lastName = "";
    [ObservableProperty] public string firstName = "";

    public RegisterViewModel(MainWindowViewModel s)
    {
        _main = s;
    }
    
    
    
    [RelayCommand]
    void  GoToLogin()
    {
        _main.Logout();
    }

    [RelayCommand]
    void Register()
    {
        
    }
}