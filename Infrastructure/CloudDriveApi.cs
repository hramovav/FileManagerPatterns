using FileManagerPatternsLab5.Models;

namespace FileManagerPatternsLab5.Infrastructure;

// Имитация облачного API.
public class CloudDriveApi
{
    private readonly Folder _root;

    public CloudDriveApi(Folder root)
    {
        _root = root;
    }

    public IReadOnlyCollection<string> Children(string cloudPath)
    {
        var folder = PathNavigator.FindByPath(_root, cloudPath) as Folder
            ?? throw new DirectoryNotFoundException($"Облачная папка '{cloudPath}' не найдена.");

        return folder.Children.Select(x => x.Name).ToArray();
    }

    public byte[] GetObject(string objectPath)
    {
        var file = PathNavigator.FindByPath(_root, objectPath) as VirtualFile
            ?? throw new FileNotFoundException($"Облачный файл '{objectPath}' не найден.");

        return file.Read();
    }

    public void PutObject(string objectPath, byte[] content)
    {
        var (parentFolder, itemName) = PathNavigator.SplitParentAndName(_root, objectPath);
        var existing = parentFolder.FindChildByName(itemName);

        if (existing is Folder)
            throw new InvalidOperationException("Облачный путь указывает на папку.");

        if (existing is VirtualFile file)
        {
            file.Write(content);
            return;
        }

        parentFolder.Add(new VirtualFile(itemName, content));
    }

    public void RemoveObject(string objectPath)
    {
        var item = PathNavigator.FindByPath(_root, objectPath)
            ?? throw new FileNotFoundException($"Облачный объект '{objectPath}' не найден.");

        if (item == _root)
            throw new InvalidOperationException("Нельзя удалить корневую папку облака.");

        item.Parent?.Remove(item);
    }
}
