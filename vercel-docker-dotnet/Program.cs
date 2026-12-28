using Npgsql;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.Net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;


var builder = WebApplication.CreateSlimBuilder(args);
var secret = Environment.GetEnvironmentVariable("SECRET_KEY")!;

var key = new SymmetricSecurityKey(
    Encoding.UTF8.GetBytes(secret)
);

builder.Services
    .AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,

            ValidateLifetime = true,

            ValidateIssuer = false,
            ValidateAudience = false,

            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
var raw = Environment.GetEnvironmentVariable("CON_STRING");
builder.Services.AddSingleton(NpgsqlDataSource.Create(ToNpgsql(raw)));

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/", () =>
{
    var path = Path.Combine(AppContext.BaseDirectory, "wwwroot", "index.html");
    return File.Exists(path)
        ? Results.File(path, "text/html")
        : Results.NotFound($"Not found: {path}");
});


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



    if (county>0){
        await using var cmdz = db.CreateCommand("SELECT verified FROM users WHERE email = $1 AND password = $2");
        cmdz.Parameters.AddWithValue(body.email);
        cmdz.Parameters.AddWithValue(body.password);
        var used = await cmdz.ExecuteScalarAsync();
        if ((bool)used==false){
            return Results.Ok(new { code=103 });
        }else{
            var secret = Environment.GetEnvironmentVariable("SECRET_KEY")!;
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));  
            var token = new JwtSecurityToken(claims: new[] { new Claim(ClaimTypes.Email, body.email) },expires: DateTime.UtcNow.AddHours(1),signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
            await using var cmdzz = db.CreateCommand("SELECT packs FROM users WHERE email = $1");
            cmdzz.Parameters.AddWithValue(body.email);
            var fytb = await cmdzz.ExecuteScalarAsync();

            await using var popo = db.CreateCommand("SELECT COALESCE(SUM(size), 0) FROM packs WHERE email = $1;");
            popo.Parameters.AddWithValue(body.email);
            var mia = await popo.ExecuteScalarAsync();


            await using var oioi = db.CreateCommand("SELECT algo, COUNT(*) AS times_used FROM packs WHERE email = $1 GROUP BY algo ORDER BY times_used DESC LIMIT 1;");
            oioi.Parameters.AddWithValue(body.email);
            var boi = await oioi.ExecuteScalarAsync();



            return Results.Ok(new LoginResponse(100, new JwtSecurityTokenHandler().WriteToken(token),Convert.ToInt32(fytb),(double)mia,(string)boi));
        }

    }
    else{
        return Results.Ok(new{code=99});
    } 
});








static async Task<IResult> VerifyToken(string token, NpgsqlDataSource db)
{
    var hash = Convert.ToHexString(
        SHA256.HashData(Encoding.UTF8.GetBytes(token))).ToLowerInvariant();

    await using var cmd = db.CreateCommand("""
        WITH t AS (
            UPDATE tokens SET used = true
            WHERE hash = $1 AND used = false
            RETURNING email
        )
        UPDATE users SET verified = true
        WHERE email IN (SELECT email FROM t);
        """);
    cmd.Parameters.AddWithValue(hash);

    if (await cmd.ExecuteNonQueryAsync() == 1)
        return Results.Ok(new { code = 100 });  
    await using var check = db.CreateCommand("SELECT used FROM tokens WHERE hash = $1");
    check.Parameters.AddWithValue(hash);
    var used = await check.ExecuteScalarAsync();

    return used is null
        ? Results.Ok(new { code = 97 })       
        : Results.Ok(new { code = 99 });        
}

app.MapPost("/verify", (TokenRequest body, NpgsqlDataSource db) => VerifyToken(body.hash, db));

































