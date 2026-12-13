using System.Collections.Generic;
using Carvixx.Data;
using Carvixx.Models;

namespace Carvixx.Helpers
{
    // The service catalog the car check and the service center pages work from.
    // The team's seed data already ships a few services; every other name here is added once at
    // start up, so a suggested service always exists in ApplicationState.Services and a booking
    // can point at it with a real int Id. No existing repo file is touched.
    public static class ServiceCatalog
    {
        private static readonly (string Name, string Category, int Minutes, double Price)[] Rows =
        {
            ("Mechanical Repair",               "Core Mechanical & Repair",  180, 1800),
            ("Transmission Repair",             "Core Mechanical & Repair",  300, 4500),
            ("Suspension Repair",               "Core Mechanical & Repair",  150, 1400),
            ("Brake Services",                  "Core Mechanical & Repair",   90,  950),
            ("Exhaust System Repair",           "Core Mechanical & Repair",   90,  900),
            ("CV Joints (Koblan) Repair",       "Core Mechanical & Repair",  120, 1200),

            ("Electrical Repair",               "Electrical & Diagnostics",  120,  700),
            ("Computer Diagnostics (OBD Scan)", "Electrical & Diagnostics",   30,  250),

            ("Routine Maintenance",             "Maintenance Services",       90,  900),
            ("Preventive Maintenance",          "Maintenance Services",      120, 1100),
            ("Quick Service",                   "Maintenance Services",       30,  350),

            ("AC Recharge",                     "Cooling & AC Services",      45,  600),
            ("AC Repair",                       "Cooling & AC Services",     120, 1200),
            ("Radiator Repair",                 "Cooling & AC Services",     120, 1000),
            ("Cooling System Service",          "Cooling & AC Services",      60,  550),

            ("Tires Services",                  "Tires & Wheels",             60,  800),
            ("Wheel Alignment & Balancing",     "Tires & Wheels",             45,  600),

            ("Body Repair (Denting)",           "Body & Exterior",           240, 3500),
            ("Paint (Doko)",                    "Body & Exterior",           300, 5000),

            ("Batteries Services",              "Batteries & Accessories",    30,  550),
            ("Car Accessories & Sound Systems", "Batteries & Accessories",    90, 1500),

            ("Car Wash & Detailing",            "Car Care & Enhancement",    120,  700),
            ("Car Polishing",                   "Car Care & Enhancement",    180, 1200),
            ("Car Upholstery (Interior)",       "Car Care & Enhancement",    240, 2500),

            ("Vehicle Inspection",              "Inspection Services",        45,  300),
            ("Pre-Purchase Inspection",         "Inspection Services",        60,  700)
        };

        public static readonly string[] Categories =
        {
            "Core Mechanical & Repair",
            "Electrical & Diagnostics",
            "Maintenance Services",
            "Cooling & AC Services",
            "Tires & Wheels",
            "Body & Exterior",
            "Batteries & Accessories",
            "Car Care & Enhancement",
            "Inspection Services"
        };

        // Adds the catalog to the state once. Names that already exist are left alone.
        public static void Ensure(ApplicationState state)
        {
            if (state.ServiceCenters.Count == 0) return;

            for (int i = 0; i < Rows.Length; i++)
            {
                (string Name, string Category, int Minutes, double Price) row = Rows[i];

                if (Find(state, row.Name) != null) continue;

                state.Services.Add(new Service
                {
                    Id = IdGenerator.GenerateId(state.Services, s => s.Id),
                    Name = row.Name,
                    Description = row.Category,
                    Price = row.Price,
                    Duration = row.Minutes,
                    ServiceCenterId = state.ServiceCenters[i % state.ServiceCenters.Count].Id
                });
            }
        }

        public static string CategoryOf(string name)
        {
            foreach (var row in Rows)
                if (string.Equals(row.Name, name, StringComparison.OrdinalIgnoreCase)) return row.Category;
            return "";
        }

        public static Service? Find(ApplicationState state, string name)
        {
            foreach (Service service in state.Services)
                if (string.Equals(service.Name, name, System.StringComparison.OrdinalIgnoreCase))
                    return service;

            return null;
        }

        public static List<Service> ForCenter(ApplicationState state, int centerId)
        {
            List<Service> list = new List<Service>();

            foreach (Service service in state.Services)
                if (service.ServiceCenterId == centerId)
                    list.Add(service);

            return list;
        }

        // The service center that offers the most of these services (the first one when none does).
        public static ServiceCenter? BestCenterFor(ApplicationState state, List<Service> services)
        {
            ServiceCenter? best = null;
            int bestCount = -1;

            foreach (ServiceCenter center in state.ServiceCenters)
            {
                int count = 0;

                foreach (Service service in services)
                    foreach (Service offered in state.Services)
                        if (offered.Id == service.Id && offered.ServiceCenterId == center.Id)
                        {
                            count++;
                            break;
                        }

                if (count > bestCount)
                {
                    bestCount = count;
                    best = center;
                }
            }

            return best;
        }

        public static int TotalMinutes(List<Service> services)
        {
            int minutes = 0;

            foreach (Service service in services)
                minutes += service.Duration;

            return minutes;
        }

        public static double TotalPrice(List<Service> services)
        {
            double total = 0;

            foreach (Service service in services)
                total += service.Price;

            return total;
        }
    }
}
