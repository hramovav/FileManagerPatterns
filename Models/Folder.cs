namespace FileManagerPatternsLab5.Models;

public class Folder : FileSystemItem
{
    private readonly List<FileSystemItem> _children = new();

    public Folder(string name) : base(name)
    {
    }

    public IReadOnlyList<FileSystemItem> Children => _children;

    public override void Add(FileSystemItem item)
    {
        if (item is null)
            throw new ArgumentNullException(nameof(item));

        item.Parent?.Remove(item);
        item.Parent = this;
        _children.Add(item);
    }

    public override void Remove(FileSystemItem item)
    {
        if (_children.Remove(item))
        {
            item.Parent = null;
        }
    }

    public override FileSystemItem? GetChild(int index) =>
        index >= 0 && index < _children.Count ? _children[index] : null;

    public FileSystemItem? FindChildByName(string name) =>
        _children.FirstOrDefault(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    public override long GetSize() => _children.Sum(child => child.GetSize());

    public override FileSystemItem DeepCopy()
    {
        var copy = new Folder(Name);
        foreach (var child in _children)
        {
            copy.Add(child.DeepCopy());
        }

        return copy;
    }
}
