using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

            // Service Centers
            state.ServiceCenters.Add(new ServiceCenter
            {
                Id = 1,
                Name = "Carvixx Center",
                Address = "New Mansoura",
                PhoneNumber = "01100000000",
                Rating = 4.5
            });

            // Services
            state.Services.Add(new Service
            {
                Id = 1,
                Name = "Oil Change",
                Description = "Engine oil replacement",
                Price = 500,
                Duration = 30,
                ServiceCenterId = 1
            });

            state.Services.Add(new Service
            {
                Id = 2,
                Name = "Engine Repair",
                Description = "Engine inspection and repair",
                Price = 1500,
                Duration = 90,
                ServiceCenterId = 1
            });

            state.Services.Add(new Service
            {
                Id = 3,
                Name = "Brake Repair",
                Description = "Brake system repair",
                Price = 1000,
                Duration = 60,
                ServiceCenterId = 1
            });

            state.Services.Add(new Service
            {
                Id = 4,
                Name = "Car Wash",
                Description = "Full car wash",
                Price = 200,
                Duration = 30,
                ServiceCenterId = 1
            });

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
    }
}