using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;
namespace packrat.ViewModels;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using packrat.Models;
public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty] private ViewModelBase? current_page;
    [ObservableProperty] private string email = "";
    [ObservableProperty] private int packs;
    [ObservableProperty] private string password = "";
    [ObservableProperty] private bool isError;
    [ObservableProperty] private string message = "";
    public ApiClient client = new ApiClient();
    [ObservableProperty] private string sECRET_KEY = "";
    [ObservableProperty] private string  total = "";
    [ObservableProperty] private string mostusedalgo = "";
    [ObservableProperty] private ObservableCollection<HistoryItem> items = new();

    public MainWindowViewModel()
    {
        
    }

    [RelayCommand]
    async Task Loginn()
    {
        loginres x = await client.login(Email, Password);
        if (x == null)
        {
            IsError = true;
            Message = "Server returned an empty response";
            return;
        }
        if (x.code == 100)
        {
            SECRET_KEY = x.token;
            Packs = x.paks;
            Total = x.total.ToString().Substring(0,4);
            Mostusedalgo=x.best;
            
            Current_page = new HomeViewModel(this);
        }else if (x.code == 99)
        {
            IsError = true;
            Message = "something went wrong , try again";
        }else if (x.code == 102)
        {
            IsError = true;
            Message = "email doesnt exist";
        }else if (x.code == 103)
        {
            IsError = true;
            Message = "email not verified , check your inbox!";
        }
    }

    [RelayCommand]
    async Task regista()
    {
        Current_page = new RegisterViewModel(this);

    }

    public void GoHome()=> Current_page = new HomeViewModel(this);

    public async void GoHistory()
    {
        if ( Items.Count == 0)
        {
            var list = await client.fetchistory(SECRET_KEY);
            Items = new ObservableCollection<HistoryItem>(list);
        }
        Current_page = new HistoryViewModel(this);
    } 
    public void GoStatus()=> Current_page = new StatusViewModel(this);
    public void Logout(){ Email = ""; Password = ""; Current_page = null; }
    public void GoPack()=> Current_page = new PackViewModel(this);
}
