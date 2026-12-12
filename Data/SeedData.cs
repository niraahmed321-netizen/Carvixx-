using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Carvixx.Helpers;

using System;
using Carvixx.Enums;
using Carvixx.Models;

namespace Carvixx.Data
{
    public static class SeedData
    {
        public static ApplicationState Create()
        {
            ApplicationState state = new ApplicationState();

            // Users
            state.Users.Add(new User
            {
                Id = 1,
                Name = "Ahmed Ali",
                Email = "ahmed@example.com",
                Password = "123456",
                PhoneNumber = "01000000000"
            });

            // Vehicles
            state.Vehicles.Add(new Vehicle
            {
                Id = 1,
                UserId = 1,
                Brand = "Toyota",
                Model = "Corolla",
                Type = VehicleType.Car
            });

            // ---------------- Service Centers + Services (Member 3) ----------------
            ServiceCenter mina = AddCenter(state, "Mina Turbo Service Center", "Heliopolis", "Cairo", "01279628882", 4.6,
                "Mon-Sat, 12:00 PM - 4:00 PM", "center_mina_turbo", "BMW", "MINI");
            // exactly the six services shown in the preview
            AddService(state, mina, "Brake Services", "Brake inspection and repair", 950, 90, ServiceImportance.Critical);
            AddService(state, mina, "Oil Change", "Engine oil and filter replacement", 450, 30, ServiceImportance.High);
            AddService(state, mina, "Computer Diagnostics (OBD Scan)", "Full computer scan of the car", 250, 30, ServiceImportance.Medium);
            AddService(state, mina, "AC Repair", "Air conditioning repair", 1200, 120, ServiceImportance.Medium);
            AddService(state, mina, "Suspension Repair", "Shocks, springs and arms", 1400, 150, ServiceImportance.High);
            AddService(state, mina, "Transmission Repair", "Gearbox inspection and repair", 4500, 300, ServiceImportance.Critical);

            ServiceCenter weFix = AddCenter(state, "We Fix", "Heliopolis", "Cairo", "01000000001", 4.4,
                "Daily, 10:00 AM - 8:00 PM", "center_we_fix", "Kia", "Hyundai", "Nissan");
            AddStandardServices(state, weFix, 0.90);

            ServiceCenter stuttgart = AddCenter(state, "Stuttgart Mercedes Center", "New Cairo", "Cairo", "01000000002", 4.8,
                "Sat-Thu, 9:00 AM - 6:00 PM", "center_stuttgart", "Mercedes-Benz");
            AddStandardServices(state, stuttgart, 1.30);

            ServiceCenter mService = AddCenter(state, "M Service", "Nasr City", "Cairo", "01000000003", 4.5,
                "Daily, 11:00 AM - 9:00 PM", "center_m_service", "BMW", "MINI");
            AddStandardServices(state, mService, 1.10);

            ServiceCenter drVolks = AddCenter(state, "Dr Volks", "Maadi", "Cairo", "01000000004", 4.3,
                "Sat-Thu, 10:00 AM - 7:00 PM", "center_dr_volks", "Volkswagen", "SEAT", "Audi");
            AddStandardServices(state, drVolks, 1.00);

            ServiceCenter smartCars = AddCenter(state, "Smart Cars", "Maadi", "Cairo", "01000000005", 4.2,
                "Daily, 9:00 AM - 5:00 PM", "center_smart_cars", "BMW", "Mercedes-Benz");
            AddStandardServices(state, smartCars, 0.95);

            // Booking
            state.Bookings.Add(new Booking
            {
                Id = 1,
                UserId = 1,
                VehicleId = 1,
                ServiceCenterId = 1,
                BookingDate = DateTime.Now,
                Status = BookingStatus.Confirmed
            });

            // Booking Services
            state.BookingServices.Add(new BookingService
            {
                Id = 1,
                BookingId = 1,
                ServiceId = 1,
                Priority = ServicePriority.Normal
            });

            state.BookingServices.Add(new BookingService
            {
                Id = 2,
                BookingId = 1,
                ServiceId = 2,
                Priority = ServicePriority.High
            });

            state.BookingServices.Add(new BookingService
            {
                Id = 3,
                BookingId = 1,
                ServiceId = 3,
                Priority = ServicePriority.Emergency
            });

            state.BookingServices.Add(new BookingService
            {
                Id = 4,
                BookingId = 1,
                ServiceId = 4,
                Priority = ServicePriority.Normal
            });

            // Review
            state.Reviews.Add(new Review
            {
                Id = 1,
                UserId = 1,
                BookingId = 1,
                Rating = 5,
                Comment = "Excellent service"
            });

            // Activity
            state.Activities.Add(new Activity
            {
                Id = 1,
                UserId = 1,
                Description = "Created a new booking",
                ActivityDate = DateTime.Now
            });

            return state;
        }

        private static ServiceCenter AddCenter(ApplicationState state, string name, string area, string governorate,
                string phone, double rating, string hours, string imageName, params string[] brands)
        {
            ServiceCenter c = new ServiceCenter
            {
                Id = IdGenerator.GenerateId(state.ServiceCenters, x => x.Id),
                Name = name,
                Address = area + ", " + governorate,
                PhoneNumber = phone,
                Rating = rating,
                Area = area,
                Governorate = governorate,
                WorkingHours = hours,
                ImageName = imageName,
                Brands = new List<string>(brands)
            };
            state.ServiceCenters.Add(c);
            return c;
        }

        private static void AddService(ApplicationState state, ServiceCenter center, string name, string description,
            double price, int minutes, ServiceImportance importance)
        {
            state.Services.Add(new Service
            {
                Id = IdGenerator.GenerateId(state.Services, x => x.Id),
                Name = name,
                Description = description,
                Price = price,
                Duration = minutes,
                ServiceCenterId = center.Id,
                Importance = importance
            });
        }

        // the same catalogue for the other centers; "factor" only changes the prices a little
        private static void AddStandardServices(ApplicationState state, ServiceCenter c, double factor)
        {
            AddService(state, c, "Brake Services", "Brake inspection and repair", Price(950, factor), 90, ServiceImportance.Critical);
            AddService(state, c, "Oil Change", "Engine oil and filter replacement", Price(450, factor), 30, ServiceImportance.High);
            AddService(state, c, "Computer Diagnostics (OBD Scan)", "Full computer scan of the car", Price(250, factor), 30, ServiceImportance.Medium);
            AddService(state, c, "AC Repair", "Air conditioning repair", Price(1200, factor), 120, ServiceImportance.Medium);
            AddService(state, c, "Suspension Repair", "Shocks, springs and arms", Price(1400, factor), 150, ServiceImportance.High);
            AddService(state, c, "Transmission Repair", "Gearbox inspection and repair", Price(4500, factor), 300, ServiceImportance.Critical);
            AddService(state, c, "AC Recharge", "Refrigerant refill and leak check", Price(600, factor), 45, ServiceImportance.Low);
        }

        private static double Price(double basePrice, double factor)
        {
            return Math.Round(basePrice * factor / 10.0) * 10.0;
        }
    }
}

    