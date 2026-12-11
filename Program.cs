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
            var state = Carvixx.Data.SeedData.Create();
            Application.Run(new Carvixx.Forms.MainForm(state));
        }
    }
}