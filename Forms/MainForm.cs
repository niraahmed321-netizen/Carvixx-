using System.Drawing.Drawing2D;
using Carvixx.Data;
using Carvixx.Models;
using Carvixx.Managers;

namespace Carvixx.Forms
{
    // Main (Home) page, drawn to match the preview pixel by pixel (design size 1264 x 800).
    // Everything is built in code. The nested classes at the bottom are the custom controls.
    public partial class MainForm : Form
    {

        private readonly ApplicationState _state;

        // ---------- colors (sampled from the preview) ----------
        private static readonly Color Bg = Color.FromArgb(8, 11, 20);
        private static readonly Color Panel1 = Color.FromArgb(15, 21, 37);
        private static readonly Color Panel2 = Color.FromArgb(25, 32, 58);      // inputs, search box
        private static readonly Color Line = Color.FromArgb(42, 51, 80);
        private static readonly Color Accent = Color.FromArgb(47, 107, 255);
        private static readonly Color AccentHover = Color.FromArgb(82, 134, 255);
        private static readonly Color White = Color.FromArgb(242, 245, 252);
        private static readonly Color Muted = Color.FromArgb(137, 144, 162);
        private static readonly Color Soft = Color.FromArgb(184, 191, 211);

        // Fonts are in PIXELS so the layout is identical on every screen.
        private static Font Px(float px, bool bold)
        {
            return new Font("Segoe UI", px, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
        }

        // ---------- controls ----------
        private Panel header = new Panel();
        private Panel body = new Panel();
        private Label[] tabs = new Label[5];
        private int activeTab = 0;
        private UserButton userButton = new UserButton();     // "Hello, <name>" + "My Account"
        private Panel profilePanel = new Panel();              // the profile page
        private Label lblProfileName = new Label();
        private Label lblProfileEmail = new Label();
        private Label lblProfilePhone = new Label();
        private AvatarControl avatar = new AvatarControl();
        private RoundedButton btnLogout = new RoundedButton();

        private HeroPicture hero = new HeroPicture();
        private Label lblBook = new Label();
        private Label lblService = new Label();
        private Label lblSub = new Label();
        private RoundedPanel finder = new RoundedPanel();
        private InputBox txtBrand = new InputBox();
        private InputBox txtModel = new InputBox();
        private InputBox txtYear = new InputBox();
        private Label lblError = new Label();
        private FeatureStrip features = new FeatureStrip();
        private Label lblBrowse = new Label();
        private FlowLayoutPanel categories = new FlowLayoutPanel();

        public MainForm(ApplicationState state)
        {
          
            InitializeComponent();
            _state = state;
            AppState.Shell = this;
            BuildUi();
            AddGarageButton();
            Shown += (s, e) => { if (!AppState.IsSignedIn) ShowLoginForm(); };
        }


        // =====================================================================
        private void BuildUi()
        {
            Text = "Carvixx";
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1264, 800);
            MinimumSize = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Bg;
            DoubleBuffered = true;

            BuildBody();                    // the Fill controls must be added first
            BuildProfile();
            BuildHeader();
            Controls.Add(profilePanel);
            Controls.Add(body);
            Controls.Add(header);
            RefreshUser();

            header.Resize += new EventHandler(OnHeaderResize);
            body.Resize += new EventHandler(OnBodyResize);
            OnHeaderResize(null, EventArgs.Empty);
            OnBodyResize(null, EventArgs.Empty);
        }

        // ---------------------------------------------------------------- header
        private void BuildHeader()
        {
            header.Dock = DockStyle.Top;
            header.Height = 109;
            header.BackColor = Panel1;

            LogoControl logo = new LogoControl();
            logo.SetBounds(26, 14, 130, 36);
            header.Controls.Add(logo);

            InputBox search = new InputBox();
            search.LeftPadding = 26;
            search.SetBounds(186, 16, 561, 33);
            search.Inner.PlaceholderText = "Search service centers and services...";
            search.Inner.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;          // no beep
                OpenServiceCenters(search.Inner.Text.Trim());
            };
            header.Controls.Add(search);

