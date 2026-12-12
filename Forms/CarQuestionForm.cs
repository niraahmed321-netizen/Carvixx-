using System.Drawing;
using System.Windows.Forms;
using Carvixx.Data;
using Carvixx.Helpers;

namespace Carvixx.Forms
{
    // First question after sign up or sign in (Part 2): does the customer already know what is wrong?
    // Yes goes straight to Home; No opens the symptom checklist.
    public class CarQuestionForm : Form
    {
        public CarQuestionForm()
        {
            ClientSize = new Size(1264, 800);
            BackColor = Theme.Bg;
            ForeColor = Theme.Ink;
            Font = Theme.F(13);
            FormBorderStyle = FormBorderStyle.None;
            AutoScroll = true;

            BrandPanel.Create(this, "Let's get your", "car sorted.",
                "Tell us if you already know the problem.",
                "If not, a quick check suggests the right services.");

            Card card = new Card { Radius = 18, Left = 702, Top = 150, Width = 460, Height = 420 };
            Controls.Add(card);

            Ui.L(card, "Do you know what's wrong", 0, 40, 24, true, Theme.Ink, 460, 34, ContentAlignment.TopCenter);
            Ui.L(card, "with your car?", 0, 72, 24, true, Theme.Ink, 460, 34, ContentAlignment.TopCenter);
            Ui.L(card, "Yes: go straight to the app.", 0, 124, 13, false, Theme.Muted, 460, 20,
                 ContentAlignment.TopCenter);
            Ui.L(card, "No: we ask ten quick questions and suggest the services.", 0, 148, 13, false, Theme.Muted,
                 460, 20, ContentAlignment.TopCenter);

            Ui.Button(card, "Yes, I know", 32, 210, 396, 50, () =>
            {
                AppState.SuggestedServices.Clear();
                AppState.Shell.ShowHome();
            }, true, 10);

            Ui.Button(card, "No, check my car", 32, 276, 396, 50, () => AppState.Shell.ShowCarCheck(), false, 10);

            Ui.L(card, "You can skip the check at any time.", 0, 350, 12, false, Theme.Muted, 460, 18,
                 ContentAlignment.TopCenter);
        }
    }
}
