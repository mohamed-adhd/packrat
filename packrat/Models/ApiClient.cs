namespace packrat.Models;
using System.Net.Http;
using System.Net.Http.Json;
using System;
using System.Threading.Tasks;
public record creds(string email, string password);

public record loginres(int code);
public record regcreds(string email, string password,string name, string aftername);

public record res(bool pass);
public class ApiClient
{
    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://packrat-git-main-midouamdouni4-7219s-projects.vercel.app/")
    };
    public async Task<int> login(string email, string password)
    {
        var response = await _http.PostAsJsonAsync("/login", new creds(email, password));
        if (!response.IsSuccessStatusCode)
            return -1;
        var result = await response.Content.ReadFromJsonAsync<loginres>();
        return result.code;
    }
    public async Task<int> register(string email, string password,string name,string aftername)
    {
        var response = await _http.PostAsJsonAsync("/register", new regcreds(email, password,name,aftername));
        var result = await response.Content.ReadFromJsonAsync<loginres>();
        return result.code;

    }

    public async Task<int> fetch(int id)
    {
        
    }
}