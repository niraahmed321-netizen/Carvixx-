using System.Drawing.Drawing2D;
using Carvixx.Data;
using Carvixx.Helpers;
using Carvixx.Enums;
using Carvixx.Managers;
using Carvixx.Models;

namespace Carvixx.Forms
{
    // Member 3: "Center Details" page (preview page 7).
    // Banner, About, Services Offered (left) and "Book an appointment" (right).
    // On "Book appointment" it calls BookingManager.CreateBooking (Member 4) and raises BookingCreated.
    public partial class CenterDetailsForm : Form
    {
        private readonly ServiceCenter center;
        private readonly ServiceCenterManager manager;
        private readonly BookingManager bookingManager;
        private readonly List<Service> services;
        private readonly Func<ServiceCenter, Control>? reviewsFactory;

        private ServicePriority priority = ServicePriority.Normal;

        public event Action<Booking>? BookingCreated;

        // controls
        private CenterBanner banner;
        private CxPanel aboutCard = new CxPanel();
        private CxPanel servicesCard = new CxPanel();
        private CxPanel bookCard = new CxPanel();
        private List<ServiceTile> tiles = new List<ServiceTile>();
        private List<CxCheck> checks = new List<CxCheck>();
        private CxButton[] priorityButtons = new CxButton[3];
        private CxButton btnBook = new CxButton();
        private Label lblSum1 = new Label();
        private Label lblSum2 = new Label();
        private Control? reviews;
        private int bookHeight;

        // Same signature MainForm already uses:  new CenterDetailsForm(_state, center)
        // preselectedServiceNames: services suggested by the Car Check page (Member 2). Can be omitted.
        // bookingManager: Member 4's shared BookingManager. When omitted a new one is created on the same state.
        // reviewsFactory: Member 5 can pass a function that builds the Reviews control for this center.
        public CenterDetailsForm(ApplicationState state, ServiceCenter center,
                                 IEnumerable<string>? preselectedServiceNames = null,
                                 BookingManager? bookingManager = null,
                                 Func<ServiceCenter, Control>? reviewsFactory = null)
        {
            this.center = center;
            manager = new ServiceCenterManager(state);
            this.bookingManager = bookingManager ?? new BookingManager(state);
            this.reviewsFactory = reviewsFactory;
            services = manager.GetServices(center.Id);

            TopLevel = false;                       // so MainForm can put it inside itself
            FormBorderStyle = FormBorderStyle.None;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Cx.Bg;
            AutoScroll = true;
            AutoScrollMargin = new Size(24, 24);
            DoubleBuffered = true;

            banner = new CenterBanner(center);
            Controls.Add(banner);
            BuildAbout();
            BuildServices();
            BuildBook();
            if (reviewsFactory != null)
            {
                reviews = reviewsFactory(center);
                Controls.Add(reviews);
            }

            if (preselectedServiceNames != null)
            {
                for (int i = 0; i < services.Count; i++)
                    if (preselectedServiceNames.Any(n => string.Equals(n, services[i].Name, StringComparison.OrdinalIgnoreCase)))
                        checks[i].Checked = true;
            }
            UpdateSummary();

            Resize += new EventHandler(OnPageResize);
            OnPageResize(null, EventArgs.Empty);
        }

        // ---------------------------------------------------------------- About card
        private void BuildAbout()
        {
            Label title = NewLabel("ABOUT", 18, true, Cx.White, 20, 12);
            Label hours = NewLabel("Hours: " + center.WorkingHours, 14, false, Cx.White, 20, 41);
            Label makes = NewLabel("Makes: " + string.Join(", ", center.Brands), 13, false, Cx.Muted, 20, 62);
            aboutCard.Controls.Add(title);
            aboutCard.Controls.Add(hours);
            aboutCard.Controls.Add(makes);
            Controls.Add(aboutCard);
        }

