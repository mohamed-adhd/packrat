namespace packrat.Models;
using System.IO.Compression;
using System.IO;
using System;
using System.Formats.Tar;
using ZstdSharp;
using K4os.Compression.LZ4.Streams;
public class compress
{
    public int BROTLI(string outputfolder, string path, string name)
    {
        try
        {
            if (!File.Exists(path)) return 97;

            Directory.CreateDirectory(outputfolder);
            string outPath = Path.Combine(outputfolder,
                name.EndsWith(".br") ? name : name + ".br");

            using var input = File.OpenRead(path);
            using var output = File.Create(outPath);
            using var brotli = new BrotliStream(output, CompressionLevel.Optimal);
            input.CopyTo(brotli);
        }
        catch (UnauthorizedAccessException)
        {
            return 98;
        }
        catch (FileNotFoundException)
        {
            return 97;
        }
        catch (DirectoryNotFoundException)
        {
            return 97;
        }
        catch (Exception)
        {
            return 99;
        }

        return 0;
    }
    
    
    public int BROTLI_FOLDER(string outputfolder, string path, string name)
    {
        try
        {
            if (!Directory.Exists(path)) return 97;

            Directory.CreateDirectory(outputfolder);
            string outPath = Path.Combine(outputfolder,
                name.EndsWith(".tar.br") ? name : name + ".tar.br");

            using var output = File.Create(outPath);
            using var brotli = new BrotliStream(output, CompressionLevel.Optimal);
            TarFile.CreateFromDirectory(path,brotli,includeBaseDirectory:true);

        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"PERMISSION: {ex.Message}");
            return 98;
        }
        catch (FileNotFoundException)
        {
            return 97;
        }
        catch (DirectoryNotFoundException)
        {
            return 97;
        }
        catch (Exception)
        {
            return 99;
        }

        return 0;
    }

    
    public int ZSTD(string outputfolder, string path, string name)
    {
        try
        {
            if (!File.Exists(path)) return 97;

            Directory.CreateDirectory(outputfolder);
            string outPath = Path.Combine(outputfolder,
                name.EndsWith(".zst") ? name : name + ".zst");

            using var input = File.OpenRead(path);
            using var output = File.Create(outPath);
            using var zs = new CompressionStream(output, 9);
            input.CopyTo(zs);
        }
        catch (UnauthorizedAccessException)
        {
            return 98;
        }
        catch (FileNotFoundException)
        {
            return 97;
        }
        catch (DirectoryNotFoundException)
        {
            return 97;
        }
        catch (Exception)
        {
            return 99;
        }

        return 0;
    }

    
    public int ZSTD_FOLDER(string outputfolder, string path, string name)
    {
        try
        {
            if (!Directory.Exists(path)) return 97;

            Directory.CreateDirectory(outputfolder);
            string outPath = Path.Combine(outputfolder,
                name.EndsWith(".tar.zst") ? name : name + ".tar.zst");

            using var output = File.Create(outPath);
            using var zs = new CompressionStream(output, 9);
            TarFile.CreateFromDirectory(path,zs,includeBaseDirectory:true);

        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"PERMISSION: {ex.Message}");
            return 98;
        }
        catch (FileNotFoundException)
        {
            return 97;
        }
        catch (DirectoryNotFoundException)
        {
            return 97;
        }
        catch (Exception)
        {
            return 99;
        }

        return 0;
    }

    
    public int LZ4(string outputfolder, string path, string name)
    {
        try
        {
            if (!File.Exists(path)) return 97;

            Directory.CreateDirectory(outputfolder);
            string outPath = Path.Combine(outputfolder,
                name.EndsWith(".lz4") ? name : name + ".lz4");

            using var input = File.OpenRead(path);
            using var output = File.Create(outPath);
            using var lz = LZ4Stream.Encode(output);
            input.CopyTo(lz);
        }
        catch (UnauthorizedAccessException)
        {
            return 98;
        }
        catch (FileNotFoundException)
        {
            return 97;
        }
        catch (DirectoryNotFoundException)
        {
            return 97;
        }
        catch (Exception)
        {
            return 99;
        }

        return 0;
    }

    
    public int LZ4_FOLDER(string outputfolder, string path, string name)
    {
        try
        {
            if (!Directory.Exists(path)) return 97;

            Directory.CreateDirectory(outputfolder);
            string outPath = Path.Combine(outputfolder,
                name.EndsWith(".tar.lz4") ? name : name + ".tar.lz4");

            using var output = File.Create(outPath);
            using var lz = LZ4Stream.Encode(output);
            TarFile.CreateFromDirectory(path,lz,includeBaseDirectory:true);

        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"PERMISSION: {ex.Message}");
            return 98;
        }
        catch (FileNotFoundException)
        {
            return 97;
        }
        catch (DirectoryNotFoundException)
        {
            return 97;
        }
        catch (Exception)
        {
            return 99;
        }

        return 0;
    }

    
    
    
    
    
    // Source - https://stackoverflow.com/a/6815482
// Posted by erez dan, modified by community. See post 'Timeline' for change history
// Retrieved 2026-12-17, License - CC BY-SA 4.0

    public  long GetTotalFreeSpace(string driveName)
    {
        foreach (DriveInfo drive in DriveInfo.GetDrives())
        {
            if (drive.IsReady && drive.Name == driveName)
            {
                return drive.TotalFreeSpace;
            }
        }
        return -1;
    }

}