using System.Drawing.Drawing2D;
using Carvixx.Data;
using Carvixx.Helpers;
using Carvixx.Managers;
using Carvixx.Models;

namespace Carvixx.Forms
{
    // Member 3: "Service Centers" page (preview page 6).
    // Filters (governorate / make / area) + a grid of center cards.
    // The page does not open anything itself: it raises CenterSelected and MainForm shows the details page.
    public partial class ServiceCentersForm : Form
    {
        private readonly ServiceCenterManager manager;
        private string searchText = "";
        private string? category;          // chosen on the Home page

        public event Action<ServiceCenter>? CenterSelected;

        private Label lblTitle = new Label();
        private Label lblSub = new Label();
        private Label lblEmpty = new Label();
        private CxPanel filterCard = new CxPanel();
        private CxCombo cmbGovernorate = new CxCombo();
        private CxCombo cmbBrand = new CxCombo();
        private CxCombo cmbArea = new CxCombo();
        private FlowLayoutPanel cards = new FlowLayoutPanel();

        // Same signature MainForm already uses:  new ServiceCentersForm(_state, OpenCenterDetails)
        // initialBrand: what the user typed in the Home page "Brand" box (can be omitted).
        public ServiceCentersForm(ApplicationState state, Action<ServiceCenter> openCenter, string? initialBrand = null,
                                  string? category = null)
        {
            manager = new ServiceCenterManager(state);
            CenterSelected += openCenter;

            TopLevel = false;                       // so MainForm can put it inside itself
            FormBorderStyle = FormBorderStyle.None;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Cx.Bg;
            AutoScroll = true;
            DoubleBuffered = true;

            BuildUi();
            FillFilters(initialBrand);
            SetCategory(category);
            ApplyFilters();
            Resize += new EventHandler(OnPageResize);
            OnPageResize(null, EventArgs.Empty);
        }

        // ---------------------------------------------------------------- build
        private void BuildUi()
        {
            MakeLabel(lblTitle, "SERVICE CENTERS", 36, true, Cx.White);
            lblTitle.Location = new Point(24, 24);
            MakeLabel(lblSub, "Find a trusted center and book your service online.", 15, false, Cx.Muted);
            lblSub.Location = new Point(24, 84);
            Controls.Add(lblTitle);
            Controls.Add(lblSub);

            filterCard.Radius = 14;
            cmbGovernorate.SetBounds(16, 16, 245, 37);
            cmbBrand.SetBounds(276, 16, 221, 37);
            cmbArea.SetBounds(512, 16, 221, 37);
            filterCard.Controls.Add(cmbGovernorate);
            filterCard.Controls.Add(cmbBrand);
            filterCard.Controls.Add(cmbArea);
            Controls.Add(filterCard);

            cmbGovernorate.SelectionChanged += new EventHandler(OnGovernorateChanged);
            cmbBrand.SelectionChanged += new EventHandler(OnFilterChanged);
            cmbArea.SelectionChanged += new EventHandler(OnFilterChanged);

            cards.BackColor = Cx.Bg;
            cards.Margin = new Padding(0);
            cards.Padding = new Padding(0);
            cards.WrapContents = true;
            cards.FlowDirection = FlowDirection.LeftToRight;
            cards.AutoSize = true;
            cards.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Controls.Add(cards);

            MakeLabel(lblEmpty, "No service centers match your filters.", 15, false, Cx.Muted);
            lblEmpty.Visible = false;
            Controls.Add(lblEmpty);
        }

        private void FillFilters(string? initialBrand)
        {
            // Governorate starts on Cairo (as in the preview) when it exists
            string? gov = manager.GetGovernorates().FirstOrDefault(g => g == "Cairo");
            cmbGovernorate.SetOptions("All governorates", manager.GetGovernorates(), gov, "Governorate: ");
            cmbArea.SetOptions("All areas", manager.GetAreas(gov), null);

            // brand typed on the Home page: select it if it is a known make, otherwise use it as search words
            string? brandToSelect = null;
            if (!string.IsNullOrWhiteSpace(initialBrand))
            {
                brandToSelect = manager.GetBrands().FirstOrDefault(b => string.Equals(b, initialBrand.Trim(), StringComparison.OrdinalIgnoreCase));
                if (brandToSelect == null) searchText = initialBrand.Trim();
            }
            cmbBrand.SetOptions("All Makes", manager.GetBrands(), brandToSelect);

            if (searchText.Length > 0)
            {
                lblSub.Text = "Results for \"" + searchText + "\"";
                cmbGovernorate.SetOptions("All governorates", manager.GetGovernorates(), null, "Governorate: ");
                cmbArea.SetOptions("All areas", manager.GetAreas(null), null);
            }
        }

        // ---------------------------------------------------------------- filtering
        private void SetCategory(string? chosen)
        {
            if (chosen == null) return;

            // the Home card uses a shorter title than the service list
            category = chosen == "Washing & Detailing" ? "Car Care & Enhancement" : chosen;
            lblSub.Text = "Centers offering: " + chosen;

            // show every governorate
            cmbGovernorate.SetOptions("All governorates", manager.GetGovernorates(), null, "Governorate: ");
            cmbArea.SetOptions("All areas", manager.GetAreas(null), null);
        }

