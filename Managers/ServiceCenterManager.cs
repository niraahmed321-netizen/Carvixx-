using Carvixx.Data;
using Carvixx.Enums;
using Carvixx.Models;

namespace Carvixx.Managers
{
    // Result of adding up the services the user ticked on the center page.
    public class ServiceTotals
    {
        public int Count { get; set; }
        public int Minutes { get; set; }
        public double Price { get; set; }
        public ServiceImportance? Importance { get; set; }   // the highest importance among the services
    }

    // Member 3: everything the Service Centers / Center Details screens need from the data.
    public class ServiceCenterManager
    {
        public const string AllText = "All";

        private readonly ApplicationState state;

        public ServiceCenterManager(ApplicationState state)
        {
            this.state = state;
        }

        // ---------------------------------------------------------------- centers
        public List<ServiceCenter> GetAll()
        {
            return state.ServiceCenters.ToList();
        }

        public ServiceCenter? GetById(int id)
        {
            foreach (ServiceCenter c in state.ServiceCenters)
                if (c.Id == id) return c;
            return null;
        }

        public List<string> GetGovernorates()
        {
            return state.ServiceCenters.Select(c => c.Governorate)
                .Where(g => !string.IsNullOrWhiteSpace(g)).Distinct().OrderBy(g => g).ToList();
        }

        public List<string> GetBrands()
        {
            return state.ServiceCenters.SelectMany(c => c.Brands)
                .Distinct().OrderBy(b => b).ToList();
        }

        // Areas of one governorate (or of all of them when governorate is null / "All").
        public List<string> GetAreas(string? governorate)
        {
            return state.ServiceCenters
                .Where(c => IsAll(governorate) || Same(c.Governorate, governorate!))
                .Select(c => c.Area).Where(a => !string.IsNullOrWhiteSpace(a))
                .Distinct().OrderBy(a => a).ToList();
        }

        // Any filter that is null, empty or "All" is ignored.
        // text = optional search words (center name, area, brand or a service name).
        public List<ServiceCenter> Filter(string? governorate, string? brand, string? area, string? text = null)
        {
            List<ServiceCenter> result = new List<ServiceCenter>();
            foreach (ServiceCenter c in state.ServiceCenters)
            {
                if (!IsAll(governorate) && !Same(c.Governorate, governorate!)) continue;
                if (!IsAll(brand) && !c.Brands.Any(b => Same(b, brand!))) continue;
                if (!IsAll(area) && !Same(c.Area, area!)) continue;
                if (!string.IsNullOrWhiteSpace(text) && !MatchesText(c, text.Trim())) continue;
                result.Add(c);
            }
            return result;
        }

        private bool MatchesText(ServiceCenter c, string text)
        {
            if (Has(c.Name, text) || Has(c.Area, text) || Has(c.Governorate, text)) return true;
            if (c.Brands.Any(b => Has(b, text))) return true;
            return GetServices(c.Id).Any(s => Has(s.Name, text));
        }

        // ---------------------------------------------------------------- services
        public List<Service> GetServices(int centerId)
        {
            return state.Services.Where(s => s.ServiceCenterId == centerId).OrderBy(s => s.Id).ToList();
        }

        // ---------------------------------------------------------------- totals
        public ServiceTotals CalculateTotals(IEnumerable<Service> services)
        {
            ServiceTotals t = new ServiceTotals();
            foreach (Service s in services)
            {
                t.Count++;
                t.Minutes += s.Duration;
                t.Price += s.Price;
                if (t.Importance == null || s.Importance > t.Importance) t.Importance = s.Importance;
            }
            return t;
        }

        // Extra fee on top of the services price. Member 4 / Member 5 can reuse this
        // (the preview shows "Priority fee (High +10%)").
        public static double PriorityFeePercent(ServicePriority priority)
        {
            switch (priority)
            {
                case ServicePriority.High: return 10;
                case ServicePriority.Emergency: return 25;
                default: return 0;
            }
        }

        // ---------------------------------------------------------------- vehicle
        // The car used for the booking: the first vehicle of the user.
        // When Member 2 adds a "selected vehicle" to Session, return it here instead.
        public Vehicle? GetVehicleForBooking(User user)
        {
            // the vehicle chosen in My Garage comes first
            Vehicle? chosen = Carvixx.Data.AppState.CurrentVehicle;
            if (chosen != null && chosen.UserId == user.Id) return chosen;

            foreach (Vehicle v in state.Vehicles)
                if (v.UserId == user.Id) return v;
            return null;
        }

        // ---------------------------------------------------------------- text helpers (used by the forms too)
        public static string FormatDuration(int minutes)
        {
            if (minutes < 60) return minutes + " min";
            int h = minutes / 60, m = minutes % 60;
            return m == 0 ? h + " h" : h + " h " + m.ToString("00") + " min";
        }

        public static string FormatMoney(double amount)
        {
            return "EGP " + amount.ToString("N2", System.Globalization.CultureInfo.InvariantCulture);
        }

        public static string FormatMoneyShort(double amount)
        {
            return "EGP " + amount.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
        }

        private static bool IsAll(string? s) { return string.IsNullOrWhiteSpace(s) || s == AllText; }
        private static bool Same(string a, string b) { return string.Equals(a, b, StringComparison.OrdinalIgnoreCase); }
        private static bool Has(string a, string b) { return a != null && a.IndexOf(b, StringComparison.OrdinalIgnoreCase) >= 0; }
    }
}
