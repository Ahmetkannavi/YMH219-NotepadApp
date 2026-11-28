namespace NotepadApp;

internal sealed partial class NotebookForm
{
    private static readonly Color Wine = Color.FromArgb(102, 47, 54);
    private static readonly Color Ink = Color.FromArgb(54, 41, 38);
    private static readonly Color Linen = Color.FromArgb(246, 240, 228);
    private readonly TextBox search = new() { PlaceholderText = "Başlık veya içerik ara", AccessibleName = "Arama" };
    private readonly TextBox title = new() { PlaceholderText = "Not başlığı", AccessibleName = "Başlık", MaxLength = 200 };
    private readonly RichTextBox body = new() { AccessibleName = "İçerik", DetectUrls = false, BorderStyle = BorderStyle.None, Font = new Font("Georgia", 13), MaxLength = int.MaxValue };
    private readonly ListBox list = new() { AccessibleName = "Notlar", BorderStyle = BorderStyle.None, IntegralHeight = false, DrawMode = DrawMode.OwnerDrawFixed };
    private readonly Label count = Label("", 10), caption = Label("", 13, true), dates = Label("", 9), status = Label("", 10);
    private readonly Button save = new(), delete = new(), export = new();

    private static Label Label(string s, int size, bool bold = false) => new()
    {
        Text = s, ForeColor = Ink, Dock = DockStyle.Fill, Margin = Padding.Empty, AutoEllipsis = true,
        Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular), TextAlign = ContentAlignment.MiddleLeft
    };

    private static TableLayoutPanel Rows(params int[] heights)
    {
        var p = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = heights.Length, Margin = Padding.Empty };
        p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (var h in heights) p.RowStyles.Add(new RowStyle(h < 0 ? SizeType.Percent : SizeType.Absolute, Math.Abs(h)));
        return p;
    }

    private static Button ActionButton(Button button, string text, Action action, bool primary = false)
    {
        button.Text = text;
        button.AutoSize = true;
        button.MinimumSize = new Size(84, 35);
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = primary ? Wine : Linen;
        button.ForeColor = primary ? Color.White : Ink;
        button.EnabledChanged += (_, _) => button.BackColor = button.Enabled && primary ? Wine : Linen;
        button.Margin = new Padding(0, 3, 8, 0);
        button.Click += (_, _) => action();
        return button;
    }

    private static FlowLayoutPanel Bar(params Control[] controls)
    {
        var bar = new FlowLayoutPanel { Dock = DockStyle.Fill, Margin = Padding.Empty, WrapContents = false };
        bar.Controls.AddRange(controls);
        return bar;
    }

    private void BuildLayout()
    {
        Text = "Satır • Not Defteri";
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
        ClientSize = new Size(940, 585);
        MinimumSize = new Size(790, 490);
        BackColor = Linen;
        Padding = new Padding(16);
        var root = Rows(72, -100, 32);
        Controls.Add(root);
        var band = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(12, 5, 12, 5), BackColor = Wine, Margin = Padding.Empty };
        band.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        band.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 66));
        band.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        using var stream = typeof(NotebookForm).Assembly.GetManifestResourceStream("NotepadApp.Assets.mark.png")!;
        using var source = new Bitmap(stream);
        band.Controls.Add(new PictureBox { Image = new Bitmap(source), Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom }, 0, 0);
        var wordmark = Label("Satır  /  Not Defteri", 23);
        wordmark.Font = new Font("Georgia", 22);
        wordmark.ForeColor = Linen;
        band.Controls.Add(wordmark, 1, 0);
        root.Controls.Add(band, 0, 0);
        var columns = new TableLayoutPanel { Dock = DockStyle.Fill, Margin = Padding.Empty, ColumnCount = 2, Padding = new Padding(0, 12, 0, 0) };
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
        columns.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.Controls.Add(columns, 0, 1);
        var side = Rows(36, 35, 26, -100, 44);
        side.Padding = new Padding(10, 0, 14, 0);
        side.Controls.Add(Label("Notlarım", 16, true), 0, 0);
        search.Dock = DockStyle.Top;
        side.Controls.Add(search, 0, 1);
        side.Controls.Add(count, 0, 2);
        list.BackColor = Linen;
        list.Dock = DockStyle.Fill;
        list.ItemHeight = 52;
        list.DrawItem += DrawNote;
        side.Controls.Add(list, 0, 3);
        side.Controls.Add(Bar(ActionButton(new(), "Yeni not", NewNote, true), ActionButton(new(), "Yenile", Reload)), 0, 4);
        columns.Controls.Add(side, 0, 0);
        var page = Rows(36, 23, 42, 26, -100, 30, 44);
        page.Padding = new Padding(18, 4, 18, 4);
        page.BackColor = Color.White;
        page.Controls.Add(caption, 0, 0);
        page.Controls.Add(Label("Başlık", 10), 0, 1);
        title.Dock = DockStyle.Top;
        title.Font = new Font("Georgia", 15);
        page.Controls.Add(title, 0, 2);
        page.Controls.Add(Label("İçerik", 10), 0, 3);
        body.Dock = DockStyle.Fill;
        page.Controls.Add(body, 0, 4);
        page.Controls.Add(dates, 0, 5);
        page.Controls.Add(Bar(ActionButton(save, "Kaydet", SaveNote, true), ActionButton(export, "TXT aktar…", ExportNote), ActionButton(delete, "Sil", DeleteNote)), 0, 6);
        columns.Controls.Add(page, 1, 0);
        root.Controls.Add(status, 0, 2);
        UpdateEditor();
    }

    private void DrawNote(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= list.Items.Count) return;
        var note = (Not)list.Items[e.Index];
        bool selected = e.State.HasFlag(DrawItemState.Selected);
        using var fill = new SolidBrush(selected ? Wine : Linen);
        e.Graphics.FillRectangle(fill, e.Bounds);
        var color = selected ? Color.White : Ink;
        var area = Rectangle.Inflate(e.Bounds, -8, -2);
        area.Height /= 2;
        var flags = TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix;
        TextRenderer.DrawText(e.Graphics, note.Baslik, list.Font, area, color, flags);
        area.Offset(0, area.Height);
        TextRenderer.DrawText(e.Graphics, note.Duzenleme.ToLocalTime().ToString("dd.MM.yyyy · HH:mm"), dates.Font, area, color, flags);
        e.DrawFocusRectangle();
    }
}
