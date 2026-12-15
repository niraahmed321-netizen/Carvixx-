using System.Collections.Generic;
using Carvixx.Forms;
using Carvixx.Helpers;
using Carvixx.Managers;
using Carvixx.Models;

namespace Carvixx.Data
{
    // The one place every screen reads the shared data from: the team's ApplicationState, the
    // managers built on top of it, the signed-in user and the vehicle chosen for the next booking.
    // One instance of each manager exists for the whole run, so all screens see the same records.
    public static class AppState
    {
        private static readonly StoreData saved = Store.Load();

        // The team's ApplicationState, plus the service catalog the car check needs.
        public static ApplicationState Data { get; } = Prepared(saved.State);

        public static List<Payment> Payments { get; } = saved.Payments;

        public static List<RewardEntry> Rewards { get; } = saved.Rewards;

        public static AuthManager Auth { get; } = new AuthManager(Data.Users);

        public static VehicleManager Vehicles { get; } = new VehicleManager(Data.Vehicles);

        public static DiagnosisManager Diagnosis { get; } = new DiagnosisManager();

        public static ServiceCenterManager Centers { get; } = new ServiceCenterManager(Data);

        public static BookingManager Bookings { get; } = new BookingManager(Data);
        public static TrackingManager Tracking { get; } = new TrackingManager();
        public static PaymentManager Payment { get; } = new PaymentManager();
        public static ReviewManager Review { get; } = new ReviewManager();
        public static RewardManager Reward { get; } = new RewardManager();





        // The main window, so any screen can ask it to open another screen.
        public static MainForm Shell { get; set; } = null!;

        // Vehicle chosen on Home, used to pre-fill the booking.
        public static Vehicle? CurrentVehicle { get; set; }

        // Services ticked on the car check, pre-selected on the booking page.
        public static List<string> SuggestedServices { get; } = new List<string>();

        public static User? CurrentUser
        {
            get { return Session.CurrentUser; }
        }

        public static bool IsSignedIn
        {
            get { return Session.CurrentUser != null; }
        }

        // Guest mode: the app is open without an account. Only the pages that show the user's own
        // data (bookings, garage, tracking, rewards, profile) are closed to a guest.
        public static bool IsGuest
        {
            get { return Session.CurrentUser == null && Session.Guest; }
        }

        public static void EnterGuest()
        {
            Session.CurrentUser = null;
            Session.Guest = true;
        }

        // called once a guest signs in or signs up
        public static void LeaveGuest()
        {
            Session.Guest = false;
        }

        public static int CurrentUserId
        {
            get { return Session.CurrentUser == null ? 0 : Session.CurrentUser.Id; }
        }

        public static string CurrentName
        {
            get { return Session.CurrentUser == null ? "" : Session.CurrentUser.Name; }
        }

        public static void Save()
        {
            Store.Save(new StoreData { State = Data, Payments = Payments, Rewards = Rewards });
        }

        public static void SignOut()
        {
            Session.CurrentUser = null;
            Session.Guest = false;
            CurrentVehicle = null;
            SuggestedServices.Clear();
            Save();
        }

        // ---------- lookups by int Id ----------
        public static User? FindUser(int id)
        {
            foreach (User user in Data.Users)
                if (user.Id == id)
                    return user;

            return null;
        }

        public static Vehicle? FindVehicle(int id)
        {
            foreach (Vehicle vehicle in Data.Vehicles)
                if (vehicle.Id == id)
                    return vehicle;

            return null;
        }

        public static ServiceCenter? FindCenter(int id)
        {
            foreach (ServiceCenter center in Data.ServiceCenters)
                if (center.Id == id)
                    return center;

            return null;
        }

        public static Service? FindService(int id)
        {
            foreach (Service service in Data.Services)
                if (service.Id == id)
                    return service;

            return null;
        }

        public static string CenterName(int centerId)
        {
            ServiceCenter? center = FindCenter(centerId);
            return center == null ? "-" : center.Name;
        }

        public static string UserName(int userId)
        {
            User? user = FindUser(userId);
            return user == null ? "-" : user.Name;
        }

        private static ApplicationState Prepared(ApplicationState state)
        {
            ServiceCatalog.Ensure(state);
            return state;
        }
    }
}
