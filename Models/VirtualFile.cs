namespace FileManagerPatternsLab5.Models;

public class VirtualFile : FileSystemItem
{
    public VirtualFile(string name, byte[] data) : base(name)
    {
        Data = data ?? Array.Empty<byte>();
    }

    public byte[] Data { get; private set; }

    public override long GetSize() => Data.LongLength;

    public void Write(byte[] data)
    {
        Data = data ?? Array.Empty<byte>();
    }

    public byte[] Read() => Data.ToArray();

    public override FileSystemItem DeepCopy() => new VirtualFile(Name, Read());
}
