namespace packrat.Models;
using System.IO.Compression;
using System.IO;
using System;
public class compress
{
    public int compressfile(string outputfolder, string path,string name , int mode)
    {
        byte[] bytes = File.ReadAllBytes(path);
        if (bytes == null) return 97;
        try 
        {
            using var fs = File.Create(Path.Combine(path, name));
            using var brotli = new BrotliStream(fs, CompressionLevel.Optimal);
            brotli.Write(bytes, 0, bytes.Length);
        }
        catch (IOException ex)
        {
            return 97;
        }
        catch (UnauthorizedAccessException ex)
        {
            return 98;
        }
        catch (Exception ex)
        {
            return 99;
        }

        return 0;


    }
}