        private void OnGovernorateChanged(object? sender, EventArgs e)
        {
            // the areas list depends on the governorate
            cmbArea.SetOptions("All areas", manager.GetAreas(cmbGovernorate.SelectedValue), null);
            ApplyFilters();
        }

        private void OnFilterChanged(object? sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            List<ServiceCenter> list = manager.Filter(cmbGovernorate.SelectedValue, cmbBrand.SelectedValue,
                                                      cmbArea.SelectedValue, searchText);
            if (category != null)
                list = list.Where(c => manager.GetServices(c.Id)
                                              .Any(s => Carvixx.Helpers.ServiceCatalog.CategoryOf(s.Name) == category))
                           .ToList();
            cards.SuspendLayout();
            while (cards.Controls.Count > 0)
            {
                Control old = cards.Controls[0];
                cards.Controls.RemoveAt(0);
                old.Dispose();
            }
            foreach (ServiceCenter c in list)
            {
                CenterCard card = new CenterCard(c);
                card.Click += new EventHandler(OnCardClick);
                cards.Controls.Add(card);
            }
            cards.ResumeLayout(true);
            lblEmpty.Visible = (list.Count == 0);
        }

        private void OnCardClick(object? sender, EventArgs e)
        {
            CenterSelected?.Invoke(((CenterCard)sender!).Center);
        }

        // ---------------------------------------------------------------- layout
        private void OnPageResize(object? sender, EventArgs e)
        {
            int w = Math.Max(UiScale.S(this, 400), ClientSize.Width);
            filterCard.SetBounds(UiScale.S(this, 24), UiScale.S(this, 118), w - UiScale.S(this, 48), UiScale.S(this, 70));
            cards.MaximumSize = new Size(w - UiScale.S(this, 48), 0);
            cards.Location = new Point(UiScale.S(this, 24), UiScale.S(this, 212));
            lblEmpty.Location = new Point(UiScale.S(this, 24), UiScale.S(this, 220));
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
        //  one center card: photo, name, area, make chips
        // =====================================================================
        private class CenterCard : Control
        {
            public ServiceCenter Center { get; private set; }
            private bool hover;
            private Image? image;

            public CenterCard(ServiceCenter center)
            {
                Center = center;
                Size = new Size(289, 225);
                Margin = new Padding(0, 0, 20, 15);
                Cursor = Cursors.Hand;
                DoubleBuffered = true;
                image = Cx.LoadImage(center.ImageName);
            }

            protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
            protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Cx.Bg);
                Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
                Rectangle photo = new Rectangle(0, 0, Width, UiScale.P(126));

                using (GraphicsPath path = Cx.RoundRect(r, 14))
                {
                    using (SolidBrush fill = new SolidBrush(Cx.Panel1)) g.FillPath(fill, path);

                    GraphicsState st = g.Save();
                    g.SetClip(path, CombineMode.Intersect);
                    if (image != null)
                        Cx.DrawCover(g, image, photo);
                    else
                    {
                        using (LinearGradientBrush b = new LinearGradientBrush(photo, Color.FromArgb(40, 60, 110), Cx.Bg, 45f))
                            g.FillRectangle(b, photo);
                        TextRenderer.DrawText(g, Center.Name, Cx.Px(14, true), photo, Cx.Soft,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
                    }
                    g.Restore(st);

                    using (Pen pen = new Pen(hover ? Cx.Accent : Cx.Line, hover ? 2 : 1)) g.DrawPath(pen, path);
                }

                TextRenderer.DrawText(g, Center.Name, Cx.Px(14, true), new Rectangle(UiScale.P(12), UiScale.P(136), Width - UiScale.P(24), UiScale.P(20)), Cx.White,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
                TextRenderer.DrawText(g, "◉ " + Center.Area, Cx.Px(12, false), new Rectangle(UiScale.P(12), UiScale.P(160), Width - UiScale.P(24), UiScale.P(18)), Cx.Muted,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);

                // make chips: as many as fit, then "+N"
                int x = UiScale.P(12);
                for (int i = 0; i < Center.Brands.Count; i++)
                {
                    string text = Center.Brands[i];
                    int w = TextRenderer.MeasureText(text, Cx.Px(11, false)).Width + UiScale.P(20);
                    bool last = (i == Center.Brands.Count - 1);
                    if (x + w > Width - UiScale.P(12) - (last ? 0 : UiScale.P(40)))
                    {
                        text = "+" + (Center.Brands.Count - i);
                        w = TextRenderer.MeasureText(text, Cx.Px(11, false)).Width + UiScale.P(20);
                        DrawChip(g, text, x, w);
                        break;
                    }
                    DrawChip(g, text, x, w);
                    x += w + UiScale.P(6);
                }
            }

            private static void DrawChip(Graphics g, string text, int x, int w)
            {
                Rectangle chip = new Rectangle(x, UiScale.P(187), w, UiScale.P(24));
                using (GraphicsPath p = Cx.RoundRect(chip, 6))
                using (SolidBrush b = new SolidBrush(Color.FromArgb(28, 36, 66)))
                    g.FillPath(b, p);
                TextRenderer.DrawText(g, text, Cx.Px(11, false), chip, Cx.Soft,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            }
        }
    }
}
