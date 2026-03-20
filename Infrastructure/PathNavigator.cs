using FileManagerPatternsLab5.Models;

namespace FileManagerPatternsLab5.Infrastructure;

public static class PathNavigator
{
    public static string Normalize(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return "/";

        path = path.Replace('\\', '/').Trim();
        if (!path.StartsWith('/'))
            path = "/" + path;

        return path.TrimEnd('/') == string.Empty ? "/" : path.TrimEnd('/');
    }

    public static FileSystemItem? FindByPath(Folder root, string path)
    {
        path = Normalize(path);
        if (path == "/" || path.Equals("/" + root.Name, StringComparison.OrdinalIgnoreCase))
            return root;

        var parts = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0)
            return root;

        var index = parts[0].Equals(root.Name, StringComparison.OrdinalIgnoreCase) ? 1 : 0;
        FileSystemItem current = root;

        for (var i = index; i < parts.Length; i++)
        {
            if (current is not Folder folder)
                return null;

            var next = folder.FindChildByName(parts[i]);
            if (next is null)
                return null;

            current = next;
        }

        return current;
    }

    public static Folder EnsureFolder(Folder root, string path)
    {
        path = Normalize(path);
        if (path == "/" || path.Equals("/" + root.Name, StringComparison.OrdinalIgnoreCase))
            return root;

        var parts = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var index = parts[0].Equals(root.Name, StringComparison.OrdinalIgnoreCase) ? 1 : 0;
        Folder current = root;

        for (var i = index; i < parts.Length; i++)
        {
            var child = current.FindChildByName(parts[i]);
            if (child is null)
            {
                var newFolder = new Folder(parts[i]);
                current.Add(newFolder);
                current = newFolder;
                continue;
            }

            if (child is not Folder folder)
                throw new InvalidOperationException($"Путь '{path}' содержит файл там, где ожидалась папка.");

            current = folder;
        }

        return current;
    }

    public static (Folder parentFolder, string itemName) SplitParentAndName(Folder root, string path)
    {
        path = Normalize(path);
        var parts = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0)
            throw new InvalidOperationException("Корневой путь нельзя использовать как файл.");

        if (parts.Length == 1 && parts[0].Equals(root.Name, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Нельзя перезаписать корневую папку.");

        var itemName = parts[^1];
        var parentPath = "/" + string.Join('/', parts.Take(parts.Length - 1));

        if (string.IsNullOrWhiteSpace(parentPath) || parentPath == "/")
            return (root, itemName);

        var parentFolder = EnsureFolder(root, parentPath);
        return (parentFolder, itemName);
    }
}
