namespace FileManagerPatternsLab5.Models;

public abstract class FileSystemItem
{
    private string _name;

    protected FileSystemItem(string name)
    {
        _name = name;
    }

    public string Name
    {
        get => _name;
        set => _name = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Имя не может быть пустым.")
            : value;
    }

    public Folder? Parent { get; internal set; }

    public virtual void Add(FileSystemItem item) =>
        throw new InvalidOperationException("Нельзя добавить потомка к файлу.");

    public virtual void Remove(FileSystemItem item) =>
        throw new InvalidOperationException("У файла нет потомков.");

    public virtual FileSystemItem? GetChild(int index) =>
        throw new InvalidOperationException("У файла нет потомков.");

    public abstract long GetSize();
    public abstract FileSystemItem DeepCopy();

    public string GetPath()
    {
        return Parent is null ? $"/{Name}" : $"{Parent.GetPath()}/{Name}";
    }
}
