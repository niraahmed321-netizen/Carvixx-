using System.Drawing.Drawing2D;
using Carvixx.Enums;
using Carvixx.Helpers;

namespace Carvixx.Forms
{
    // Member 3: small UI kit for the Service Centers + Center Details pages.
    // (MainForm's own controls are private nested classes, so we cannot reuse them.)
    // Same colors / look as MainForm.
    internal static class Cx
    {
        public static readonly Color Bg = Color.FromArgb(8, 11, 20);
        public static readonly Color Panel1 = Color.FromArgb(15, 21, 37);
        public static readonly Color Panel2 = Color.FromArgb(25, 32, 58);
        public static readonly Color Deep = Color.FromArgb(18, 25, 46);
        public static readonly Color Line = Color.FromArgb(42, 51, 80);
        public static readonly Color Inner = Color.FromArgb(34, 42, 70);
        public static readonly Color Accent = Color.FromArgb(47, 107, 255);
        public static readonly Color AccentHover = Color.FromArgb(82, 134, 255);
        public static readonly Color White = Color.FromArgb(242, 245, 252);
        public static readonly Color Muted = Color.FromArgb(137, 144, 162);
        public static readonly Color Soft = Color.FromArgb(184, 191, 211);

        private static readonly Dictionary<string, Font> fonts = new Dictionary<string, Font>();
        private static readonly Dictionary<string, Image?> images = new Dictionary<string, Image?>();

        // Fonts are in PIXELS so the layout is identical on every screen (same as MainForm).
        public static Font Px(float px, bool bold)
        {
            string key = px + (bold ? "b" : "r");
            if (!fonts.TryGetValue(key, out Font? f))
            {
                f = new Font("Segoe UI", px * UiScale.Factor, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
                fonts[key] = f;
            }
            return f;
        }

        public static GraphicsPath RoundRect(Rectangle r, int radius)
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

        // Loads Images\<name>.png / .jpg / .jpeg next to the exe. Returns null when the file is missing.
        public static Image? LoadImage(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            if (images.TryGetValue(name, out Image? cached)) return cached;

            Image? result = null;
            foreach (string ext in new[] { ".png", ".jpg", ".jpeg" })
            {
                string path = Path.Combine(Application.StartupPath, "Images", name + ext);
                if (!File.Exists(path)) continue;
                using (FileStream fs = File.OpenRead(path))
                using (Image tmp = Image.FromStream(fs))
                    result = new Bitmap(tmp);          // copy, so the file is not locked
                break;
            }
            images[name] = result;
            return result;
        }

        // "cover" scaling: fills the rectangle, keeps the proportions, crops the extra.
        public static void DrawCover(Graphics g, Image img, Rectangle r)
        {
            GraphicsState st = g.Save();
            g.SetClip(r, CombineMode.Intersect);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            float s = Math.Max((float)r.Width / img.Width, (float)r.Height / img.Height);
            int w = (int)Math.Ceiling(img.Width * s), h = (int)Math.Ceiling(img.Height * s);
            g.DrawImage(img, r.X + (r.Width - w) / 2, r.Y + (r.Height - h) / 2, w, h);
            g.Restore(st);
        }

        public static Color ImportanceColor(ServiceImportance importance)
        {
            switch (importance)
            {
                case ServiceImportance.Critical: return Color.FromArgb(239, 68, 68);
                case ServiceImportance.High: return Color.FromArgb(249, 115, 22);
                case ServiceImportance.Medium: return Color.FromArgb(234, 179, 8);
                default: return Color.FromArgb(34, 197, 94);
            }
        }

        public static Color ParentFill(Control? parent)
        {
            if (parent is CxPanel p) return p.Fill;
            return parent != null ? parent.BackColor : Bg;
        }
    }

    // rounded card (same as MainForm.RoundedPanel)
    internal class CxPanel : Panel
    {
        public Color Fill = Cx.Panel1;
        public Color Border = Cx.Line;
        public int Radius = 14;

