namespace packrat.Models;
using System.IO.Compression;
using System.IO;
using System;
public class compress
{
    public int BROTLI(string outputfolder, string path,string name )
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