            userButton.Click += new EventHandler(OnUserButtonClick);
            header.Controls.Add(userButton);

            string[] names = { "Home", "Service Centers", "My Bookings", "Tracking", "Rewards" };
            int[] xs = { 24, 92, 248, 372, 472 };            // x of each tab text in the preview
            for (int i = 0; i < names.Length; i++)
            {
                Label t = new Label();
                MakeLabel(t, names[i], 14, false, White);
                t.Location = new Point(xs[i], 67);
                t.Cursor = Cursors.Hand;
                t.Tag = i;
                t.Click += new EventHandler(OnTabClick);
                header.Controls.Add(t);
                tabs[i] = t;
            }
            ShowActiveTab();

            // the underline of the active tab
            header.Paint += new PaintEventHandler(OnHeaderPaint);
        }

        private void OnHeaderPaint(object? sender, PaintEventArgs e)
        {
            using (Pen line = new Pen(Line)) e.Graphics.DrawLine(line, 0, 108, header.Width, 108);
            if (activeTab < 0) return;                       // profile page: no tab is active
            Label t = tabs[activeTab];
            using (SolidBrush b = new SolidBrush(Accent))
                e.Graphics.FillRectangle(b, t.Left, 98, t.Width, 3);
        }

        private void OnHeaderResize(object? sender, EventArgs e)
        {
            int w = header.Width;
            userButton.SetBounds(w - 24 - 150, 8, 150, 46);
            garageButton?.SetBounds(w - 24 - 150 - 12 - 130, 11, 130, 40);
            header.Invalidate();
        }

        private void OnTabClick(object? sender, EventArgs e)
        {
            activeTab = (int)((Label)sender!).Tag!;

            if (activeTab == 1)
            {
                OpenServiceCenters();
            }
            else if (activeTab == 2)
            {
                ShowBookings();
            }
            else if (activeTab == 3 || activeTab == 4)
            {
                ShowMemberPage(activeTab);
            }
            else
            {
                ShowHome();
                ShowActiveTab();
            }
        }

        private void OpenServiceCenters(string? brand = null, string? category = null)
        {
            ShowPage(new ServiceCentersForm(_state, OpenCenterDetails, brand, category));
            activeTab = 1;
            ShowActiveTab();
        }

        private void OpenCenterDetails(ServiceCenter center)
        {
            BeginInvoke(new Action(() =>
            {
                ShowPage(new CenterDetailsForm(_state, center, bookingManager: AppState.Bookings,
                    reviewsFactory: c => new CenterReviews(c)));
                activeTab = 1;
                ShowActiveTab();
            }));
        }

        private void ShowActiveTab()
        {
            for (int i = 0; i < tabs.Length; i++)
            {
                tabs[i].ForeColor = (i == activeTab) ? Accent : White;
                tabs[i].Font = Px(14, i == activeTab);        // activeTab = -1 -> none is active
            }
            header.Invalidate();
        }

