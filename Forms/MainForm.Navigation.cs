using Carvixx.Data;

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
