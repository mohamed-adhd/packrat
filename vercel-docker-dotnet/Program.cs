using Npgsql;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;


using System.Net;






var builder = WebApplication.CreateSlimBuilder(args);


var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
var raw = Environment.GetEnvironmentVariable("CON_STRING");
builder.Services.AddSingleton(NpgsqlDataSource.Create(ToNpgsql(raw)));

var app = builder.Build();

app.MapGet("/", () => Results.Json(new { state = "online" }));




app.MapPost("/login", async (LoginRequest body, NpgsqlDataSource db) =>
{
    await using var cmd = db.CreateCommand("SELECT COUNT(*) FROM users WHERE email = $1");
    cmd.Parameters.AddWithValue(body.email);
    var count = (long)(await cmd.ExecuteScalarAsync())!;
    if (count==0){
        return Results.Ok(new { code=102});
    }


    await using var cmdo = db.CreateCommand("SELECT COUNT(*) FROM users WHERE email = $1 AND password = $2");
    
    
    cmdo.Parameters.AddWithValue(body.email);
    cmdo.Parameters.AddWithValue(body.password);

    var county = (long)(await cmdo.ExecuteScalarAsync())!;
    return county > 0
        ? Results.Ok(new { code=100 })
        : Results.Ok(new{code=99});
});









app.MapPost("/verify", async (TokenRequest body, NpgsqlDataSource db) =>
{
    byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
    string nnn = Convert.ToHexString(hash).ToLowerInvariant();
    await using var cmd = db.CreateCommand("SELECT * FROM tokens WHERE hash = $1");
    cmd.Parameters.AddWithValue(body.hash);
    var count = (long)(await cmd.ExecuteScalarAsync())!;
    if (count==0){
        return Results.Ok(new { code=97});
    }


    await using var cmdo = db.CreateCommand("SELECT used FROM tokens WHERE hash=$1 ");

    cmd.Parameters.AddWithValue(body.hash);
    var result = await cmd.ExecuteScalarAsync();
    
    
    if (!result){
        return Results.Ok(new{code=99});
    }
    else {
        await using var cmd = db.CreateCommand("SELECT email FROM tokens WHERE hash = $1;");
        cmd.Parameters.AddWithValue(body.hash);
        var email = await cmd.ExecuteScalarAsync();



        await using var cmdo = db.CreateCommand("UPDATE tokens SET used = True WHERE hash = $1;");
        cmdo.Parameters.AddWithValue(body.hash);
        await cmdo.ExecuteScalarAsync();

        await using var cmdoo = db.CreateCommand("UPDATE users SET verified = True WHERE email = $1;");
        cmdoo.Parameters.AddWithValue(email);
        await cmdoo.ExecuteScalarAsync();
        return Results.Ok(new{code=100});

    }
        
});


















static async Task returnnsend(NpgsqlDataSource db,string email){

    byte[] bytes = RandomNumberGenerator.GetBytes(32);
    string token = Convert.ToBase64String(bytes)
        .Replace('+', '-')
        .Replace('/', '_')
        .TrimEnd('=');

    byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
    string nnn = Convert.ToHexString(hash).ToLowerInvariant();
    await using var cmdo = db.CreateCommand("INSERT INTO tokens (hash,email,created_at,used) VALUES($1,$2,CURRENT_TIMESTAMP,False) RETURNING *;");
    cmdo.Parameters.AddWithValue(nnn);
    cmdo.Parameters.AddWithValue(email);
    await cmdo.ExecuteNonQueryAsync(); 

    var fromAddress = "oscuolaa@gmail.com";
    var appPassword = Environment.GetEnvironmentVariable("GMAIL_API"); 
    using var client = new SmtpClient("smtp.gmail.com",587){
        EnableSsl = true,                
        DeliveryMethod = SmtpDeliveryMethod.Network,
        UseDefaultCredentials = false,        
        Credentials = new NetworkCredential(fromAddress, appPassword)
    };
        string link = "https://packrat-git-main-midouamdouni4-7219s-projects.vercel.app/email-verified?token=" + token;
    using var message = new MailMessage
    {
        From = new MailAddress(fromAddress, "Packrat"),
        Subject = "account verification",
        Body = $"<p>Click to verify your account: <a href=\"{link}\">Verify account</a></p>",
        IsBodyHtml = true
    };
    message.To.Add(email);
    try
    {
        await client.SendMailAsync(message);
        Console.WriteLine("Sent!");
    }
    catch (SmtpException ex)
    {
        Console.WriteLine($"Failed: {ex.StatusCode} - {ex.Message}");
    }   
}
app.UseStaticFiles();

app.MapGet("/email-verified", () =>
{
    var path = Path.Combine(AppContext.BaseDirectory, "wwwroot", "email-verified.html");
    return File.Exists(path)
        ? Results.File(path, "text/html")
        : Results.NotFound($"Not found: {path}");
});



app.MapPost("/register", async (RegisterRequest body, NpgsqlDataSource db) =>
{
    await using var cmd = db.CreateCommand("SELECT COUNT(*) FROM users WHERE email = $1");
    cmd.Parameters.AddWithValue(body.email);
    var count = (long)(await cmd.ExecuteScalarAsync())!;
    if (count!=0){
        return Results.Ok(new { code=101});
    }


    await using var cmdo = db.CreateCommand("INSERT INTO users (name,aftername,email,password,creation_date) VALUES($1,$2,$3,$4,CURRENT_DATE) RETURNING *;");
    cmdo.Parameters.AddWithValue(body.name);
    cmdo.Parameters.AddWithValue(body.aftername);
    cmdo.Parameters.AddWithValue(body.email);
    cmdo.Parameters.AddWithValue(body.password);
    var rows = await cmdo.ExecuteNonQueryAsync();   
    if (rows == 1)
    {
        await returnnsend(db, body.email);
        return Results.Ok(new { code = 100 });
    }
    return Results.Ok(new { code = 99 });
});





app.Run();

static string ToNpgsql(string url)
{
    if (!url.StartsWith("postgres")) return url;
    var u = new Uri(url);
    var user = u.UserInfo.Split(':', 2);
    return new NpgsqlConnectionStringBuilder
    {
        Host = u.Host,
        Port = u.Port > 0 ? u.Port : 5432,
        Database = u.AbsolutePath.TrimStart('/'),
        Username = Uri.UnescapeDataString(user[0]),
        Password = Uri.UnescapeDataString(user[1]),
        SslMode = SslMode.Require
    }.ConnectionString;
}

record LoginRequest(string email, string password);
record TokenRequest(string hash);
record RegisterRequest(string name,string aftername,string email, string password);