        // ---------------------------------------------------------------- body
        private void BuildBody()
        {
            body.Dock = DockStyle.Fill;
            body.BackColor = Bg;
            body.AutoScroll = true;

            body.Controls.Add(hero);

            MakeLabel(lblBook, "BOOK A", 80, true, White);
            lblBook.Location = new Point(34, 58);
            MakeLabel(lblService, "SERVICE", 80, true, Accent);
            lblService.Location = new Point(34, 142);
            MakeLabel(lblSub, "Vetted centers. Clear time and price. Live tracking.", 17, false, Muted);
            lblSub.Location = new Point(50, 242);
            body.Controls.Add(lblBook);
            body.Controls.Add(lblService);
            body.Controls.Add(lblSub);

            // finder card
            finder.SetBounds(40, 270, 481, 121);
            Label cap = new Label();
            MakeLabel(cap, "FIND A SERVICE CENTER", 11, true, Soft);
            cap.Location = new Point(20, 17);
            txtBrand.SetBounds(16, 45, 131, 36);
            txtBrand.Inner.PlaceholderText = "Brand";
            txtBrand.Inner.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                OnSearchClick(s, EventArgs.Empty);
            };
            txtModel.SetBounds(156, 45, 131, 36);
            txtModel.Inner.PlaceholderText = "Model";
            txtModel.Inner.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                OnSearchClick(s, EventArgs.Empty);
            };
            txtYear.SetBounds(296, 45, 91, 36);
            txtYear.Inner.PlaceholderText = "Year";
            txtYear.Inner.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                OnSearchClick(s, EventArgs.Empty);
            };
            RoundedButton search = new RoundedButton();
            search.Text = "Search";
            search.SetBounds(396, 45, 71, 36);
            search.Click += new EventHandler(OnSearchClick);
            MakeLabel(lblError, "", 11, false, Color.FromArgb(229, 72, 77));
            lblError.Location = new Point(18, 92);
            finder.Controls.Add(cap);
            finder.Controls.Add(txtBrand);
            finder.Controls.Add(txtModel);
            finder.Controls.Add(txtYear);
            finder.Controls.Add(search);
            finder.Controls.Add(lblError);
            body.Controls.Add(finder);

            body.Controls.Add(features);

            MakeLabel(lblBrowse, "BROWSE BY SERVICE", 36, true, White);
            body.Controls.Add(lblBrowse);

            categories.BackColor = Bg;
            categories.Padding = new Padding(0);
            string[] cats = { "Core Mechanical & Repair", "Maintenance Services", "Tires & Wheels",
                              "Inspection Services", "Washing & Detailing" };
            for (int i = 0; i < cats.Length; i++)
            {
                CategoryCard c = new CategoryCard(cats[i], i);
                c.Click += new EventHandler(OnCategoryClick);
                categories.Controls.Add(c);
            }
            body.Controls.Add(categories);
        }

        private void OnBodyResize(object? sender, EventArgs e)
        {
            int w = body.ClientSize.Width;
            hero.SetBounds(w - 704, 0, 704, 431);
            features.SetBounds(0, 431, w, 81);
            lblBrowse.Location = new Point(22, 535);
            categories.SetBounds(24, 591, Math.Max(300, w - 48), 260);
        }

        private void OnSearchClick(object? sender, EventArgs e)
        {
            if (txtBrand.Inner.Text.Trim().Length == 0) { lblError.Text = "Enter at least the brand."; return; }
            if (txtYear.Inner.Text.Trim().Length > 0)
            {
                int year;
                if (!int.TryParse(txtYear.Inner.Text, out year) || year < 1990 || year > DateTime.Now.Year + 1)
                { lblError.Text = "Year must be between 1990 and next year."; return; }
            }
            lblError.Text = "";
            OpenServiceCenters(txtBrand.Inner.Text.Trim());
        }

        private void OnCategoryClick(object? sender, EventArgs e)
        {
            OpenServiceCenters(category: ((CategoryCard)sender!).Title);
        }

        // ---------------------------------------------------------------- user / profile
        // Takes the name from Session.CurrentUser. The Login / Sign up pages must set it:
        //     Session.CurrentUser = theUser;   then call MainForm.RefreshUser()
        public void RefreshUser()
        {
            User? u = Session.CurrentUser;
            string first = "Guest";
            if (u != null && u.Name.Trim().Length > 0) first = u.Name.Trim().Split(' ')[0];
            userButton.HelloText = "Hello, " + first;
            userButton.Invalidate();

            if (u == null)
            {
                lblProfileName.Text = "You are not logged in";
                lblProfileEmail.Text = "-";
                lblProfilePhone.Text = "-";
                avatar.Letter = "?";
            }
            else
            {
                lblProfileName.Text = u.Name;
                lblProfileEmail.Text = u.Email;
                lblProfilePhone.Text = u.PhoneNumber;
                avatar.Letter = u.Name.Trim().Length > 0 ? u.Name.Trim().Substring(0, 1).ToUpper() : "?";
            }
            avatar.Invalidate();
            btnLogout.Visible = (u != null);
        }

        private void OnUserButtonClick(object? sender, EventArgs e)
        {
            if (!AppState.IsSignedIn)
            {
                ShowLoginForm();
                return;
            }

            CloseCurrentPage();

            RefreshUser();
            body.Visible = false;
            profilePanel.Visible = true;
            profilePanel.BringToFront();

            activeTab = -1;
            ShowActiveTab();
            header.SendToBack(); ;
        }

        public void ShowHome()
        {
            CloseCurrentPage();
            activeTab = 0;
            ShowActiveTab();

            profilePanel.Visible = false;
            body.Visible = true;
            body.BringToFront();
            header.SendToBack();
        }
        private Control? currentPage;

        private void ShowPage(Control page)
        {
            body.Visible = false;
            profilePanel.Visible = false;

            if (currentPage != null)
            {
                Controls.Remove(currentPage);
                currentPage.Dispose();
            }

            if (page is Form form)
            {
                form.TopLevel = false;
                form.FormBorderStyle = FormBorderStyle.None;
            }

            currentPage = page;
            page.Dock = DockStyle.Fill;
            Controls.Add(page);
            page.Visible = true;
            page.BringToFront();
            header.BringToFront();

            activeTab = -1;
            ShowActiveTab();
        }
        private void CloseCurrentPage()
        {
            if (currentPage != null)
            {
                Controls.Remove(currentPage);
                currentPage.Dispose();
                currentPage = null;
            }
        }
        private void OnLogoutClick(object? sender, EventArgs e)
        {
            AppState.SignOut();
            RefreshUser();
            activeTab = 0;
            ShowHome();
            ShowActiveTab();
        }

        private void BuildProfile()
        {
            profilePanel.Dock = DockStyle.Fill;
            profilePanel.BackColor = Bg;
            profilePanel.Visible = false;

            Label title = new Label();
            MakeLabel(title, "MY PROFILE", 36, true, White);
            title.Location = new Point(22, 40);
            profilePanel.Controls.Add(title);

            RoundedPanel card = new RoundedPanel();
            card.SetBounds(24, 120, 560, 330);
            profilePanel.Controls.Add(card);

            avatar.SetBounds(28, 28, 84, 84);
            card.Controls.Add(avatar);

            MakeLabel(lblProfileName, "", 22, true, White);
            lblProfileName.Location = new Point(130, 52);
            card.Controls.Add(lblProfileName);

            Label c1 = new Label(); MakeLabel(c1, "EMAIL", 11, true, Muted); c1.Location = new Point(28, 140);
            MakeLabel(lblProfileEmail, "", 16, false, White); lblProfileEmail.Location = new Point(28, 160);
            Label c2 = new Label(); MakeLabel(c2, "PHONE", 11, true, Muted); c2.Location = new Point(28, 204);
            MakeLabel(lblProfilePhone, "", 16, false, White); lblProfilePhone.Location = new Point(28, 224);
            card.Controls.Add(c1); card.Controls.Add(lblProfileEmail);
            card.Controls.Add(c2); card.Controls.Add(lblProfilePhone);

            btnLogout.Text = "Log out";
            btnLogout.SetBounds(28, 268, 120, 40);
            btnLogout.Click += new EventHandler(OnLogoutClick);
            card.Controls.Add(btnLogout);
        }

        // ---------------------------------------------------------------- helpers
        private static void MakeLabel(Label l, string text, float px, bool bold, Color color)
        {
            l.Text = text;
            l.Font = Px(px, bold);
            l.ForeColor = color;
            l.BackColor = Color.Transparent;
            l.AutoSize = true;
            l.Margin = new Padding(0);
            l.Padding = new Padding(0);
        }

        private static GraphicsPath RoundRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        private static Image? LoadImage(string name)
        {
            string path = Path.Combine(Application.StartupPath, "Images", name + ".png");
            return File.Exists(path) ? Image.FromFile(path) : null;
        }

        // =====================================================================
        //  CUSTOM CONTROLS
        // =====================================================================
        private class RoundedPanel : Panel
        {
            public Color Fill = Panel1;
            public Color Border = Line;
            public int Radius = 14;

            public RoundedPanel() { DoubleBuffered = true; ResizeRedraw = true; BackColor = Bg; }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.Clear(Parent is RoundedPanel rp ? rp.Fill : (Parent != null ? Parent.BackColor : Bg));
                using (GraphicsPath path = RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), Radius))
                using (SolidBrush fill = new SolidBrush(Fill))
                using (Pen pen = new Pen(Border))
                {
                    e.Graphics.FillPath(fill, path);
                    e.Graphics.DrawPath(pen, path);
                }
            }
        }

        private class InputBox : RoundedPanel
        {
            public TextBox Inner = new TextBox();
            public int LeftPadding = 12;

            public InputBox()
            {
                Fill = Panel2; Border = Color.FromArgb(34, 42, 70); Radius = 9;
                Inner.BorderStyle = BorderStyle.None;
                Inner.BackColor = Panel2;
                Inner.ForeColor = White;
                Inner.Font = Px(13, false);
                Controls.Add(Inner);
            }

            protected override void OnResize(EventArgs e)
            {
                base.OnResize(e);
                Inner.Left = LeftPadding;
                Inner.Width = Width - LeftPadding - 10;
                Inner.Top = (Height - Inner.Height) / 2;
            }
        }

        private class RoundedButton : Button
        {
            private bool hover;

            public RoundedButton()
            {
                FlatStyle = FlatStyle.Flat;
                FlatAppearance.BorderSize = 0;
                Cursor = Cursors.Hand;
                Font = Px(14, true);
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            }

            protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
            protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.Clear(Parent is RoundedPanel rp ? rp.Fill : Bg);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), 8))
                using (SolidBrush b = new SolidBrush(hover ? AccentHover : Accent))
                    g.FillPath(b, path);
                TextRenderer.DrawText(g, Text, Font, ClientRectangle, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            }
        }

        // The top-right button: "Hello, <name>" on top and "My Account" below. Click = open the profile page.
        private class UserButton : Control
        {
            public string HelloText = "Hello, Guest";
            private bool hover;

            public UserButton() { DoubleBuffered = true; Cursor = Cursors.Hand; }

            protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
            protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Panel1);
                if (hover)
                    using (GraphicsPath path = RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), 8))
                    using (SolidBrush b = new SolidBrush(Panel2))
                        g.FillPath(b, path);
                TextRenderer.DrawText(g, HelloText, Px(13, true), new Rectangle(10, 5, Width - 16, 20), White,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                TextRenderer.DrawText(g, "My Account", Px(11, false), new Rectangle(10, 24, Width - 16, 16), hover ? Accent : Muted,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
        }

        // blue circle with the first letter of the user's name
        private class AvatarControl : Control
        {
            public string Letter = "?";

            public AvatarControl() { DoubleBuffered = true; }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Panel1);
                using (SolidBrush b = new SolidBrush(Accent))
                    g.FillEllipse(b, 0, 0, Width - 1, Height - 1);
                TextRenderer.DrawText(g, Letter, Px(36, true), ClientRectangle, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        // "// CARVIXX": two blue slanted bars + bold text
        private class LogoControl : Control
        {
            public LogoControl() { DoubleBuffered = true; BackColor = Panel1; }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Panel1);
                using (SolidBrush b = new SolidBrush(Accent))
                {
                    g.FillPolygon(b, new Point[] { new Point(4, 28), new Point(11, 4), new Point(16, 4), new Point(9, 28) });
                    g.FillPolygon(b, new Point[] { new Point(14, 28), new Point(21, 4), new Point(26, 4), new Point(19, 28) });
                }
                using (Font f = Px(21, true))
                    TextRenderer.DrawText(g, "CARVIXX", f, new Point(30, 3), White);
            }
        }

        // photo on the right of the hero; "cover" scaling, no distortion
        private class HeroPicture : Control
        {
            private Image? image = LoadImage("home_hero");

            public HeroPicture() { DoubleBuffered = true; }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.Clear(Bg);
                if (image != null)
                {
                    float s = Math.Max((float)Width / image.Width, (float)Height / image.Height);
                    int w = (int)(image.Width * s), h = (int)(image.Height * s);
                    g.DrawImage(image, Width - w, (Height - h) / 2, w, h);
                }
                else
                {
                    using (LinearGradientBrush bg = new LinearGradientBrush(ClientRectangle, Bg, Color.FromArgb(24, 36, 70), 0f))
                        g.FillRectangle(bg, ClientRectangle);
                    TextRenderer.DrawText(g, "Put the car photo in Images\\home_hero.png", Px(14, false), ClientRectangle, Muted,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            }
        }

        // the three "Vetted centers / Fair pricing / Live tracking" columns
        private class FeatureStrip : Control
        {
            public FeatureStrip() { DoubleBuffered = true; }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Panel1);
                string[] items = { "Vetted centers", "Fair pricing", "Live tracking" };
                for (int i = 0; i < 3; i++)
                {
                    int cx = (int)(Width * (i * 2 + 1) / 6.0);
                    using (SolidBrush circle = new SolidBrush(Color.FromArgb(27, 42, 92)))
                        g.FillEllipse(circle, cx - 12, 7, 24, 24);
                    TextRenderer.DrawText(g, "✓", Px(12, true), new Rectangle(cx - 12, 7, 24, 24), Color.FromArgb(91, 134, 224),
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    TextRenderer.DrawText(g, items[i], Px(15, true), new Rectangle(cx - 150, 48, 300, 22), White,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            }
        }

        private class CategoryCard : Control
        {
            public string Title { get; private set; }
            private int index;
            private bool hover;
            private Image? image;

            public CategoryCard(string title, int index)
            {
                Title = title; this.index = index;
                Size = new Size(285, 100);
                Margin = new Padding(0, 0, 15, 15);
                Cursor = Cursors.Hand;
                DoubleBuffered = true;
                image = LoadImage("cat_" + index);
            }

            protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
            protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Bg);
                using (GraphicsPath path = RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), 6))
                {
                    g.SetClip(path);
                    if (image != null)
                    {
                        float s = Math.Max((float)Width / image.Width, (float)Height / image.Height);
                        int w = (int)(image.Width * s), h = (int)(image.Height * s);
                        g.DrawImage(image, (Width - w) / 2, 0, w, h);
                    }
                    else
                    {
                        using (LinearGradientBrush b = new LinearGradientBrush(ClientRectangle, Color.FromArgb(40, 60, 110), Bg, 45f))
                            g.FillRectangle(b, ClientRectangle);
                    }
                    using (LinearGradientBrush shade = new LinearGradientBrush(new Rectangle(0, 40, Width, 60),
                           Color.Transparent, Color.FromArgb(200, 0, 0, 0), 90f))
                        g.FillRectangle(shade, 0, 40, Width, 60);
                    g.ResetClip();
                    if (hover) using (Pen p = new Pen(Accent, 2)) g.DrawPath(p, path);
                }
                TextRenderer.DrawText(g, Title.ToUpper(), Px(13, true), new Point(10, 70), Color.White);
            }
        }
    }
}