        // ---------------------------------------------------------------- Services Offered card
        private void BuildServices()
        {
            servicesCard.Controls.Add(NewLabel("SERVICES OFFERED", 18, true, Cx.White, 20, 14));
            foreach (Service s in services)
            {
                ServiceTile tile = new ServiceTile(s);
                tiles.Add(tile);
                servicesCard.Controls.Add(tile);
            }
            Controls.Add(servicesCard);
        }

        // ---------------------------------------------------------------- Book an appointment card
        private void BuildBook()
        {
            bookCard.Controls.Add(NewLabel("BOOK AN APPOINTMENT", 18, true, Cx.White, 20, 14));
            bookCard.Controls.Add(NewLabel("Services (tick one or more)", 11, true, Cx.Muted, 20, 46));

            int y = 68;
            foreach (Service s in services)
            {
                CxCheck chk = new CxCheck();
                chk.Text = ShortName(s.Name) + "  (" + s.Duration + " min, " + ServiceCenterManager.FormatMoneyShort(s.Price)
                           + ", " + s.Importance + ")";
                chk.SetBounds(20, y, 390, 24);
                chk.CheckedChanged += new EventHandler(OnCheckChanged);
                checks.Add(chk);
                bookCard.Controls.Add(chk);
                y += 30;
            }
            y += 8;

            // summary box
            CxPanel sum = new CxPanel();
            sum.Fill = Cx.Deep; sum.Border = Cx.Inner; sum.Radius = 10;
            sum.SetBounds(20, y, 390, 66);
            MakeLabel(lblSum1, "", 13, true, Cx.White); lblSum1.Location = new Point(14, 10);
            MakeLabel(lblSum2, "", 12, false, Cx.Muted); lblSum2.Location = new Point(14, 34);
            sum.Controls.Add(lblSum1);
            sum.Controls.Add(lblSum2);
            bookCard.Controls.Add(sum);
            y += 66 + 14;

            // priority
            bookCard.Controls.Add(NewLabel("Priority", 11, true, Cx.Muted, 20, y));
            y += 19;
            string[] names = { "Normal", "High", "Emergency" };
            ServicePriority[] values = { ServicePriority.Normal, ServicePriority.High, ServicePriority.Emergency };
            for (int i = 0; i < 3; i++)
            {
                CxButton b = new CxButton();
                b.Text = names[i];
                b.Font = Cx.Px(13, true);
                b.Tag = values[i];
                b.SetBounds(20 + i * 132, y, 125, 35);
                b.Click += new EventHandler(OnPriorityClick);
                priorityButtons[i] = b;
                bookCard.Controls.Add(b);
            }
            RefreshPriorityButtons();
            y += 35 + 16;

            // book button
            btnBook.Text = "Book appointment";
            btnBook.SetBounds(20, y, 390, 46);
            btnBook.Click += new EventHandler(OnBookClick);
            bookCard.Controls.Add(btnBook);
            y += 46 + 16;

            Label note = NewLabel("Free to book. Pay (demo) when the service is done.", 11, false, Cx.Muted, 20, y);
            note.AutoSize = false;
            note.Size = new Size(390, 16);
            note.TextAlign = ContentAlignment.MiddleCenter;
            bookCard.Controls.Add(note);
            y += 16 + 20;

            bookHeight = y;
            Controls.Add(bookCard);
        }

        // ---------------------------------------------------------------- behaviour
        private List<Service> GetSelected()
        {
            List<Service> selected = new List<Service>();
            for (int i = 0; i < services.Count; i++)
                if (checks[i].Checked) selected.Add(services[i]);
            return selected;
        }

        private void OnCheckChanged(object? sender, EventArgs e)
        {
            UpdateSummary();
        }

        private void UpdateSummary()
        {
            ServiceTotals t = manager.CalculateTotals(GetSelected());
            if (t.Count == 0)
            {
                lblSum1.Text = "No services selected";
                lblSum2.Text = "Importance: -  |  Total " + ServiceCenterManager.FormatMoney(0);
                return;
            }
            lblSum1.Text = t.Count + (t.Count == 1 ? " service" : " services") + "  |  Total time " +
                           ServiceCenterManager.FormatDuration(t.Minutes);
            lblSum2.Text = "Importance: " + t.Importance + "  |  Total " + ServiceCenterManager.FormatMoney(t.Price);
        }

