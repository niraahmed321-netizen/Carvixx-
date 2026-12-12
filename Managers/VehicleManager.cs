using System;
using System.Collections.Generic;
using Carvixx.Data;
using Carvixx.Enums;
using Carvixx.Helpers;
using Carvixx.Models;

namespace Carvixx.Managers
{
    // The customer's garage (Part 2): add a vehicle, list the vehicles of the signed-in customer,
    // pick the vehicle a booking is made for. The team's Vehicle is Id, UserId, Brand, Model, Type.
    public class VehicleManager
    {
        private readonly List<Vehicle> vehicles;

        public VehicleManager(List<Vehicle> vehicles)
        {
            this.vehicles = vehicles ?? new List<Vehicle>();
        }

        public List<Vehicle> All
        {
            get { return vehicles; }
        }

        public List<Vehicle> ForUser(int userId)
        {
            List<Vehicle> list = new List<Vehicle>();

            foreach (Vehicle vehicle in vehicles)
                if (vehicle.UserId == userId)
                    list.Add(vehicle);

            return list;
        }

        public Vehicle? Find(int id)
        {
            foreach (Vehicle vehicle in vehicles)
                if (vehicle.Id == id)
                    return vehicle;

            return null;
        }

        // Adds a vehicle to the customer's garage. Returns null and a message when the data is not valid.
        public string? Add(int userId, VehicleType type, string brand, string model, out Vehicle? created)
        {
            created = null;

            if (userId <= 0) return "Sign in first.";

            brand = (brand ?? "").Trim();
            model = (model ?? "").Trim();

            if (brand.Length == 0 || brand == "Brand") return "Type the brand.";
            if (model.Length == 0 || model == "Model") return "Type the model.";

            Vehicle vehicle = new Vehicle
            {
                Id = IdGenerator.GenerateId(vehicles, v => v.Id),
                UserId = userId,
                Brand = brand,
                Model = model,
                Type = type
            };

            vehicles.Add(vehicle);
            created = vehicle;
            AppState.Save();
            return null;
        }

        public bool Remove(Vehicle? vehicle)
        {
            if (vehicle == null) return false;

            bool removed = vehicles.Remove(vehicle);

            if (removed && AppState.CurrentVehicle == vehicle)
                AppState.CurrentVehicle = null;

            if (removed) AppState.Save();

            return removed;
        }

        public static string Describe(Vehicle? vehicle)
        {
            if (vehicle == null) return "No vehicle";

            string text = (vehicle.Brand + " " + vehicle.Model).Trim();
            return text.Length == 0 ? "Vehicle " + vehicle.Id : text;
        }

        public static string DescribeWithType(Vehicle? vehicle)
        {
            if (vehicle == null) return "No vehicle";

            return Describe(vehicle) + "  (" + vehicle.Type + ")";
        }
    }
}
