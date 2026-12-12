namespace Carvixx
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
             // Draw at 100% scale on every screen, so the layout is exactly what the code says.
            Application.SetHighDpiMode(HighDpiMode.DpiUnaware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Loads the saved data (or the seed data on the first run).
            var state = Carvixx.Data.AppState.Data;
            Application.Run(new Carvixx.Forms.MainForm(state));
            Carvixx.Data.AppState.Save();
        }
    }
}