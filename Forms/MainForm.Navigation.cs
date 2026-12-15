using Carvixx.Data;
using Carvixx.Helpers;

namespace Carvixx.Forms
{
    // Opens the Member 2 and Member 4 screens inside the main window.
    public partial class MainForm
    {
        // The main window only exists while somebody is signed in. Asking for the login screen
        // means signing out and closing this window; the app then shows the login window again.
        public void ShowLoginForm()
        {
            AppState.SignOut();
            Close();
        }

        public void ShowSignUpForm()
        {
            AppState.SignOut();
            Close();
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

        // A guest asked for a page that shows their own data: offer the login window instead.
        private void ShowAccountRequired(int tab, string title, string message, Action afterSignIn)
        {
            ShowPage(new SignInRequiredForm(title, message, () => SignInThen(afterSignIn), LeaveGuestMode));
            activeTab = tab;
            ShowActiveTab();
        }

        // The login window opens on top of the app; once somebody is signed in we go on to the page
        // they asked for. Closing it without signing in leaves the guest where they were.
        private void SignInThen(Action afterSignIn)
        {
            using (LoginForm login = new LoginForm())
                login.ShowDialog(this);

            if (!AppState.IsSignedIn) return;

            AppState.LeaveGuest();
            RefreshUser();
            afterSignIn();
        }

        // leaves guest mode: the app closes and the login window opens again
        private void LeaveGuestMode()
        {
            AppState.SignOut();
            Close();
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
                ShowAccountRequired(-1, "MY GARAGE",
                    "The vehicles in My Garage are saved to your account, so it needs one. "
                    + "Sign in and the garage opens right after.", ShowGarage);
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
                string title = tab == 3 ? "TRACKING" : "REWARDS";
                string message = tab == 3
                    ? "Tracking follows the bookings on your own account, so it needs one. "
                      + "Sign in and tracking opens right after."
                    : "Rewards points are earned on your own bookings, so Rewards needs an account. "
                      + "Sign in and it opens right after.";

                ShowAccountRequired(tab, title, message, () => ShowMemberPage(tab));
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
                ShowAccountRequired(2, "MY BOOKINGS",
                    "My Bookings shows the bookings on your own account, so it needs one. "
                    + "Sign in and it opens right after.", ShowBookings);
                return;
            }

            ShowPage(new MyBookingsForm());
            activeTab = 2;
            ShowActiveTab();
        }
    }
}
