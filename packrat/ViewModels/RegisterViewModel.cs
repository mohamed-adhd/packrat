using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using System.Threading.Tasks;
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
    async Task Register()
    {
        if (string.IsNullOrWhiteSpace(Password) || string.IsNullOrWhiteSpace(ConfirmPassword) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(LastName) || string.IsNullOrWhiteSpace(FirstName)){
            Message = "Please fill in all fields.";
            IsError = true;
            return;
        }else if (!AcceptedTerms)
        {
            Message = "Please agree to the terms.";
            IsError = true;
            return;
        }
        int x = await _main.client.register(Email, Password,FirstName, LastName);
        if (x == 100)
        {
            Message = "check your inbox for verification !";
        }
        else if (x == 99)
        {
            IsError = true;
            Message = "something went wrong , try again";
        }
        else if (x == 101)
        {
            IsError = true;
            Message = "email already exists";

        }
    }
}