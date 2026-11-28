# Satır · Not Defteri

Satır, başlık ve içerikten oluşan notları bilgisayarda saklayan bir Windows Forms uygulamasıdır. Soldaki listeden bir not seçilir, sağdaki alanda düzenlenir. Kaydedilen notlar sonraki açılışta otomatik yüklenir.

**Ahmed Kannavi** · Öğrenci no. **240541603** · YMH219 Nesne Tabanlı Programlama

## Teknolojiler

C#, .NET 10, Windows Forms, System.IO ve System.Text.Json kullanılır. Harici NuGet paketi gerekmez.

## Kurulum ve çalıştırma

Windows 10/11 x64 üzerinde Git ve [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) kurun. PowerShell'de şu komutları çalıştırın.

```powershell
git clone https://github.com/Ahmetkannavi/YMH219-NotepadApp.git
cd YMH219-NotepadApp
dotnet run --project NotepadApp.csproj -c Release
```

Visual Studio'da .NET masaüstü geliştirme iş yükü ve .NET 10 desteğiyle `NotepadApp.csproj` dosyasını açıp F5'e basabilirsiniz.

## Kullanım

| İşlem | Sonuç |
|---|---|
| Yeni not · Ctrl+N | Boş bir düzenleyici açar. Başlık girildikten sonra not kaydedilebilir. |
| Kaydet · Ctrl+S | Başlığı ve içeriği JSON dosyasına yazar. Yeni notta iki tarih atanır. Düzenlemede son değişiklik tarihi yenilenir. |
| Arama · Ctrl+F | Başlık ve içerikte Türkçe büyük/küçük harf kurallarıyla arar. |
| Yenile | Dosyayı yeniden okur. Kaydedilmemiş değişiklik varsa onay ister. |
| TXT aktar | Düzenleyicide görünen başlığı ve içeriği UTF-8 metin dosyasına yazar. |
| Sil | Onaydan sonra seçili notu defterden ve diskten kaldırır. |

## Dosya düzeni ve sınıflar

Varsayılan defter `%LOCALAPPDATA%\YMH219\Satir\notlar.json` konumundadır. İlk açılışta dosya yoksa boş bir defter açılır. Başka bir defterle çalışmak için uygulamayı `--klasor "D:\Defterler\Ders"` argümanıyla başlatabilirsiniz.

- `Not` kimliği, başlığı, içeriği ve iki tarihi taşır.
- `NoteStore` bir `List<Not>` koleksiyonunu JSON'a dönüştürür. Yazmayı geçici dosyada tamamlar ve ardından asıl dosyayı değiştirir. Aynı defteri iki uygulama örneğinin açmasını önler.
- `NotebookForm` düzenleme, arama, seçim ve onayları yönetir. Liste değişiklikleri, disk kaydı başarılı olduktan sonra uygulanır.

## Ekran görüntüleri

![İki not bulunan defter ve seçili notun metni](docs/ekranlar/01-defter.png)

![İçerikte JSON araması ve başarıyla tamamlanan TXT aktarımı](docs/ekranlar/02-arama-aktarim.png)

## Testler ve sınırlamalar

Gerçek Windows penceresinde oluşturma, düzenleme, tarihler, arama, TXT aktarımı, uygulamayı yeniden açma, dosyadan yenileme ve silme sınandı. Dosya kontrollerini ayrıca çalıştırabilirsiniz.

```powershell
dotnet run --project Kontroller -c Release
```

Kontroller eksik veya bozuk JSON, aynı defterin ikinci kez açılması, dışarıdan değişen dosya, tarihler ve UTF-8 aktarımını kapsar. Bozuk dosyada uygulama yazmayı engeller. Dosyayı düzelttikten sonra **Yenile** düğmesini kullanın.

İçerik düz metin olarak tutulur. Açık taslağı kalıcı hâle getirmek için **Kaydet** gerekir. Silme onayından sonra geri alma özelliği yoktur.
