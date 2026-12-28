using Avalonia.Controls.Shapes;
using System.Threading;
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

public record download(
    string FileName,
    double Size,
    string Algo,
    string Source,
    string FinalName);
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
public  record Downresponse(string Url);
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


public async Task DownloadAsync(string name, double size, string algo, string sourcepath,string finalname, string authToken, string outputFolder, IProgress<double>? progress = null, CancellationToken ct = default)
{
    string  destinationPath="";
    if (algo == "Brotli")
    {
       destinationPath = Path.Combine(outputFolder, Path.GetFileName(name)+".br");

    }
    else if (algo == "Zstd")
    {
       destinationPath = Path.Combine(outputFolder, Path.GetFileName(name)+".zst");
    }
    else if (algo == "LZ4")
    {
       destinationPath = Path.Combine(outputFolder, Path.GetFileName(name)+".lz4");
    }
    if (finalname.Contains(".tar.") && !name.Contains(".tar"))
    {
       destinationPath = destinationPath.Insert(destinationPath.LastIndexOf('.'), ".tar");
    }
    var tempPath = destinationPath + ".part";
    
    try
    {
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authToken);
        var resp=await _http.PostAsJsonAsync("/download-url", new download(name, size, algo, sourcepath, finalname));


        if (!resp.IsSuccessStatusCode)
        {
            var error = await resp.Content.ReadAsStringAsync(ct);
            throw new Exception($"/download-url returned this shi {(int)resp.StatusCode}: {error}");
        }
        var info = await resp.Content.ReadFromJsonAsync<UploadUrlResponse>(cancellationToken: ct)
                   ?? throw new InvalidOperationException("Empty download URL response.");

        using var plain = new HttpClient { Timeout = TimeSpan.FromMinutes(30) };
        using var response = await plain.GetAsync(info.Url, HttpCompletionOption.ResponseHeadersRead, ct);
        response.EnsureSuccessStatusCode();

        long? total = response.Content.Headers.ContentLength;
        Directory.CreateDirectory(outputFolder);
        await using (var source = await response.Content.ReadAsStreamAsync(ct))
        await using (var file = File.Create(tempPath))
        {
            var buffer = new byte[81920];
            long done = 0;
            int read;
            while ((read = await source.ReadAsync(buffer, ct)) > 0)
            {
                await file.WriteAsync(buffer.AsMemory(0, read), ct);
                done += read;
                if (total > 0) progress?.Report(done * 100.0 / total.Value);
            }
        }

        File.Move(tempPath, destinationPath, overwrite: true);
    }
    catch (HttpRequestException ex)
    {
        throw new Exception("Download failed twin ", ex);
    }
    finally
    {
        if (File.Exists(tempPath)) File.Delete(tempPath);
    }
}

public async Task<bool> DeleteAsync(string name, double size, string algo, string sourcepath,
    string finalname, string authToken,  CancellationToken ct = default)
{
    try
    {
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authToken);
        var resp = await _http.PostAsJsonAsync("/delete", new download(name, size, algo, sourcepath, finalname));


        if (!resp.IsSuccessStatusCode)
        {
            var error = await resp.Content.ReadAsStringAsync(ct);
            throw new Exception($"/download-url returned this shi {(int)resp.StatusCode}: {error}");
        }
        return true;
        

    }
    catch (HttpRequestException ex)
    {
        throw new Exception("Delete failed twin ", ex);
    }
}

public async Task UploadAsync(HistoryItem item, string contentType, string keyu, IProgress<double>? progress = null)
{
    var filePath = item.Finalname;
    var info = new { FileName = item.ZipName, ContentType = contentType, Size = item.Size,
        Source = item.SourceName, Algo = item.Algorithm, FinalName = item.Finalname };
        try
        {


            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", keyu);

            var resp = await _http.PostAsJsonAsync("/upload-url", info);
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
            throw new Exception("Upload rejected by B2 twin.", ex);
        }
        
    }

    record UploadUrlResponse(string Url, string Key);
    
}