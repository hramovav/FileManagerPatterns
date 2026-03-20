namespace FileManagerPatternsLab5.Infrastructure.Adapters;

public class NtfsAdapter : IFileSystem
{
    private readonly NtfsFileSystem _ntfs;

    public NtfsAdapter(NtfsFileSystem ntfs)
    {
        _ntfs = ntfs;
    }

    public List<string> ListItems(string path) => _ntfs.GetDirectoryEntries(path);

    public byte[] ReadFile(string path) => _ntfs.LoadFile(path);

    public void WriteFile(string path, byte[] data) => _ntfs.SaveFile(path, data);

    public void DeleteItem(string path) => _ntfs.RemoveEntry(path);
}
