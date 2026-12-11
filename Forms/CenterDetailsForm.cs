using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Carvixx.Data;
using Carvixx.Enums;
using Carvixx.Managers;
using Carvixx.Models;

namespace Carvixx.Forms
{
    public partial class CenterDetailsForm : Form
    {
        private readonly ServiceCenterManager _manager;
        private readonly ServiceCenter _center;
        private readonly List<Service> _selectedServices = new List<Service>();
        private ServicePriority _selectedPriority = ServicePriority.Normal;

        private static readonly Color Bg = Color.FromArgb(8, 11, 20);
        private static readonly Color Panel1 = Color.FromArgb(15, 21, 37);
        private static readonly Color Panel2 = Color.FromArgb(25, 32, 58);
        private static readonly Color Line = Color.FromArgb(42, 51, 80);
        private static readonly Color Accent = Color.FromArgb(47, 107, 255);
        private static readonly Color White = Color.FromArgb(242, 245, 252);
        private static readonly Color Muted = Color.FromArgb(137, 144, 162);

        private Label lblSummaryCount = new Label();
        private Label lblSummaryTotal = new Label();
        private Button[] priorityButtons = new Button[3];

        public CenterDetailsForm(ApplicationState state, ServiceCenter center)
        {
            InitializeComponent();
            _manager = new ServiceCenterManager(state);
            _center = center;
            BuildUi();
        }

        private static Font Px(float px, bool bold) =>
            new Font("Segoe UI", px, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);

