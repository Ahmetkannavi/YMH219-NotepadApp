using System.Globalization;
using System.Text.Json;

namespace NotepadApp;

internal sealed partial class NotebookForm : Form
{
    private readonly NoteStore store;
    private List<Not> notes = [];
    private Not? current;
    private bool syncing;
    private bool dirty => title.Text != (current?.Baslik ?? "") || body.Text != (current?.Icerik ?? "");

    public NotebookForm(NoteStore store)
    {
        this.store = store;
        BuildLayout();
        search.TextChanged += (_, _) => RefreshList();
        list.SelectedIndexChanged += (_, _) =>
        {
            if (syncing || list.SelectedItem is not Not next || next.Id == current?.Id) return;
            if (CanLeave()) Edit(next);
            else RefreshList();
        };
        title.TextChanged += (_, _) => UpdateEditor();
        body.TextChanged += (_, _) => UpdateEditor();
        FormClosing += (_, e) => e.Cancel = !CanLeave();
        Shown += (_, _) => Reload();
    }

    private void Run(Action work)
    {
        try { work(); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
        {
            string message = ex is JsonException ? "JSON okunamadı. notlar.json dosyasını düzeltip Yenile’ye basın." : ex.Message;
            status.Text = message;
            MessageBox.Show(this, message, "Dosya işlemi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void Reload()
    {
        if (!CanLeave()) return;
        Run(() =>
        {
            notes = store.Load();
            var next = notes.FirstOrDefault(n => n.Id == current?.Id) ?? notes.MaxBy(n => n.Duzenleme);
            Edit(next);
            status.Text = store.Exists ? $"{notes.Count} not yüklendi." : "Yeni defter hazır. İlk notunuzu yazabilirsiniz.";
        });
    }

    private bool CanLeave() => !dirty || MessageBox.Show(this,
        "Kaydedilmemiş değişiklikler var. Değişikliklerden vazgeçilsin mi?",
        "Taslağı bırak", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    private void Edit(Not? note)
    {
        syncing = true;
        current = note;
        title.Text = note?.Baslik ?? "";
        body.Text = note?.Icerik ?? "";
        syncing = false;
        RefreshList();
        UpdateEditor();
    }

    private void RefreshList()
    {
        syncing = true;
        list.BeginUpdate();
        try
        {
            var compare = CultureInfo.GetCultureInfo("tr-TR").CompareInfo;
            string query = search.Text.Trim();
            bool Matches(string s) => compare.IndexOf(s, query, CompareOptions.IgnoreCase) >= 0;
            list.Items.Clear();
            foreach (var note in notes.Where(n => Matches(n.Baslik) || Matches(n.Icerik)).OrderByDescending(n => n.Duzenleme))
                list.Items.Add(note);
            list.SelectedItem = current;
            count.Text = query.Length > 0 ? $"{list.Items.Count} sonuç  /  {notes.Count} not" : $"{notes.Count} not";
        }
        finally { list.EndUpdate(); syncing = false; }
    }

    private void UpdateEditor()
    {
        if (syncing) return;
        caption.Text = dirty ? "Kaydedilmemiş taslak" : current == null ? "Yeni not" : "Kaydedildi";
        dates.Text = current == null ? "Tarihler ilk kayıtta oluşur." :
            $"Oluşturma   {current.Olusturma.ToLocalTime():dd.MM.yyyy HH:mm}     ·     Düzenleme   {current.Duzenleme.ToLocalTime():dd.MM.yyyy HH:mm}";
        save.Enabled = dirty;
        delete.Enabled = current != null;
        export.Enabled = title.TextLength + body.TextLength > 0;
    }

    private void NewNote()
    {
        if (!CanLeave()) return;
        Edit(null);
        title.Focus();
        status.Text = "Yeni not için başlık ve içerik yazın.";
    }

    private void SaveNote() => Run(() =>
    {
        var updated = Not.FromEditor(current, title.Text, body.Text);
        var next = notes.Where(n => n.Id != updated.Id).Append(updated).ToList();
        store.Save(next);
        notes = next;
        Edit(updated);
        status.Text = "Not diske kaydedildi.";
    });

    private void DeleteNote()
    {
        if (current == null || MessageBox.Show(this, $"“{current.Baslik}” başlıklı not ve bu notun açık taslağı silinsin mi?",
            "Notu sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        Run(() =>
        {
            var next = notes.Where(n => n.Id != current.Id).ToList();
            store.Save(next);
            notes = next;
            Edit(notes.MaxBy(n => n.Duzenleme));
            status.Text = "Not silindi.";
        });
    }

    private void ExportNote()
    {
        using var dialog = new SaveFileDialog { Filter = "Metin dosyası (*.txt)|*.txt", FileName = "not.txt", DefaultExt = "txt" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        Run(() => { NoteStore.Export(dialog.FileName, title.Text, body.Text); status.Text = $"TXT kaydedildi  ·  {Path.GetFileName(dialog.FileName)}"; });
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Control | Keys.S: if (save.Enabled) SaveNote(); return true;
            case Keys.Control | Keys.N: NewNote(); return true;
            case Keys.Control | Keys.F: search.Focus(); return true;
            default: return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
