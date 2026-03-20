using FileManagerPatternsLab5.Models;

namespace FileManagerPatternsLab5.Services;

public static class FileTreeOperations
{
    public static void PrintTree(FileSystemItem item, string indent = "")
    {
        switch (item)
        {
            case VirtualFile file:
                Console.WriteLine($"{indent}- {file.Name} ({file.GetSize()} байт)");
                break;
            case Folder folder:
                Console.WriteLine($"{indent}+ {folder.Name} [{folder.GetSize()} байт]");
                foreach (var child in folder.Children)
                {
                    PrintTree(child, indent + "  ");
                }

                break;
        }
    }

    public static FileSystemItem CopyRecursive(FileSystemItem item) => item.DeepCopy();

    public static void DeleteRecursive(FileSystemItem item)
    {
        if (item is Folder folder)
        {
            foreach (var child in folder.Children.ToList())
            {
                DeleteRecursive(child);
            }
        }

        item.Parent?.Remove(item);
    }
}
