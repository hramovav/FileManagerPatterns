using FileManagerPatternsLab5.Models;

namespace FileManagerPatternsLab5.Infrastructure;

// Несовместимый интерфейс локальной файловой системы.
public class NtfsFileSystem
{
    private readonly Folder _root;

    public NtfsFileSystem(Folder root)
    {
        _root = root;
    }

    public List<string> GetDirectoryEntries(string path)
    {
        var item = PathNavigator.FindByPath(_root, path) as Folder
            ?? throw new DirectoryNotFoundException($"Каталог '{path}' не найден.");

        return item.Children.Select(x => x.Name).ToList();
    }

    public byte[] LoadFile(string path)
    {
        var file = PathNavigator.FindByPath(_root, path) as VirtualFile
            ?? throw new FileNotFoundException($"Файл '{path}' не найден.");

        return file.Read();
    }

    public void SaveFile(string path, byte[] data)
    {
        var (parentFolder, itemName) = PathNavigator.SplitParentAndName(_root, path);
        var existing = parentFolder.FindChildByName(itemName);

        if (existing is Folder)
            throw new InvalidOperationException("Нельзя записать файл поверх папки.");

        if (existing is VirtualFile file)
        {
            file.Write(data);
            return;
        }

        parentFolder.Add(new VirtualFile(itemName, data));
    }

    public void RemoveEntry(string path)
    {
        var item = PathNavigator.FindByPath(_root, path)
            ?? throw new FileNotFoundException($"Элемент '{path}' не найден.");

        if (item == _root)
            throw new InvalidOperationException("Нельзя удалить корневой каталог.");

        item.Parent?.Remove(item);
    }
}
