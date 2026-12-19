namespace packrat.Models;
using System.Net.Http;
using System.Net.Http.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http.Headers;
public record creds(string email, string password);

public record rescode(int code);
public class Item
{
    public string Name { get; set; }
    public string Source { get; set; }
    public double Size { get; set; }
    public string Algo { get; set; }
    public bool Status { get; set; }
}
public record loginres(int code, string token, int paks, double total, string best);
public record regcreds(string email, string password,string name, string aftername);
public record wifereg(string name, double size,string source,string algo);

public record keyreg(string key);
public record res(bool pass);
public class ApiClient
{
    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://packrat-git-main-midouamdouni4-7219s-projects.vercel.app/")
    };
    public async Task<loginres> login(string email, string password)
    {
        var response = await _http.PostAsJsonAsync("/login", new creds(email, password));
        if (!response.IsSuccessStatusCode)
            return null;
        var result = await response.Content.ReadFromJsonAsync<loginres>();
        Console.WriteLine("NIGGA WE GOT"+result.paks);
        return result;
    }
    public async Task<int> register(string email, string password,string name,string aftername)
    {
        var response = await _http.PostAsJsonAsync("/register", new regcreds(email, password,name,aftername));
        var result = await response.Content.ReadFromJsonAsync<loginres>();
        return result.code;

    }
    
    public async Task<bool> record_that_shi(string key)
    {
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", key);
        var response = await _http.PostAsJsonAsync("/recordit", new keyreg(key));
        var result = await response.Content.ReadFromJsonAsync<res>();
        return result.pass;

    }
    public async Task wifedat(string key,string name , double size,string source,string algo)
    {
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", key);
        var response = await _http.PostAsJsonAsync("/wifedat", new wifereg(name,size,source, algo));
        var result = await response.Content.ReadFromJsonAsync<rescode>();

    }
    
    public async Task<List<HistoryItem>> fetchistory(string key)
    {
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", key);
        var response = await _http.GetAsync("/fetchhi");
        return await response.Content.ReadFromJsonAsync<List<HistoryItem>>() ?? new List<HistoryItem>();


    }
    
}