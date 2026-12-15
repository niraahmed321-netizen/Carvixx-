using System.Drawing;
using System.Windows.Forms;
using Carvixx.Data;
using Carvixx.Helpers;

namespace Carvixx.Forms
{
    // Sign in screen (Part 2). The team's User has no username, so the email is the login name.
    // Accounts are local to this app; the screen also links to the registration form.
    // This is the window the app starts on: it opens the main window only after a login.
    public class LoginForm : Form
    {
        public LoginForm()
        {
            ClientSize = new Size(1264, 800);
            BackColor = Theme.Bg;
            ForeColor = Theme.Ink;
            Font = Theme.F(13);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Text = "Carvixx";
            StartPosition = FormStartPosition.CenterScreen;
            AutoScroll = true;

            BrandPanel.Create(this, "Welcome back to", "Carvixx.",
                "Sign in to book a center, follow your service", "and collect your rewards points.");

            Card card = new Card { Radius = 18, Left = 702, Top = 44, Width = 460, Height = 444 };
            Controls.Add(card);

            Ui.L(card, "Welcome back", 0, 34, 26, true, Theme.Ink, 460, 36, ContentAlignment.TopCenter);
            Ui.L(card, "Sign in with the email you signed up with", 0, 76, 13, false, Theme.Muted, 460, 20,
                 ContentAlignment.TopCenter);

            Ui.L(card, "Email", 32, 120, 12, true);
            TextBox txtEmail = Ui.Field(card, 32, 140, 396, 42, "you@example.com");

            Ui.L(card, "Password", 32, 194, 12, true);
            TextBox txtPass = Ui.Field(card, 32, 214, 396, 42, "Your password", true);

            Label error = Ui.L(card, "", 32, 272, 12, false, Theme.Red, 396, 18);

            void Submit()
            {
                error.Text = "";

                string? message = AppState.Auth.Login(txtEmail.Text, txtPass.Text);

                if (message != null)
                {
                    error.Text = message;
                    return;
                }

                AppState.LeaveGuest();
                Close();                 // signed in: the app opens its main window
            }

            Ui.Button(card, "Login", 32, 300, 396, 44, Submit, true, 10);

            Label toggle = Ui.L(card, "Don't have an account? Sign up", 0, 358, 13, false, Theme.Ink, 460, 20,
                                ContentAlignment.TopCenter);
            Ui.Clickable(toggle, OpenSignUp);

            Label guest = Ui.L(card, "Continue as guest", 0, 392, 13, false, Theme.Muted, 460, 20,
                               ContentAlignment.TopCenter);
            Ui.Clickable(guest, () =>
            {
                AppState.EnterGuest();
                Close();                 // the app opens without an account
            });

            foreach (TextBox box in new[] { txtEmail, txtPass })
                box.KeyDown += (s, e) =>
                {
                    if (e.KeyCode != Keys.Enter) return;

                    e.SuppressKeyPress = true;
                    Submit();
                };

            UiScale.Apply(this);
        }

        // The registration screen opens over this one; it closes itself on success or on "Login",
        // and either way this window closes once somebody is signed in.
        private void OpenSignUp()
        {
            using (SignUpForm signup = new SignUpForm())
                signup.ShowDialog(this);

            if (AppState.IsSignedIn) Close();
        }
    }
}
