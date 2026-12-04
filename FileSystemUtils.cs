using System.IO.Compression;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Cryptography.X509Certificates;

public static class FileSystemUtils
{
    public static StreamWriter? Log { get; private set; }
    public static string PrepareDirectory(string path) // Stage1.1
    {
        const string destPrexix = "/tmp/";
        if(Directory.Exists(path)) return path;

        if (Path.GetExtension(path) != ".zip")
        {
            string destPath =  Path.Combine(destPrexix, Path.GetFileNameWithoutExtension(path));
            ZipFile.ExtractToDirectory(path, destPath);
            return destPath;
        }

        throw new FileSystemException("THE ENTRY HAS TO BE EITHER A DIRECTORY OR A ZIP ARCHIVE");
    }
    public static int CountFiles(string path, string suffix = "") // Stage1.2
    {
        var files = 
            Directory.EnumerateFiles(path, "*" + suffix, SearchOption.AllDirectories);
        return files.Count();
        
    }
    public static void WatchDirectory(string path) // Stage2.2
    {
        using var watcher = new DirectoryWatcher(path);

        watcher.DirectoryChanged += (_, _) =>
        {
            foreach (var d in watcher.Directories) Console.WriteLine($"d:{d}");
            foreach (var f in watcher.Files) Console.WriteLine($"f:{f}");
        };
        
        Log = new StreamWriter(Path.Combine(path, $"{DateTime.Now.ToString("yyyy_MM_dd hh_mm_ss")}.log"));
        AppDomain.CurrentDomain.ProcessExit += (s, e) =>
        {
            Log?.WriteLine($"{DateTime.Now}: Application exit.");
            Log?.Dispose();
            Log = null;
        };
        Console.ReadLine();
    }
    public class FileSystemException(string? message) : Exception(message) { }
}