        public CxPanel() { DoubleBuffered = true; ResizeRedraw = true; BackColor = Cx.Bg; }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(Cx.ParentFill(Parent));
            using (GraphicsPath path = Cx.RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), Radius))
            using (SolidBrush fill = new SolidBrush(Fill))
            using (Pen pen = new Pen(Border))
            {
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(pen, path);
            }
        }
    }

    // Primary = blue button. Primary = false -> dark button (used for the not-selected priority buttons).
    internal class CxButton : Button
    {
        private bool hover;
        private bool primary = true;

        public bool Primary { get { return primary; } set { primary = value; Invalidate(); } }

        public CxButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            Font = Cx.Px(14, true);
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Cx.ParentFill(Parent));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color fill = primary ? (hover ? Cx.AccentHover : Cx.Accent)
                                 : (hover ? Color.FromArgb(34, 44, 78) : Cx.Panel2);
            using (GraphicsPath path = Cx.RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), 8))
            using (SolidBrush b = new SolidBrush(fill))
            {
                g.FillPath(b, path);
                if (!primary) using (Pen p = new Pen(Cx.Inner)) g.DrawPath(p, path);
            }
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
    }

    // checkbox row: blue rounded square with a tick + text
    internal class CxCheck : Control
    {
        private bool isChecked;
        public event EventHandler? CheckedChanged;

        public bool Checked
        {
            get { return isChecked; }
            set
            {
                if (isChecked == value) return;
                isChecked = value;
                Invalidate();
                CheckedChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public CxCheck() { DoubleBuffered = true; Cursor = Cursors.Hand; Font = Cx.Px(12, false); Size = new Size(390, 24); }

        protected override void OnClick(EventArgs e) { Checked = !Checked; base.OnClick(e); }
        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Cx.ParentFill(Parent));
            Rectangle box = new Rectangle(0, UiScale.P(3), UiScale.P(18), UiScale.P(18));
            using (GraphicsPath path = Cx.RoundRect(box, 4))
            using (SolidBrush b = new SolidBrush(isChecked ? Cx.Accent : Cx.Panel2))
            {
                g.FillPath(b, path);
                if (!isChecked) using (Pen p = new Pen(Cx.Line)) g.DrawPath(p, path);
            }
            if (isChecked)
                TextRenderer.DrawText(g, "✓", Cx.Px(12, true), box, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, Text, Font, new Rectangle(UiScale.P(28), 0, Width - UiScale.P(28), Height), Cx.White,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
        }
    }

    // colored importance label: Critical / High / Medium / Low
    internal class CxPill : Control
    {
        private readonly Color fill;

        public CxPill(string text, Color fill)
        {
            this.fill = fill;
            Text = text;
            Font = Cx.Px(11, true);
            DoubleBuffered = true;
            Size = new Size(TextRenderer.MeasureText(text, Font).Width + 22, 21);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Cx.ParentFill(Parent));
            using (GraphicsPath path = Cx.RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), 6))
            using (SolidBrush b = new SolidBrush(fill))
                g.FillPath(b, path);
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
    }

    // dropdown used for the Governorate / Make / Area filters.
    // Item 0 is the "All ..." item; SelectedValue is null for it.
    internal class CxCombo : CxPanel
    {
        private readonly ComboBox box = new ComboBox();
        private List<string> values = new List<string>();
        private string prefix = "";
        private bool suppress;

        public event EventHandler? SelectionChanged;

        public CxCombo()
        {
            Fill = Cx.Panel2; Border = Cx.Inner; Radius = 9;
            box.DropDownStyle = ComboBoxStyle.DropDownList;
            box.FlatStyle = FlatStyle.Flat;
            box.BackColor = Cx.Panel2;
            box.ForeColor = Cx.White;
            box.Font = Cx.Px(13, false);
            box.SelectedIndexChanged += new EventHandler(OnIndexChanged);
            Controls.Add(box);
        }

        public string? SelectedValue
        {
            get { return box.SelectedIndex <= 0 ? null : values[box.SelectedIndex - 1]; }
        }

        // allText: text of item 0 (e.g. "All Makes"). prefix: put before every value (e.g. "Governorate: ").
        public void SetOptions(string allText, IEnumerable<string> newValues, string? selected, string prefix = "")
        {
            suppress = true;
            this.prefix = prefix;
            values = newValues.ToList();
            box.Items.Clear();
            box.Items.Add(allText);
            foreach (string v in values) box.Items.Add(prefix + v);
            int index = selected == null ? -1 : values.FindIndex(v => string.Equals(v, selected, StringComparison.OrdinalIgnoreCase));
            box.SelectedIndex = index + 1;            // -1 -> 0 = the "All" item
            suppress = false;
        }

        private void OnIndexChanged(object? sender, EventArgs e)
        {
            if (!suppress) SelectionChanged?.Invoke(this, EventArgs.Empty);
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            box.Left = 8;
            box.Width = Math.Max(20, Width - 16);
            box.Top = (Height - box.Height) / 2;
        }
    }
}
