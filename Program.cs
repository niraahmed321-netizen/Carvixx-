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

            // Nothing is signed in until someone logs in: no guest, no remembered session.
            Carvixx.Data.Session.CurrentUser = null;

            // The app starts on the login screen and only opens the main window after a successful
            // login, a sign up, or "Continue as guest". Signing out (or leaving guest mode) closes
            // the main window and comes back here.
            while (true)
            {
                using (Carvixx.Forms.LoginForm login = new Carvixx.Forms.LoginForm())
                    Application.Run(login);

                // nothing chosen (the login window was just closed): nothing to open
                if (!Carvixx.Data.AppState.IsSignedIn && !Carvixx.Data.AppState.IsGuest) break;

                using (Carvixx.Forms.MainForm shell = new Carvixx.Forms.MainForm(state))
                    Application.Run(shell);

                // the window was closed while still signed in (or as a guest): leave the app
                if (Carvixx.Data.AppState.IsSignedIn || Carvixx.Data.AppState.IsGuest) break;

                // signed out, or left guest mode: show the login window again
            }

            Carvixx.Data.AppState.Save();
        }
    }
}
