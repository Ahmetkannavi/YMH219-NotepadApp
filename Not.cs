namespace NotepadApp;

internal sealed record Not(Guid Id, string Baslik, string Icerik, DateTimeOffset Olusturma, DateTimeOffset Duzenleme)
{
    public override string ToString() => Baslik;

    public static Not FromEditor(Not? original, string title, string body)
    {
        title = title.Trim();
        if (title.Length == 0) throw new InvalidDataException("Notu kaydetmek için bir başlık yazın.");
        var now = DateTimeOffset.Now;
        return new(original?.Id ?? Guid.NewGuid(), title, body, original?.Olusturma ?? now, now);
    }
}
