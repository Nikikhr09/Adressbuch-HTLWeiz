namespace AdressbuchHTL
{
    internal static class Program
    {
        // Startet das Programm und öffnet das Hauptfenster
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}