        private void OnPriorityClick(object? sender, EventArgs e)
        {
            priority = (ServicePriority)((CxButton)sender!).Tag!;
            RefreshPriorityButtons();
        }

        private void RefreshPriorityButtons()
        {
            foreach (CxButton b in priorityButtons)
                b.Primary = ((ServicePriority)b.Tag!) == priority;
        }

        private void OnBookClick(object? sender, EventArgs e)
        {
            User? user = Session.CurrentUser;
            if (user == null)
            {
                MessageBox.Show("Please log in first.", "Book appointment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<Service> selected = GetSelected();
            if (selected.Count == 0)
            {
                MessageBox.Show("Tick at least one service.", "Book appointment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Vehicle? vehicle = manager.GetVehicleForBooking(user);
            if (vehicle == null)
            {
                MessageBox.Show("Add a vehicle first (My Garage), then book.", "Book appointment",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Booking booking = bookingManager.CreateBooking(user, vehicle, center, selected, priority);

            ServiceTotals t = manager.CalculateTotals(selected);
            double feePercent = ServiceCenterManager.PriorityFeePercent(priority);
            double total = t.Price + t.Price * feePercent / 100.0;
            string fee = feePercent > 0 ? "\nPriority fee: " + feePercent + "%" : "";
            MessageBox.Show("Booking #" + booking.Id + " created at " + center.Name + ".\n" +
                            "Services: " + t.Count + "  |  Time: " + ServiceCenterManager.FormatDuration(t.Minutes) + "\n" +
                            "Priority: " + priority + fee + "\n" +
                            "Total: " + ServiceCenterManager.FormatMoney(total) + "\n\nFree to book. Pay (demo) when the service is done.",
                            "Booking created", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // reset the form
            foreach (CxCheck c in checks) c.Checked = false;
            priority = ServicePriority.Normal;
            RefreshPriorityButtons();
            UpdateSummary();

            BookingCreated?.Invoke(booking);
        }

        // ---------------------------------------------------------------- layout
        private void OnPageResize(object? sender, EventArgs e)
        {
            int rightW = UiScale.S(this, 430), gap = UiScale.S(this, 26);
            int w = Math.Max(UiScale.S(this, 600), ClientSize.Width);
            int leftW = Math.Max(UiScale.S(this, 460), w - UiScale.S(this, 48) - rightW - gap);

            banner.SetBounds(UiScale.S(this, 24), UiScale.S(this, 24), leftW + gap + rightW, UiScale.S(this, 170));
            aboutCard.SetBounds(UiScale.S(this, 24), UiScale.S(this, 210), leftW, UiScale.S(this, 90));

            int rows = (tiles.Count + 1) / 2;
            int tileW = (leftW - UiScale.S(this, 40) - UiScale.S(this, 19)) / 2;
            int cardH = UiScale.S(this, 52) + rows * UiScale.S(this, 86) + Math.Max(0, rows - 1) * UiScale.S(this, 13) + UiScale.S(this, 20);
            servicesCard.SetBounds(UiScale.S(this, 24), UiScale.S(this, 314), leftW, cardH);
            for (int i = 0; i < tiles.Count; i++)
                tiles[i].SetBounds(UiScale.S(this, 20) + (i % 2) * (tileW + UiScale.S(this, 19)),
                                   UiScale.S(this, 52) + (i / 2) * UiScale.S(this, 99), tileW, UiScale.S(this, 86));

            if (reviews != null)
                reviews.SetBounds(UiScale.S(this, 24), servicesCard.Bottom + UiScale.S(this, 13), leftW,
                                  reviews.Height > 0 ? reviews.Height : UiScale.S(this, 300));

            bookCard.SetBounds(UiScale.S(this, 24) + leftW + gap, UiScale.S(this, 210), rightW, UiScale.S(this, bookHeight));
        }

        // ---------------------------------------------------------------- helpers
        private static string ShortName(string name)
        {
            return name.Length > 24 ? name.Substring(0, 22) + "..." : name;
        }

        private static Label NewLabel(string text, float px, bool bold, Color color, int x, int y)
        {
            Label l = new Label();
            MakeLabel(l, text, px, bold, color);
            l.Location = new Point(x, y);
            return l;
        }

        private static void MakeLabel(Label l, string text, float px, bool bold, Color color)
        {
            l.Text = text;
            l.Font = Cx.Px(px, bold);
            l.ForeColor = color;
            l.BackColor = Color.Transparent;
            l.AutoSize = true;
            l.Margin = new Padding(0);
            l.Padding = new Padding(0);
        }

        // =====================================================================
        //  banner: photo + dark shade + name + location
        // =====================================================================
        private class CenterBanner : Control
        {
            private readonly string title;
            private readonly string location;
            private readonly Image? image;

            public CenterBanner(ServiceCenter c)
            {
                title = c.Name.ToUpper();
                location = "◉ " + c.Area + ", " + c.Governorate;
                image = Cx.LoadImage(c.ImageName);
                DoubleBuffered = true;
                ResizeRedraw = true;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Cx.Bg);
                Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);

                using (GraphicsPath path = Cx.RoundRect(r, 4))
                {
                    GraphicsState st = g.Save();
                    g.SetClip(path, CombineMode.Intersect);
                    if (image != null)
                        Cx.DrawCover(g, image, ClientRectangle);
                    else
                        using (LinearGradientBrush b = new LinearGradientBrush(ClientRectangle, Color.FromArgb(40, 60, 110), Cx.Bg, 20f))
                            g.FillRectangle(b, ClientRectangle);

                    using (SolidBrush shade = new SolidBrush(Color.FromArgb(110, 0, 0, 0)))
                        g.FillRectangle(shade, ClientRectangle);
                    Rectangle low = new Rectangle(0, Height / 3, Width, Height - Height / 3);
                    using (LinearGradientBrush grad = new LinearGradientBrush(low, Color.FromArgb(0, 0, 0, 0), Color.FromArgb(190, 0, 0, 0), 90f))
                        g.FillRectangle(grad, low);
                    g.Restore(st);

                    using (Pen pen = new Pen(Color.FromArgb(225, 228, 238))) g.DrawPath(pen, path);
                }

                TextRenderer.DrawText(g, title, Cx.Px(36, true), new Rectangle(UiScale.P(24), UiScale.P(88), Width - UiScale.P(48), UiScale.P(50)), Color.White,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
                TextRenderer.DrawText(g, location, Cx.Px(15, false), new Rectangle(UiScale.P(24), UiScale.P(140), Width - UiScale.P(48), UiScale.P(22)), Color.White,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
            }
        }

        // =====================================================================
        //  one service tile: name, "90 min | EGP 950", importance pill
        // =====================================================================
        private class ServiceTile : CxPanel
        {
            private readonly Label name = new Label();

            public ServiceTile(Service s)
            {
                Fill = Cx.Panel2; Border = Cx.Inner; Radius = 8;

                name.Text = s.Name;
                name.Font = Cx.Px(14, true);
                name.ForeColor = Cx.White;
                name.BackColor = Color.Transparent;
                name.AutoSize = false;
                name.AutoEllipsis = true;
                name.SetBounds(12, 10, 100, 20);

                Label info = new Label();
                info.Text = s.Duration + " min  |  " + ServiceCenterManager.FormatMoneyShort(s.Price);
                info.Font = Cx.Px(12, false);
                info.ForeColor = Cx.Muted;
                info.BackColor = Color.Transparent;
                info.AutoSize = true;
                info.Location = new Point(12, 34);

                CxPill pill = new CxPill(s.Importance.ToString(), Cx.ImportanceColor(s.Importance));
                pill.Location = new Point(12, 57);

                Controls.Add(name);
                Controls.Add(info);
                Controls.Add(pill);
            }

            protected override void OnResize(EventArgs eventargs)
            {
                base.OnResize(eventargs);
                name.Width = Math.Max(20, Width - 24);
            }
        }
    }
}