        private void BuildUi()
        {
            BackColor = Bg;
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            AutoScroll = true;

            Panel banner = CreateCard(24, 118, 1216, 126, Panel1);
            banner.Controls.Add(MakeLabel((_center.Name ?? "").ToUpper(), 26, true, White, 24, 58));
            banner.Controls.Add(MakeLabel(_center.Address ?? "", 13, false, Muted, 26, 94));

            Panel aboutCard = CreateCard(24, 260, 740, 96, Panel1);
            aboutCard.Controls.Add(MakeLabel("ABOUT", 15, true, White, 20, 16));
            aboutCard.Controls.Add(MakeLabel("Hours: -", 13, false, Muted, 20, 44));
            aboutCard.Controls.Add(MakeLabel("Makes: -", 13, false, Muted, 20, 66));

            var services = _manager.GetServicesByCenterId(_center.Id);
            Panel servicesCard = CreateCard(24, 372, 740, 350, Panel1);
            servicesCard.Controls.Add(MakeLabel("SERVICES OFFERED", 15, true, White, 20, 16));

            FlowLayoutPanel servicesGrid = new FlowLayoutPanel
            {
                Location = new Point(20, 48),
                Size = new Size(704, 286),
                BackColor = Panel1,
                AutoScroll = true
            };

            foreach (Service service in services)
            {
                Panel item = CreateCard(0, 0, 342, 82, Panel1);
                item.Margin = new Padding(0, 0, 10, 10);
                item.Controls.Add(MakeLabel(service.Name ?? "", 14, true, White, 14, 14));
                item.Controls.Add(MakeLabel($"{service.Duration} min  |  EGP {service.Price:N0}", 12, false, Muted, 14, 42));
                servicesGrid.Controls.Add(item);
            }
            servicesCard.Controls.Add(servicesGrid);

            Panel bookingCard = CreateCard(782, 260, 458, 462, Panel1);
            bookingCard.Controls.Add(MakeLabel("BOOK AN APPOINTMENT", 15, true, White, 20, 16));
            bookingCard.Controls.Add(MakeLabel("Services (tick one or more)", 12, false, Muted, 20, 46));

            FlowLayoutPanel checkList = new FlowLayoutPanel
            {
                Location = new Point(20, 72),
                Size = new Size(418, 124),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Panel1
            };

            foreach (Service service in services)
            {
                CheckBox cb = new CheckBox
                {
                    Text = $"{service.Name}  ({service.Duration} min, EGP {service.Price:N0})",
                    Tag = service,
                    AutoSize = true,
                    Font = Px(13, false),
                    ForeColor = White,
                    BackColor = Panel1,
                    Margin = new Padding(0, 0, 0, 8),
                    Cursor = Cursors.Hand
                };
                cb.CheckedChanged += OnServiceCheckedChanged;
                checkList.Controls.Add(cb);
            }
            bookingCard.Controls.Add(checkList);

            Panel summaryBox = CreateCard(20, 206, 418, 72, Panel1);
            lblSummaryCount = MakeLabel("0 services  |  Total time 0 min", 14, true, White, 14, 14);
            lblSummaryTotal = MakeLabel("Total EGP 0.00", 12, false, Muted, 14, 40);
            summaryBox.Controls.Add(lblSummaryCount);
            summaryBox.Controls.Add(lblSummaryTotal);
            bookingCard.Controls.Add(summaryBox);

            bookingCard.Controls.Add(MakeLabel("Priority", 12, false, Muted, 20, 290));
            ServicePriority[] priorities = { ServicePriority.Normal, ServicePriority.High, ServicePriority.Emergency };
            for (int i = 0; i < priorities.Length; i++)
            {
                Button btn = new Button
                {
                    Text = priorities[i].ToString(),
                    Tag = priorities[i],
                    Location = new Point(20 + i * 143, 314),
                    Size = new Size(132, 36),
                    FlatStyle = FlatStyle.Flat,
                    Font = Px(13, true),
                    ForeColor = White,
                    BackColor = priorities[i] == _selectedPriority ? Accent : Panel2,
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderColor = priorities[i] == _selectedPriority ? Accent : Line;
                btn.Click += OnPriorityClick;
                priorityButtons[i] = btn;
                bookingCard.Controls.Add(btn);
            }

            Button btnBook = new Button
            {
                Text = "Book appointment",
                Location = new Point(20, 368),
                Size = new Size(418, 44),
                FlatStyle = FlatStyle.Flat,
                Font = Px(14, true),
                ForeColor = Color.White,
                BackColor = Accent,
                Cursor = Cursors.Hand
            };
            btnBook.FlatAppearance.BorderSize = 0;
            bookingCard.Controls.Add(btnBook);

            Label lblNote = new Label
            {
                Text = "Free to book. Pay (demo) when the service is done.",
                Location = new Point(20, 422),
                Size = new Size(418, 20),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = Px(11, false),
                ForeColor = Muted
            };
            bookingCard.Controls.Add(lblNote);

            Controls.Add(banner);
            Controls.Add(aboutCard);
            Controls.Add(servicesCard);
            Controls.Add(bookingCard);
        }

        private void OnServiceCheckedChanged(object? sender, EventArgs e)
        {
            if (sender is CheckBox cb && cb.Tag is Service service)
            {
                if (cb.Checked)
                {
                    if (!_selectedServices.Contains(service))
                        _selectedServices.Add(service);
                }
                else
                {
                    _selectedServices.Remove(service);
                }

                UpdateSummary();
            }
        }

        private void OnPriorityClick(object? sender, EventArgs e)
        {
            if (sender is Button clicked && clicked.Tag is ServicePriority priority)
            {
                _selectedPriority = priority;

                foreach (Button btn in priorityButtons)
                {
                    bool isSelected = btn.Tag is ServicePriority p && p == _selectedPriority;
                    btn.BackColor = isSelected ? Accent : Panel2;
                    btn.FlatAppearance.BorderColor = isSelected ? Accent : Line;
                }
            }
        }

        private void UpdateSummary()
        {
            int count = _selectedServices.Count;
            int totalMinutes = _manager.CalculateTotalDuration(_selectedServices);
            double totalPrice = _manager.CalculateTotalPrice(_selectedServices);

            string serviceWord = count == 1 ? "service" : "services";
            lblSummaryCount.Text = $"{count} {serviceWord}  |  Total time {FormatDuration(totalMinutes)}";
            lblSummaryTotal.Text = $"Total EGP {totalPrice:N2}";
        }

        private static string FormatDuration(int totalMinutes)
        {
            if (totalMinutes <= 0)
                return "0 min";

            int hours = totalMinutes / 60;
            int mins = totalMinutes % 60;

            if (hours == 0)
                return $"{mins} min";

            if (mins == 0)
                return $"{hours} h";

            return $"{hours} h {mins} min";
        }

        private static Panel CreateCard(int x, int y, int w, int h, Color bg)
        {
            Panel p = new Panel { Location = new Point(x, y), Size = new Size(w, h), BackColor = bg };
            p.Paint += (s, e) =>
            {
                using Pen pen = new Pen(Line);
                e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            };
            return p;
        }

        private static Label MakeLabel(string text, float px, bool bold, Color color, int x, int y) =>
            new Label { Text = text, Font = Px(px, bold), ForeColor = color, BackColor = Color.Transparent, Location = new Point(x, y), AutoSize = true };
    }
}