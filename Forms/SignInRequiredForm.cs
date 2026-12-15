using System;
using System.Drawing;
using System.Windows.Forms;
using Carvixx.Helpers;

namespace Carvixx.Forms
{
    // Shown in guest mode instead of a page that reads the signed-in user's own data.
    // "Sign in" opens the login window on top of the app and then goes on to that page;
    // "Back to login" leaves guest mode and hands back to the login window.
    public class SignInRequiredForm : Form
    {
        public SignInRequiredForm(string title, string message, Action signIn, Action leaveGuest)
        {
            ClientSize = new Size(1264, 800);
            BackColor = Theme.Bg;
            ForeColor = Theme.Ink;
            Font = Theme.F(13);
            FormBorderStyle = FormBorderStyle.None;
            AutoScroll = true;

            Ui.L(this, title, 24, 28, 34, true, Theme.Ink);
            Ui.L(this, "This page needs an account.", 24, 88, 14, false, Theme.Muted);

            Card card = new Card { Radius = 18, Left = 24, Top = 124, Width = 620, Height = 216 };
            Controls.Add(card);

            Ui.L(card, "You are browsing as a guest", 28, 26, 20, true, Theme.Ink, 564, 28);
            Ui.L(card, message, 28, 64, 13, false, Theme.Muted, 564, 56);

            Ui.Button(card, "Sign in", 28, 140, 180, 44, signIn, true, 10);
            Ui.Button(card, "Back to login", 220, 140, 180, 44, leaveGuest, false, 10);

            AutoScrollMinSize = new Size(0, 400);
        }
    }
}
