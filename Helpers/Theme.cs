using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

namespace Carvixx.Helpers
{
    // Carvixx palette: black and blue. Near-black backgrounds, slightly lighter blue-black cards, blue accents.
    public static class Theme
    {
        public static readonly Color Blue = Color.FromArgb(45, 108, 240);       // main accent
        public static readonly Color BlueSoft = Color.FromArgb(30, 52, 105);    // disabled buttons
        public static readonly Color Ink = Color.FromArgb(240, 244, 252);       // main text (light on dark)
        public static readonly Color Dark = Color.FromArgb(3, 5, 10);           // darkest fill: side panels
        public static readonly Color Bg = Color.FromArgb(8, 11, 20);            // page background
        public static readonly Color Surface = Color.FromArgb(15, 21, 36);      // cards and header
        public static readonly Color Surface2 = Color.FromArgb(24, 33, 56);     // inputs, buttons, chips on cards
        public static readonly Color Border = Color.FromArgb(40, 53, 84);
        public static readonly Color Muted = Color.FromArgb(150, 163, 190);
        public static readonly Color Green = Color.FromArgb(34, 197, 94);
        public static readonly Color Red = Color.FromArgb(248, 113, 113);
        public static readonly Color Amber = Color.FromArgb(251, 191, 36);
        public static readonly Color BlueTint = Color.FromArgb(20, 40, 92);     // circles behind blue icons
        public static readonly Color RowAlt = Color.FromArgb(19, 27, 46);       // alternating grid rows

        // Segoe UI ships with Windows.
        public static Font F(float px, bool bold = false)
        {
            return new Font("Segoe UI", px * UiScale.Factor, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
        }

        private static readonly Dictionary<string, Image?> cache = new Dictionary<string, Image?>();

        // Loads an image from Images\ next to the executable (the team's folder), or from Assets\ if
        // the project still keeps its own pictures there. Returns null when the file is missing.
        public static Image? Img(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            if (cache.TryGetValue(name, out Image? cached)) return cached;

            string path = Path.Combine(AppContext.BaseDirectory, "Images", name);
            if (!File.Exists(path)) path = Path.Combine(AppContext.BaseDirectory, "Assets", name);

            Image? loaded = null;
            try
            {
                if (File.Exists(path)) loaded = Image.FromFile(path);
            }
            catch (Exception)
            {
                loaded = null;
            }

            cache[name] = loaded;
            return loaded;
        }

        public static GraphicsPath Round(RectangleF r, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = Math.Max(radius * 2, 0.1f);
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // Draws the image so it fills the destination completely (like CSS object-fit: cover).
        public static void DrawCover(Graphics g, Image image, Rectangle dest)
        {
            float sourceRatio = (float)image.Width / image.Height;
            float destRatio = (float)dest.Width / dest.Height;
            RectangleF source;

            if (sourceRatio > destRatio)
            {
                float w = image.Height * destRatio;
                source = new RectangleF((image.Width - w) / 2, 0, w, image.Height);
            }
            else
            {
                float h = image.Width / destRatio;
                source = new RectangleF(0, (image.Height - h) / 2, image.Width, h);
            }

            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(image, dest, source.X, source.Y, source.Width, source.Height, GraphicsUnit.Pixel);
        }
    }

    // Rounded card with a border, and an optional picture on top.
    public class Card : Panel
    {
        public int Radius = 18;
        public Color Fill = Theme.Surface;
        public Color Line = Theme.Border;
        public Image? Picture;
        public int TopHeight;
        public bool Overlay;

        public Card()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using GraphicsPath path = Theme.Round(new RectangleF(0, 0, Width - 1, Height - 1), Radius);
            using (SolidBrush brush = new SolidBrush(Fill))
                g.FillPath(brush, path);

            if (TopHeight > 0)
            {
                GraphicsState state = g.Save();
                g.SetClip(path);
                g.IntersectClip(new Rectangle(0, 0, Width, UiScale.P(TopHeight)));

                if (Picture != null)
                {
                    Theme.DrawCover(g, Picture, new Rectangle(0, 0, Width, UiScale.P(TopHeight)));
                }
                else
                {
                    using SolidBrush brush = new SolidBrush(Theme.Surface2);
                    g.FillRectangle(brush, 0, 0, Width, TopHeight);
                }

                if (Overlay)
                {
                    using LinearGradientBrush shade = new LinearGradientBrush(
                        new Rectangle(0, 0, Width, TopHeight + 1),
                        Color.FromArgb(20, 0, 0, 0), Color.FromArgb(200, 0, 0, 0), 90f);
                    g.FillRectangle(shade, 0, 0, Width, TopHeight);
                }

                g.Restore(state);
            }

            if (Line.A > 0)
            {
                using Pen pen = new Pen(Line);
                g.DrawPath(pen, path);
            }
        }
    }

    // Rounded flat button.
    public class RBtn : Control
    {
        public Color Fill = Theme.Blue;
        public Color Fore = Color.White;
        public Color Line = Color.Empty;
        public int Radius = 10;

        private bool hot;

        public RBtn()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Height = 40;
            Font = Theme.F(13, true);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            hot = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hot = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color fill = !Enabled ? Theme.BlueSoft : hot ? ControlPaint.Dark(Fill, 0.05f) : Fill;

            using GraphicsPath path = Theme.Round(new RectangleF(0, 0, Width - 1, Height - 1), Radius);
            using (SolidBrush brush = new SolidBrush(fill))
                g.FillPath(brush, path);

            if (Line != Color.Empty)
            {
                using Pen pen = new Pen(Line);
                g.DrawPath(pen, path);
            }

            StringFormat format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            using SolidBrush text = new SolidBrush(Fore);
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.DrawString(Text, Font, text, new RectangleF(0, 0, Width, Height), format);
        }
    }
}
