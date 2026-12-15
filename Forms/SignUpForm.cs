using System.Drawing;
using System.Windows.Forms;
using Carvixx.Data;
using Carvixx.Helpers;

namespace Carvixx.Forms
{
    // Registration screen (Part 2). The required fields, the duplicate email check and the password
    // check all live in AuthManager; this form only collects the values and shows what comes back.
    public class SignUpForm : Form
    {
        public SignUpForm()
        {
            ClientSize = new Size(1264, 800);
            BackColor = Theme.Bg;
            ForeColor = Theme.Ink;
            Font = Theme.F(13);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Text = "Carvixx - Sign up";
            StartPosition = FormStartPosition.CenterParent;
            AutoScroll = true;

            BrandPanel.Create(this, "Book your car", "service online.",
                "Create an account to book vetted centers,", "track your bookings and earn rewards.");

            Card card = new Card { Radius = 18, Left = 702, Top = 44, Width = 460, Height = 640 };
            Controls.Add(card);

            Ui.L(card, "Create your account", 0, 30, 26, true, Theme.Ink, 460, 36, ContentAlignment.TopCenter);
            Ui.L(card, "Sign up to book service and earn rewards", 0, 70, 13, false, Theme.Muted, 460, 20,
                 ContentAlignment.TopCenter);

            int y = 112;

            Ui.L(card, "Full name", 32, y, 12, true);
            TextBox txtName = Ui.Field(card, 32, y + 20, 396, 42, "Your full name");
            y += 74;

            Ui.L(card, "Email", 32, y, 12, true);
            TextBox txtEmail = Ui.Field(card, 32, y + 20, 396, 42, "you@example.com");
            y += 74;

            Ui.L(card, "Phone", 32, y, 12, true);
            TextBox txtPhone = Ui.Field(card, 32, y + 20, 396, 42, "01XXXXXXXXX");
            y += 74;

            Ui.L(card, "Password", 32, y, 12, true);
            TextBox txtPass = Ui.Field(card, 32, y + 20, 396, 42, "At least 6 characters", true);
            y += 74;

            Ui.L(card, "Confirm password", 32, y, 12, true);
            TextBox txtConfirm = Ui.Field(card, 32, y + 20, 396, 42, "Type it again", true);

            Label error = Ui.L(card, "", 32, 494, 12, false, Theme.Red, 396, 18);

            void Submit()
            {
                error.Text = "";

                string? message = AppState.Auth.Register(txtName.Text, txtEmail.Text, txtPhone.Text,
                                                        txtPass.Text, txtConfirm.Text);

                if (message != null)
                {
                    error.Text = message;
                    return;
                }

                AppState.LeaveGuest();
                Close();                 // signed up: the app opens its main window
            }

            Ui.Button(card, "Create account", 32, 522, 396, 44, Submit, true, 10);

            Label toggle = Ui.L(card, "Already have an account? Login", 0, 588, 13, false, Theme.Ink, 460, 20,
                                ContentAlignment.TopCenter);
            Ui.Clickable(toggle, Close);      // back to the login screen

            foreach (TextBox box in new[] { txtName, txtEmail, txtPhone, txtPass, txtConfirm })
                box.KeyDown += (s, e) =>
                {
                    if (e.KeyCode != Keys.Enter) return;

                    e.SuppressKeyPress = true;
                    Submit();
                };

            UiScale.Apply(this);
        }
    }
}
