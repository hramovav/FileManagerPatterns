namespace FileManagerPatternsLab5.Infrastructure.Adapters;

public class FtpAdapter : IFileSystem
{
    private readonly FtpStorage _ftpStorage;

    public FtpAdapter(FtpStorage ftpStorage)
    {
        _ftpStorage = ftpStorage;
    }

    public List<string> ListItems(string path) => _ftpStorage.GetNames(path).ToList();

    public byte[] ReadFile(string path) => _ftpStorage.Download(path);

    public void WriteFile(string path, byte[] data) => _ftpStorage.Upload(path, data);

    public void DeleteItem(string path) => _ftpStorage.DeleteRemote(path);
}
