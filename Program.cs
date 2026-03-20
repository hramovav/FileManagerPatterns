using System.Text;
using FileManagerPatternsLab5.Infrastructure;
using FileManagerPatternsLab5.Infrastructure.Adapters;
using FileManagerPatternsLab5.Models;
using FileManagerPatternsLab5.Services;

namespace FileManagerPatternsLab5;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // Composite: строим дерево локальной файловой системы.
        var localRoot = new Folder("local");
        var docs = new Folder("docs");
        docs.Add(new VirtualFile("report.docx", Encoding.UTF8.GetBytes("Отчёт по лабораторной работе")));
        docs.Add(new VirtualFile("notes.txt", Encoding.UTF8.GetBytes("Текстовые заметки")));

        var images = new Folder("images");
        images.Add(new VirtualFile("diagram.png", new byte[2048]));
        images.Add(new VirtualFile("logo.png", new byte[1024]));

        var backupSource = new Folder("backupSource");
        backupSource.Add(new VirtualFile("db.bak", new byte[4096]));
        backupSource.Add(new VirtualFile("readme.txt", Encoding.UTF8.GetBytes("Архив для копии")));

        localRoot.Add(docs);
        localRoot.Add(images);
        localRoot.Add(backupSource);

        Console.WriteLine("=== Иерархия локальной файловой системы (Composite) ===");
        FileTreeOperations.PrintTree(localRoot);
        Console.WriteLine($"Размер корневой папки: {localRoot.GetSize()} байт");

        var docsCopy = FileTreeOperations.CopyRecursive(docs);
        Console.WriteLine($"\nСоздана копия папки {docs.GetPath()} -> {docsCopy.Name}");
        FileTreeOperations.DeleteRecursive(images);
        Console.WriteLine("Папка images удалена рекурсивно.\n");

        Console.WriteLine("=== Иерархия после удаления папки images ===");
        FileTreeOperations.PrintTree(localRoot);

        // Подготавливаем разные подсистемы.
        var ftpRoot = new Folder("ftp");
        ftpRoot.Add(new Folder("incoming"));

        var cloudRoot = new Folder("cloud");
        cloudRoot.Add(new Folder("sync"));
        cloudRoot.Add(new Folder("backups"));

        var ntfs = new NtfsFileSystem(localRoot);
        var ftp = new FtpStorage(ftpRoot);
        var cloud = new CloudDriveApi(cloudRoot);

        // Adapter: приводим несовместимые интерфейсы к общему виду.
        IFileSystem ntfsAdapter = new NtfsAdapter(ntfs);
        IFileSystem ftpAdapter = new FtpAdapter(ftp);
        IFileSystem cloudAdapter = new CloudAdapter(cloud);

        Console.WriteLine("\n=== Проверка адаптеров ===");
        Console.WriteLine("Содержимое /local/docs через NTFS-адаптер:");
        foreach (var item in ntfsAdapter.ListItems("/local/docs"))
        {
            Console.WriteLine($"  {item}");
        }

        ftpAdapter.WriteFile("/ftp/incoming/upload.txt", Encoding.UTF8.GetBytes("Данные отправлены по FTP"));
        Console.WriteLine($"FTP-файл прочитан: {Encoding.UTF8.GetString(ftpAdapter.ReadFile("/ftp/incoming/upload.txt"))}");

        cloudAdapter.WriteFile("/cloud/sync/start.txt", Encoding.UTF8.GetBytes("Стартовый файл в облаке"));
        Console.WriteLine($"В облаке сейчас: {string.Join(", ", cloudAdapter.ListItems("/cloud/sync"))}");

        // Facade: типовые сценарии.
        Console.WriteLine("\n=== Фасад: синхронизация и резервное копирование ===");
        var syncFacade = new FileManagerFacade(ntfsAdapter, cloudAdapter);
        syncFacade.SyncFolder("/local/docs", "/cloud/sync/docs");

        var backupFacade = new FileManagerFacade(ntfsAdapter, ftpAdapter);
        backupFacade.Backup("/local/backupSource", "/ftp/incoming/backup");

        Console.WriteLine("\n=== Состояние облака после синхронизации ===");
        foreach (var item in cloudAdapter.ListItems("/cloud/sync/docs"))
        {
            Console.WriteLine($"  {item}");
        }

        Console.WriteLine("\n=== Состояние FTP после резервного копирования ===");
        foreach (var item in ftpAdapter.ListItems("/ftp/incoming/backup"))
        {
            Console.WriteLine($"  {item}");
        }

        Console.WriteLine("\nДемонстрация завершена.");
    }
}
