using System;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;
namespace packrat.ViewModels;
using System.Threading.Tasks;
using packrat.Models;
public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty] private ViewModelBase? current_page;
    [ObservableProperty] private string email = "";
    [ObservableProperty] private string password = "";
    public ApiClient client = new();

    public MainWindowViewModel()
    {
        
    }

    [RelayCommand]
    async Task Loginn()
    {
        if (await client.login(Email, Password))
            Current_page = new HomeViewModel(this);
    }
    [RelayCommand]
    void register()
    {
            Current_page = new RegisterViewModel(this);
    }

    public void GoHome()=> Current_page = new HomeViewModel(this);
    public void GoHistory()=> Current_page = new HistoryViewModel(this);
    public void GoStatus()=> Current_page = new StatusViewModel(this);
    public void Logout(){ Email = ""; Password = ""; Current_page = null; }
}