static async Task returnnsend(NpgsqlDataSource db,string email){

    byte[] bytes = RandomNumberGenerator.GetBytes(32);
    string token = Convert.ToBase64String(bytes)
        .Replace('+', '-')
        .Replace('/', '_')
        .TrimEnd('=');

    byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
    string nnn = Convert.ToHexString(hash).ToLowerInvariant();
    await using var cmdo = db.CreateCommand("INSERT INTO tokens (hash,email,used) VALUES($1,$2,False) RETURNING *;");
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






app.MapPost("/recordit", async (HttpContext context, NpgsqlDataSource db) =>
{
    var email = context.User.FindFirst(ClaimTypes.Email)?.Value;

    if (string.IsNullOrEmpty(email))
        return Results.Unauthorized();

    var exp = context.User.FindFirst("exp")?.Value;

    await using var cmdo = db.CreateCommand(
        "UPDATE users SET packs = packs + 1 WHERE email = $1;"
    );

    cmdo.Parameters.AddWithValue(email);

    await cmdo.ExecuteNonQueryAsync();

    return Results.Ok(new { code = 100 });

}).RequireAuthorization();







app.MapPost("/wifedat", async (wifereg req,HttpContext context, NpgsqlDataSource db) =>
{
    var email = context.User.FindFirst(ClaimTypes.Email)?.Value;

    if (string.IsNullOrEmpty(email))
        return Results.Unauthorized();
    var exp = context.User.FindFirst("exp")?.Value;
    await using var cmdo = db.CreateCommand("INSERT INTO packs (name,email,size,algo,sourcepath,finalname) VALUES($1,$2,$3,$4,$5,$6) ;");
    cmdo.Parameters.AddWithValue(req.name);
    cmdo.Parameters.AddWithValue(email);
    cmdo.Parameters.AddWithValue(req.size);
    cmdo.Parameters.AddWithValue(req.algo);
    cmdo.Parameters.AddWithValue(req.source);
    cmdo.Parameters.AddWithValue(req.finalname);
    await cmdo.ExecuteNonQueryAsync();

    return Results.Ok(new { code = 100 });

}).RequireAuthorization();





var keyId    = Environment.GetEnvironmentVariable("B2_KEY_ID");
var appKey   = Environment.GetEnvironmentVariable("B2_APP_KEY");
var bucket   = Environment.GetEnvironmentVariable("B2_BUCKET");
var endpoint = Environment.GetEnvironmentVariable("B2_ENDPOINT"); 
var region   = Environment.GetEnvironmentVariable("B2_REGION");    

var s3Client = new AmazonS3Client(
    new BasicAWSCredentials(keyId, appKey),
    new AmazonS3Config
    {
        ServiceURL = endpoint,
        AuthenticationRegion = region,
        ForcePathStyle = true,
        RequestChecksumCalculation = RequestChecksumCalculation.WHEN_REQUIRED,
        ResponseChecksumValidation = ResponseChecksumValidation.WHEN_REQUIRED
    });

app.MapPost("/delete", async (UploadRequest req, HttpContext context, NpgsqlDataSource db) =>
{
    var email = context.User.FindFirst(ClaimTypes.Email)?.Value;
    if (string.IsNullOrEmpty(email))
        return Results.Unauthorized();
        

    await using var cmd = db.CreateCommand(
        "SELECT id FROM packs " +
        "WHERE name = $1 AND email = $2 AND size = $3 " +
        "AND algo = $4 AND sourcepath = $5 AND finalname = $6 ;");
    cmd.Parameters.AddWithValue(req.FileName);
    cmd.Parameters.AddWithValue(email);
    cmd.Parameters.AddWithValue(req.Size);
    cmd.Parameters.AddWithValue(req.Algo);
    cmd.Parameters.AddWithValue(req.Source);
    cmd.Parameters.AddWithValue(req.FinalName);
    var id = await cmd.ExecuteScalarAsync();
    if (id is null) return Results.NotFound("Pack not found.");

    var folder = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(email!))).ToLowerInvariant();
    var extension = Path.GetExtension(req.FileName).ToLowerInvariant();
    await s3Client.DeleteObjectAsync(bucket, $"uploads/{folder}/{id}{extension}");

    await using var del = db.CreateCommand("DELETE FROM packs WHERE id = $1;");
    del.Parameters.AddWithValue(id);
    await del.ExecuteNonQueryAsync();

    return Results.Ok();

}).RequireAuthorization();


