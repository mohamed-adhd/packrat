using Avalonia.Controls.Shapes;

namespace packrat.Models;
using System.Net.Http;
using System.Net.Http.Json;
using System;
using System.IO;
using static Path;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http.Headers;
public record creds(string email, string password);
record UploadUrlResponse(string Url, string Key);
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
public record wifereg(string name, double size,string source,string algo,string finalname);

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
    
    public async Task<int> record_that_shi(string key)
    {
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", key);
        var response = await _http.PostAsJsonAsync("/recordit", new keyreg(key));
        var result = await response.Content.ReadFromJsonAsync<rescode>();
        return result.code;

    }
    public async Task wifedat(string key,string name , double size,string source,string algo,string finalname)
    {
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", key);
        var response = await _http.PostAsJsonAsync("/wifedat", new wifereg(name,size,source, algo,finalname));
        var result = await response.Content.ReadFromJsonAsync<rescode>();

    }
    
    public async Task<List<HistoryItem>> fetchistory(string key)
    {
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", key);
        var response = await _http.GetAsync("/fetchhi");
        return await response.Content.ReadFromJsonAsync<List<HistoryItem>>() ?? new List<HistoryItem>();


    }

    public async Task DownloadAsync(string name, double size, string algo, string sourcepath, string finalname,string key,string destinationPath)
    {
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", key);

        using var response = await _http.GetAsync("/download_url");
        response.EnsureSuccessStatusCode();

        await using var file = File.Create(destinationPath);
        await response.Content.CopyToAsync(file);
    }


    public async Task UploadAsync(string filePath, string contentType, string keyu,IProgress<double>? progress = null)
    {
        try
        {


            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", keyu);

            var resp = await _http.PostAsJsonAsync("/upload-url",
                new { FileName = Path.GetFileName(filePath), ContentType = contentType });
            resp.EnsureSuccessStatusCode();
            var (url, key) = await resp.Content.ReadFromJsonAsync<UploadUrlResponse>();
            Console.WriteLine(url);
            using var plain = new HttpClient { Timeout = TimeSpan.FromMinutes(30) };
            await using var stream = File.OpenRead(filePath);
            var content = new ProgressStreamContent(stream, progress ?? new Progress<double>());
            content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
            var put = await plain.PutAsync(url, content);
            var body = await put.Content.ReadAsStringAsync();
            put.EnsureSuccessStatusCode();
        }
        catch (HttpRequestException ex)
        {
            throw new Exception("Upload rejected by B2 (connection closed early). Check the presigned URL with curl.", ex);
        }
        
    }

    record UploadUrlResponse(string Url, string Key);
    
}