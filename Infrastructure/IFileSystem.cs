namespace FileManagerPatternsLab5.Infrastructure;

public interface IFileSystem
{
    List<string> ListItems(string path);
    byte[] ReadFile(string path);
    void WriteFile(string path, byte[] data);
    void DeleteItem(string path);
}