app.MapPost("/upload-url", async (UploadRequest req, HttpContext context, NpgsqlDataSource db) =>
{
    var email = context.User.FindFirst(ClaimTypes.Email)?.Value;
    if (string.IsNullOrEmpty(email))
        return Results.Unauthorized();

    await using var cmd = db.CreateCommand(
        "SELECT id FROM packs " +
        "WHERE name = $1 AND email = $2 AND size = $3 " +
        "AND algo = $4 AND sourcepath = $5 AND finalname = $6 " +
        "LIMIT 1;");
    cmd.Parameters.AddWithValue(req.FileName);
    cmd.Parameters.AddWithValue(email);
    cmd.Parameters.AddWithValue(req.Size);
    cmd.Parameters.AddWithValue(req.Algo);
    cmd.Parameters.AddWithValue(req.Source);
    cmd.Parameters.AddWithValue(req.FinalName);

    var id = await cmd.ExecuteScalarAsync();
    if (id is null)
        return Results.NotFound("Pack not found.");

    await using var update = db.CreateCommand("UPDATE packs SET status = TRUE WHERE id = $1;");
    update.Parameters.AddWithValue(id);
    await update.ExecuteNonQueryAsync();

    var folder = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(email))).ToLowerInvariant();
    var extension = Path.GetExtension(req.FileName).ToLowerInvariant();
    var objectKey = $"uploads/{folder}/{id}{extension}";

    var url = s3Client.GetPreSignedURL(new GetPreSignedUrlRequest
    {
        BucketName  = bucket,
        Key         = objectKey,
        Verb        = HttpVerb.PUT,
        Expires     = DateTime.UtcNow.AddMinutes(10),
        ContentType = req.ContentType
    });

    return Results.Ok(new { url, key = objectKey });
}).RequireAuthorization();





app.MapPost("/download-url", async (UploadRequest req, HttpContext context, NpgsqlDataSource db) =>
{
    var email = context.User.FindFirst(ClaimTypes.Email)?.Value;
    if (string.IsNullOrEmpty(email))
        return Results.Unauthorized();
    await using var cmd = db.CreateCommand(
        "SELECT id FROM packs " +
        "WHERE name = $1 AND email = $2 AND size = $3 " +
        "AND algo = $4 AND sourcepath = $5 AND finalname = $6 " +
        "LIMIT 1;");
    cmd.Parameters.AddWithValue(req.FileName);
    cmd.Parameters.AddWithValue(email);
    cmd.Parameters.AddWithValue(req.Size);
    cmd.Parameters.AddWithValue(req.Algo);
    cmd.Parameters.AddWithValue(req.Source);
    cmd.Parameters.AddWithValue(req.FinalName);

    var id = await cmd.ExecuteScalarAsync();
    if (id is null)
        return Results.NotFound("Pack not found.");

    var folder = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(email))).ToLowerInvariant();
    var extension = Path.GetExtension(req.FileName).ToLowerInvariant();
    var objectKey = $"uploads/{folder}/{id}{extension}";
    try
    {
        await s3Client.GetObjectMetadataAsync(bucket, objectKey);
    }
    catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
    {
        return Results.NotFound("File not uploaded.");
    }
    var disposition = new Microsoft.Net.Http.Headers.ContentDispositionHeaderValue("attachment");
    disposition.SetHttpFileName(req.FileName);

    var url = s3Client.GetPreSignedURL(new GetPreSignedUrlRequest
    {
        BucketName = bucket,
        Key        = objectKey,
        Verb       = HttpVerb.GET,
        Expires    = DateTime.UtcNow.AddMinutes(10),
        ResponseHeaderOverrides = new ResponseHeaderOverrides
        {
            ContentDisposition = disposition.ToString()
        }
    });

    return Results.Ok(new { url, key = objectKey });
}).RequireAuthorization();








app.MapGet("/fetchhi", async (HttpContext context, NpgsqlDataSource db) =>
{
    var email = context.User.FindFirst(ClaimTypes.Email)?.Value;
    if (string.IsNullOrEmpty(email))
        return Results.Unauthorized();
    var exp = context.User.FindFirst("exp")?.Value;
    await using var cmdo = db.CreateCommand("SELECT name,sourcepath,size,algo,status,finalname FROM packs WHERE email=$1");
    cmdo.Parameters.AddWithValue(email);


    

    var hist = new List<object>();
    await using var reader = await cmdo.ExecuteReaderAsync();
    while (await reader.ReadAsync())
    {
        hist.Add(new
        {
            name   = reader.GetString(0),
            source = reader.GetString(1),
            size   = reader.GetDouble(2),   
            algo   = reader.GetString(3),
            status = reader.GetBoolean(4),
            finalname = reader.GetString(5)
        });
    }

    return Results.Ok(hist);

}).RequireAuthorization();


















//god forgive me for the monstrocity i m about to write



// blackblaze section














































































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













record UploadRequest(string FileName, string? ContentType, double Size, string Source, string Algo, string FinalName);
record wifereg (string name, double size,string source,string algo,string finalname);
record RegisterRequest(string name,string aftername,string email, string password);
public record LoginResponse(int code, string? token = null, int? paks = null, double? total = null, string? best = null);
record LoginRequest(string email, string password);
record recordit(string key);
record TokenRequest(string hash);
