using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Carvixx.Data;
using Carvixx.Enums;
using Carvixx.Helpers;
using Carvixx.Models;

namespace Carvixx.Forms
{
    // My Garage: add your vehicles and choose the one used for booking.
    public class GarageForm : Form
    {
        private readonly DataGridView grid;
        private readonly ComboBox cmbType;
        private readonly TextBox txtBrand, txtModel;
        private List<Vehicle> mine = new List<Vehicle>();

        public GarageForm()
        {
            ClientSize = new Size(1264, 800);
            BackColor = Theme.Bg;
            ForeColor = Theme.Ink;
            Font = Theme.F(13);
            FormBorderStyle = FormBorderStyle.None;
            AutoScroll = true;

            Ui.L(this, "MY GARAGE", 24, 28, 34, true, Theme.Ink);
            Ui.L(this, "Add your vehicle, then choose the one you want to book for.", 24, 88, 14, false, Theme.Muted);

            Card add = new Card { Left = 24, Top = 124, Width = 1199, Height = 64 };
            Controls.Add(add);
            cmbType = Ui.Combo(add, 12, 18, 160, "Car", "Bike", "Truck");
            txtBrand = Ui.Field(add, 184, 12, 300, 40, "Brand (e.g. BMW)");
            txtModel = Ui.Field(add, 496, 12, 300, 40, "Model (e.g. 320i 2020)");
            Ui.Button(add, "Add vehicle", 808, 12, 180, 40, AddVehicle);

            grid = Ui.Grid(this, 24, 208, 1199, 360,
                ("type", "Type", 80),
                ("brand", "Brand", 150),
                ("model", "Model", 150),
                ("used", "Used for booking", 100));

            Ui.Button(this, "Use selected", 24, 588, 180, 40, UseSelected);
            Ui.Button(this, "Remove", 216, 588, 120, 40, RemoveSelected, false);

            RefreshView();
            AutoScrollMinSize = new Size(0, 660);
        }

        private Vehicle? Selected
        {
            get
            {
                if (grid.CurrentRow == null || grid.CurrentRow.Index >= mine.Count) return null;
                return mine[grid.CurrentRow.Index];
            }
        }

        private void RefreshView()
        {
            mine = AppState.Vehicles.ForUser(AppState.CurrentUserId);
            if (mine.Count > 0 && (AppState.CurrentVehicle == null || !mine.Contains(AppState.CurrentVehicle)))
                AppState.CurrentVehicle = mine[mine.Count - 1];

            grid.Rows.Clear();
            foreach (Vehicle vehicle in mine)
                grid.Rows.Add(vehicle.Type, vehicle.Brand, vehicle.Model,
                              vehicle == AppState.CurrentVehicle ? "Yes" : "");
        }

        private void AddVehicle()
        {
            VehicleType type = cmbType.Text == "Bike" ? VehicleType.Bike
                             : cmbType.Text == "Truck" ? VehicleType.Truck : VehicleType.Car;

            string? error = AppState.Vehicles.Add(AppState.CurrentUserId, type, txtBrand.Text, txtModel.Text,
                                                  out Vehicle? created);
            if (error != null)
            {
                MessageBox.Show(error, "My Garage");
                return;
            }

            AppState.CurrentVehicle = created;
            txtBrand.Clear();
            txtModel.Clear();
            RefreshView();
        }

        private void UseSelected()
        {
            if (Selected == null) return;
            AppState.CurrentVehicle = Selected;
            RefreshView();
        }

        private void RemoveSelected()
        {
            Vehicle? vehicle = Selected;
            if (vehicle == null) return;

            foreach (Booking booking in AppState.Bookings.All)
                if (booking.VehicleId == vehicle.Id)
                {
                    MessageBox.Show("This vehicle has bookings, so it cannot be removed.", "My Garage");
                    return;
                }

            AppState.Vehicles.Remove(vehicle);
            RefreshView();
        }
    }
}
