using FileManagerPatternsLab5.Infrastructure;

namespace FileManagerPatternsLab5.Services;

public class FileManagerFacade
{
    private readonly IFileSystem _sourceFS;
    private readonly IFileSystem _targetFS;

    public FileManagerFacade(IFileSystem sourceFS, IFileSystem targetFS)
    {
        _sourceFS = sourceFS;
        _targetFS = targetFS;
    }

    public void SyncFolder(string sourcePath, string targetPath)
    {
        SyncFolderInternal(sourcePath, targetPath);
        Console.WriteLine("Синхронизация завершена.");
    }

    public void Backup(string sourcePath, string backupPath)
    {
        try
        {
            SyncFolderInternal(sourcePath, backupPath);
            Console.WriteLine("Резервное копирование завершено.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка резервного копирования: {ex.Message}");
        }
    }

    private void SyncFolderInternal(string sourcePath, string targetPath)
    {
        foreach (var itemName in _sourceFS.ListItems(sourcePath))
        {
            var sourceItemPath = Combine(sourcePath, itemName);
            var targetItemPath = Combine(targetPath, itemName);

            try
            {
                var data = _sourceFS.ReadFile(sourceItemPath);
                _targetFS.WriteFile(targetItemPath, data);
                Console.WriteLine($"Файл {sourceItemPath} -> {targetItemPath}");
            }
            catch (FileNotFoundException)
            {
                throw;
            }
            catch (Exception)
            {
                SyncFolderInternal(sourceItemPath, targetItemPath);
            }
        }
    }

    private static string Combine(string basePath, string name)
    {
        basePath = string.IsNullOrWhiteSpace(basePath) ? "/" : basePath.Replace('\\', '/').TrimEnd('/');
        if (basePath == string.Empty)
            basePath = "/";

        return basePath == "/" ? $"/{name}" : $"{basePath}/{name}";
    }
}
