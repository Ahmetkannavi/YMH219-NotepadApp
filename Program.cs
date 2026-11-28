namespace NotepadApp;

internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        try
        {
            string folder = args is ["--klasor", var path] ? Path.GetFullPath(path) :
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YMH219", "Satir");
            using var store = new NoteStore(folder);
            Application.Run(new NotebookForm(store));
        }
        catch (Exception ex)
        {
            MessageBox.Show("Defter açılamadı. Klasör iznini kontrol edin veya diğer açık defter penceresini kapatın.\n\n" + ex.Message, "Satır");
        }
    }
}
