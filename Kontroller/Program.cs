using NotepadApp;

var folder = Directory.CreateTempSubdirectory("satir-kontrol-");
try
{
    string json = Path.Combine(folder.FullName, "notlar.json");
    using var store = new NoteStore(folder.FullName);
    Check(store.Load().Count == 0, "İlk açılış");
    var original = Not.FromEditor(null, "Çalışma", "Birinci satır\nİkinci satır");
    store.Save([original]);
    Check(store.Load().Single() == original, "JSON gidiş dönüşü");
    var revised = Not.FromEditor(original, "Son başlık", "Yeni içerik");
    Check(revised.Id == original.Id && revised.Olusturma == original.Olusturma, "Kimlik ve oluşturma tarihi");
    string txt = Path.Combine(folder.FullName, "not.TXT");
    NoteStore.Export(txt, revised.Baslik, revised.Icerik);
    Check(File.ReadAllText(txt) == revised.Baslik + Environment.NewLine + Environment.NewLine + revised.Icerik, "TXT");
    Reject<InvalidDataException>(() => NoteStore.Export(json, revised.Baslik, revised.Icerik));
    Check(store.Load().Single() == original, "TXT aktarımında defter dosyasının korunması");
    Reject<IOException>(() => { using var other = new NoteStore(folder.FullName); });
    File.Delete(json);
    Reject<IOException>(() => store.Load());
    const string damaged = "{ bozuk";
    File.WriteAllText(json, damaged);
    Reject<System.Text.Json.JsonException>(() => store.Load());
    Reject<IOException>(() => store.Save([]));
    Check(File.ReadAllText(json) == damaged, "Bozuk dosyanın korunması");
    File.WriteAllText(json, "[]");
    Check(store.Load().Count == 0, "Düzeltilen dosyanın yüklenmesi");
    File.WriteAllText(json, "[ ]");
    Reject<IOException>(() => store.Save([original]));
    Check(File.ReadAllText(json) == "[ ]", "Harici değişikliğin korunması");
}
finally { folder.Delete(true); }

static void Check(bool value, string test)
{
    if (!value) throw new Exception(test);
    Console.WriteLine("Geçti · " + test);
}

static void Reject<T>(Action action) where T : Exception
{
    try { action(); }
    catch (T) { return; }
    throw new Exception(typeof(T).Name + " bekleniyordu.");
}
