namespace FileManagerPatternsLab5.Infrastructure.Adapters;

public class CloudAdapter : IFileSystem
{
    private readonly CloudDriveApi _cloudApi;

    public CloudAdapter(CloudDriveApi cloudApi)
    {
        _cloudApi = cloudApi;
    }

    public List<string> ListItems(string path) => _cloudApi.Children(path).ToList();

    public byte[] ReadFile(string path) => _cloudApi.GetObject(path);

    public void WriteFile(string path, byte[] data) => _cloudApi.PutObject(path, data);

    public void DeleteItem(string path) => _cloudApi.RemoveObject(path);
}
