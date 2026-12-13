using Carvixx.Data;
using Carvixx.Helpers;

namespace Carvixx.Forms
{
    // Opens the Member 2 and Member 4 screens inside the main window.
    public partial class MainForm
    {
        public void ShowLoginForm()
        {
            ShowPage(new LoginForm());
        }

        public void ShowSignUpForm()
        {
            ShowPage(new SignUpForm());
        }

        public void AfterSignIn()
        {
            RefreshUser();
            AppState.SuggestedServices.Clear();
            ShowPage(new CarQuestionForm());
        }

        public void ShowCarCheck()
        {
            ShowPage(new CarCheckForm());
        }

        private RBtn? garageButton;

        private void AddGarageButton()
        {
            garageButton = new RBtn { Text = "My Garage" };
            garageButton.SetBounds(header.Width - 316, 11, 130, 40);
            garageButton.Click += (s, e) => ShowGarage();
            header.Controls.Add(garageButton);
            garageButton.BringToFront();
        }

        public void ShowGarage()
        {
            if (!AppState.IsSignedIn)
            {
                ShowLoginForm();
                return;
            }

            ShowPage(new GarageForm());
            activeTab = -1;
            ShowActiveTab();
        }

        // Tracking (tab 3) and Rewards (tab 4)
        public void ShowMemberPage(int tab)
        {
            if (!AppState.IsSignedIn)
            {
                ShowLoginForm();
                return;
            }

            ShowPage(tab == 3 ? new TrackingForm() : (Form)new RewardsForm());
            activeTab = tab;
            ShowActiveTab();
        }

        public void ShowBookings()
        {
            if (!AppState.IsSignedIn)
            {
                ShowLoginForm();
                return;
            }

            ShowPage(new MyBookingsForm());
            activeTab = 2;
            ShowActiveTab();
        }
    }
}
