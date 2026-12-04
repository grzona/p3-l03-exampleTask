public class DirectoryWatcher : IDisposable
{
    string Path;
    public readonly string[] Files;
    public readonly string[] Directories;
    public EventHandler? DirectoryChanged;
    
    FileSystemWatcher watcher;
    
    public DirectoryWatcher(string path)
    {
        Path = FileSystemUtils.PrepareDirectory(path);
        Files = Directory.GetFiles(path);
        Directories = Directory.GetDirectories(path);
        watcher = new FileSystemWatcher(Path)
        {
            IncludeSubdirectories = true,
            Filter = "*",
            NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite
        };
    }

    public void Dispose()
    {
        
    }
}
