using System.Text;
using System.Text.Json;

namespace NotepadApp;

internal sealed class NoteStore : IDisposable
{
    private readonly FileStream lease;
    private readonly string path;
    private byte[]? loadedBytes;
    private bool canWrite;
    public bool Exists => File.Exists(path);
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public NoteStore(string directory)
    {
        Directory.CreateDirectory(directory);
        path = Path.Combine(directory, "notlar.json");
        lease = new FileStream(Path.Combine(directory, "defter.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
    }

    private byte[]? ReadBytes()
    {
        try { return File.ReadAllBytes(path); }
        catch (FileNotFoundException) { return null; }
    }

    public List<Not> Load()
    {
        canWrite = false;
        var bytes = ReadBytes();
        if (bytes == null && loadedBytes != null)
            throw new IOException("Önceden açılan notlar.json bulunamadı. Dosyayı geri getirip yeniden yükleyin.");
        var notes = bytes == null ? new List<Not>() : JsonSerializer.Deserialize<List<Not>>(bytes)
            ?? throw new InvalidDataException("JSON içinde not listesi bekleniyor.");
        var ids = new HashSet<Guid>();
        if (notes.Any(n => n == null || n.Id == Guid.Empty || !ids.Add(n.Id) || string.IsNullOrWhiteSpace(n.Baslik)
            || n.Icerik == null || n.Olusturma == default || n.Duzenleme == default))
            throw new InvalidDataException("Defterde eksik veya yinelenen not alanları var.");
        loadedBytes = bytes;
        canWrite = true;
        return notes;
    }

    public void Save(List<Not> notes)
    {
        if (!canWrite) throw new IOException("Önce defter dosyasını düzeltip Yenile düğmesine basın.");
        var disk = ReadBytes();
        if ((disk == null) != (loadedBytes == null) || (disk != null && !disk.AsSpan().SequenceEqual(loadedBytes)))
            throw new IOException("Defter dosyası dışarıdan değişti. Taslağınızı TXT olarak alıp Yenile düğmesine basın.");
        var bytes = JsonSerializer.SerializeToUtf8Bytes(notes, Options);
        string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var file = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            { file.Write(bytes); file.Flush(true); }
            File.Move(temp, path, true);
            loadedBytes = bytes;
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }

    public static void Export(string destination, string title, string body)
    {
        if (!string.Equals(Path.GetExtension(destination), ".txt", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Dışa aktarma dosyasının uzantısı .txt olmalıdır.");

        File.WriteAllText(destination, title + Environment.NewLine + Environment.NewLine + body, new UTF8Encoding(true));
    }

    public void Dispose() => lease.Dispose();
}
