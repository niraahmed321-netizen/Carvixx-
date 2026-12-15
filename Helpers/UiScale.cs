using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Carvixx.Helpers
{
    // One scale for the whole app.
    // Every page is drawn in design pixels (1264 x 800). When the screen's working area is smaller
    // than that, the same factor is applied to every form, so the whole UI shrinks as one picture:
    // nothing is clipped, nothing is left at the wrong size and no scrollbar is needed.
    public static class UiScale
    {
        public const int DesignWidth = 1264;
        public const int DesignHeight = 800;

        private const int Margin = 12;        // small gap, so the taskbar and the window edges stay visible
        private const int ChromeWidth = 16;   // border of the window, outside the client area
        private const int ChromeHeight = 46;  // border + title bar

        private static float factor = -1f;
        private static readonly ConditionalWeakTable<Form, object> applied = new ConditionalWeakTable<Form, object>();

        public static float Factor
        {
            get
            {
                if (factor < 0f) factor = Compute();
                return factor;
            }
        }

        private static float Compute()
        {
            Rectangle wa = Screen.PrimaryScreen != null
                ? Screen.PrimaryScreen.WorkingArea
                : new Rectangle(0, 0, DesignWidth, DesignHeight);

            float byWidth = (wa.Width - ChromeWidth - Margin * 2) / (float)DesignWidth;
            float byHeight = (wa.Height - ChromeHeight - Margin * 2) / (float)DesignHeight;
            float f = Math.Min(byWidth, byHeight);

            if (f > 1f) f = 1f;              // a big screen keeps the design size, it never grows past it
            if (f < 0.5f) f = 0.5f;          // stay readable on a very small screen
            return f;
        }

        public static bool IsApplied(Form form)
        {
            return applied.TryGetValue(form, out _);
        }

        // Design pixels -> screen pixels for layout code that runs after the form was scaled.
        public static int S(Form form, int value)
        {
            return IsApplied(form) ? P(value) : value;
        }

        // Design pixels -> screen pixels, for paint code (which only runs once the form is scaled).
        public static int P(int value)
        {
            return (int)Math.Round(value * Factor);
        }

        public static Point P(Point value)
        {
            return new Point(P(value.X), P(value.Y));
        }

        public static Size P(Size value)
        {
            return new Size(P(value.Width), P(value.Height));
        }

        // Scales every child of the form by the same factor and sets the client size to the scaled
        // design size. Call once per form, after its UI is built.
        public static void Apply(Form form)
        {
            if (form == null || IsApplied(form)) return;

            form.AutoScaleMode = AutoScaleMode.None;
            ScaleChildren(form, Factor);
            AttachHooks(form);

            applied.Add(form, new object());
            form.ClientSize = new Size(P(DesignWidth), P(DesignHeight));
            form.StartPosition = FormStartPosition.CenterScreen;
        }

        private static void ScaleChildren(Control parent, float f)
        {
            foreach (Control c in parent.Controls) ScaleTree(c, f);
        }

        // Scales one control and everything inside it by the same factor.
        private static void ScaleTree(Control c, float f)
        {
            Rectangle b = c.Bounds;
            c.Bounds = new Rectangle(Round(b.X * f), Round(b.Y * f), Round(b.Width * f), Round(b.Height * f));

            if (c.Margin != Padding.Empty)
                c.Margin = new Padding(Round(c.Margin.Left * f), Round(c.Margin.Top * f),
                                       Round(c.Margin.Right * f), Round(c.Margin.Bottom * f));
            if (c.Padding != Padding.Empty)
                c.Padding = new Padding(Round(c.Padding.Left * f), Round(c.Padding.Top * f),
                                        Round(c.Padding.Right * f), Round(c.Padding.Bottom * f));

            if (c is ScrollableControl sc)
            {
                sc.AutoScrollMargin = new Size(Round(sc.AutoScrollMargin.Width * f), Round(sc.AutoScrollMargin.Height * f));
                sc.AutoScrollMinSize = new Size(Round(sc.AutoScrollMinSize.Width * f), Round(sc.AutoScrollMinSize.Height * f));
            }

            foreach (Control child in c.Controls) ScaleTree(child, f);
        }

        // Controls that a page adds after it was scaled (a new card when a filter changes, a new
        // row when a booking is made) get the same factor, so they match the rest of the page.
        private static void AttachHooks(Control parent)
        {
            parent.ControlAdded -= OnControlAdded;
            parent.ControlAdded += OnControlAdded;
            foreach (Control c in parent.Controls) AttachHooks(c);
        }

        private static void OnControlAdded(object? sender, ControlEventArgs e)
        {
            Control? c = e.Control;
            if (c == null) return;

            if (c is Form form && IsApplied(form))
            {
                AttachHooks(c);                 // a page that was already scaled when it was built
                return;
            }

            ScaleTree(c, Factor);
            AttachHooks(c);
        }

        private static int Round(float value)
        {
            return (int)Math.Round(value);
        }
    }
}
