using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Carvixx.Data;
using Carvixx.Enums;
using Carvixx.Helpers;
using Carvixx.Managers;
using Carvixx.Models;

namespace Carvixx.Forms
{
    // The 10-symptom checklist (Part 2). Every ticked symptom asks DiagnosisManager for the services
    // it points to; the suggested services are shown with their price and time, and the booking is
    // created at the center that offers them.
    public class CarCheckForm : Form
    {
        private readonly List<CheckBox> boxes = new List<CheckBox>();
        private readonly Panel listHost;
        private readonly Label lblTotal;

        public CarCheckForm()
        {
            ClientSize = new Size(1264, 800);
            BackColor = Theme.Bg;
            ForeColor = Theme.Ink;
            Font = Theme.F(13);
            FormBorderStyle = FormBorderStyle.None;
            AutoScroll = true;

            List<DiagnosisManager.SymptomRule> symptoms = AppState.Diagnosis.Symptoms;

            Ui.L(this, "CAR CHECK", 24, 28, 34, true, Theme.Ink);
            Ui.L(this, "Tick Yes for every symptom that matches your car. Leave it unticked for No.", 24, 88, 14,
                 false, Theme.Muted);

            Card card = new Card
            {
                Radius = 18,
                Left = 24,
                Top = 124,
                Width = 760,
                Height = 70 + symptoms.Count * 40 + 60
            };
            Controls.Add(card);

            for (int i = 0; i < symptoms.Count; i++)
            {
                int y = 20 + i * 40;

                Ui.L(card, (i + 1) + ".  " + symptoms[i].Question, 20, y + 4, 13, false, Theme.Ink, 600, 22);

                CheckBox box = new CheckBox
                {
                    Text = "Yes",
                    Left = 650,
                    Top = y,
                    AutoSize = true,
                    Font = Theme.F(13, true),
                    BackColor = Color.Transparent,
                    ForeColor = Theme.Blue
                };

                card.Controls.Add(box);
                boxes.Add(box);
            }

            Card result = new Card { Radius = 18, Left = 808, Top = 124, Width = 432, Height = 448 };
            Controls.Add(result);

            Ui.L(result, "SUGGESTED SERVICES", 20, 20, 16, true, Theme.Ink);

            listHost = new Panel { Left = 20, Top = 56, Width = 392, Height = 250, BackColor = Color.Transparent };
            result.Controls.Add(listHost);

            lblTotal = Ui.L(result, "", 20, 316, 13, true, Theme.Blue, 392, 24);

            foreach (CheckBox box in boxes)
                box.CheckedChanged += (s, e) => RefreshSuggestions();

            RefreshSuggestions();

            Ui.Button(result, "Book these services", 20, 352, 392, 46, BookSuggested, true, 12);

            Ui.L(result, "Creates a booking at the center that offers them. You can change it later.",
                 20, 410, 11, false, Theme.Muted, 392, 16);

            Ui.Button(this, "Skip the check", 24, card.Top + card.Height + 16, 180, 40, () =>
            {
                AppState.SuggestedServices.Clear();
                AppState.Shell.ShowHome();
            }, false, 10);

            AutoScrollMinSize = new Size(0, card.Top + card.Height + 80);
        }

        private List<int> Ticked()
        {
            List<int> ticked = new List<int>();

            for (int i = 0; i < boxes.Count; i++)
                if (boxes[i].Checked)
                    ticked.Add(i);

            return ticked;
        }

        private List<string> SuggestedNames()
        {
            return AppState.Diagnosis.Suggest(Ticked());
        }

        // The suggested services as real records of the catalog.
        private List<Service> SuggestedServices()
        {
            List<Service> services = new List<Service>();

            foreach (string name in SuggestedNames())
            {
                Service? service = ServiceCatalog.Find(AppState.Data, name);

                if (service != null) services.Add(service);
            }

            return services;
        }

        private void RefreshSuggestions()
        {
            Ui.Clear(listHost);

            List<Service> services = SuggestedServices();

            if (services.Count == 0)
            {
                Ui.L(listHost, "Nothing ticked yet. If everything feels fine we suggest a Vehicle Inspection.",
                     0, 0, 13, false, Theme.Muted, 375, 40);
                lblTotal.Text = "";
                return;
            }

            int y = 0;

            foreach (Service service in services)
            {
                Ui.L(listHost, "\u2713  " + service.Name, 0, y, 13, true, Theme.Ink, 375, 20);
                Ui.L(listHost, Fmt.TimeText(service.Duration) + "  |  " + Fmt.Money(service.Price)
                               + "  |  " + service.Description, 24, y + 18, 11, false, Theme.Muted, 340, 16);
                y += 42;
            }

            lblTotal.Text = services.Count + (services.Count == 1 ? " service" : " services")
                            + "  |  " + Fmt.TimeText(ServiceCatalog.TotalMinutes(services))
                            + "  |  " + Fmt.Money(ServiceCatalog.TotalPrice(services));
        }

        private void BookSuggested()
        {
            List<Service> chosen = SuggestedServices();

            if (chosen.Count == 0)
            {
                Service? inspection = ServiceCatalog.Find(AppState.Data, "Vehicle Inspection");

                if (inspection != null) chosen.Add(inspection);
            }

            if (chosen.Count == 0)
            {
                MessageBox.Show("Tick at least one symptom first.", "Car check");
                return;
            }

            ServiceCenter? center = ServiceCatalog.BestCenterFor(AppState.Data, chosen);

            if (center == null)
            {
                MessageBox.Show("There is no service center in the data yet.", "Car check");
                return;
            }

            List<Vehicle> mine = AppState.Vehicles.ForUser(AppState.CurrentUserId);
            Vehicle? vehicle = AppState.CurrentVehicle ?? (mine.Count > 0 ? mine[mine.Count - 1] : null);

            Booking booking = AppState.Bookings.CreateBooking(AppState.CurrentUser, vehicle, center, chosen,
                                                             ServicePriority.Normal, DateTime.Today);

            AppState.SuggestedServices.Clear();

            foreach (Service service in chosen)
                AppState.SuggestedServices.Add(service.Name);

            MessageBox.Show("Booking " + booking.Id + " created at " + center.Name + "." + Environment.NewLine
                            + "You can process it, cancel it or undo it in My Bookings.", "Booking");

            AppState.Shell.ShowBookings();
        }
    }
}
