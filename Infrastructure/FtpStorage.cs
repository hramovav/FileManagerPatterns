using FileManagerPatternsLab5.Models;

namespace FileManagerPatternsLab5.Infrastructure;

// Несовместимый интерфейс FTP-хранилища.
public class FtpStorage
{
    private readonly Folder _root;

    public FtpStorage(Folder root)
    {
        _root = root;
    }

    public IEnumerable<string> GetNames(string remotePath)
    {
        var folder = PathNavigator.FindByPath(_root, remotePath) as Folder
            ?? throw new DirectoryNotFoundException($"FTP-каталог '{remotePath}' не найден.");

        return folder.Children.Select(x => x.Name);
    }

    public byte[] Download(string remoteFilePath)
    {
        var file = PathNavigator.FindByPath(_root, remoteFilePath) as VirtualFile
            ?? throw new FileNotFoundException($"FTP-файл '{remoteFilePath}' не найден.");

        return file.Read();
    }

    public void Upload(string remoteFilePath, byte[] payload)
    {
        var (parentFolder, itemName) = PathNavigator.SplitParentAndName(_root, remoteFilePath);
        var existing = parentFolder.FindChildByName(itemName);

        if (existing is Folder)
            throw new InvalidOperationException("FTP: путь указывает на папку, а не на файл.");

        if (existing is VirtualFile file)
        {
            file.Write(payload);
            return;
        }

        parentFolder.Add(new VirtualFile(itemName, payload));
    }

    public void DeleteRemote(string remotePath)
    {
        var item = PathNavigator.FindByPath(_root, remotePath)
            ?? throw new FileNotFoundException($"FTP-элемент '{remotePath}' не найден.");

        if (item == _root)
            throw new InvalidOperationException("Нельзя удалить корневой FTP-каталог.");

        item.Parent?.Remove(item);
    }
}
