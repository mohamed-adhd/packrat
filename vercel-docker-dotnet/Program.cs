using Npgsql;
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
        return Results.Ok(new { msg = "email" });
    }


    await using var cmdo = db.CreateCommand("SELECT COUNT(*) FROM users WHERE email = $1 AND password = $2");
    
    
    cmdo.Parameters.AddWithValue(body.email);
    cmdo.Parameters.AddWithValue(body.password);

    var county = (long)(await cmdo.ExecuteScalarAsync())!;
    return county > 0
        ? Results.Ok(new { pass = true })
        : Results.Ok(new{pass = false});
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
