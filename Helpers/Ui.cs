using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Carvixx.Helpers
{
    // Small factory helpers so every screen builds the same black/blue controls the same way.
    public static class Ui
    {
        public static Label L(Control parent, string text, int x, int y, float px = 13, bool bold = false,
                              Color? color = null, int w = 0, int h = 0,
                              ContentAlignment align = ContentAlignment.TopLeft)
        {
            Label label = new Label
            {
                Text = text,
                Left = x,
                Top = y,
                Font = Theme.F(px, bold),
                ForeColor = color ?? Theme.Ink,
                BackColor = Color.Transparent,
                TextAlign = align
            };

            if (w > 0)
            {
                label.AutoSize = false;
                label.Width = w;
                label.Height = h > 0 ? h : (int)(px * 1.6f);
            }
            else
            {
                label.AutoSize = true;
            }

            parent.Controls.Add(label);
            return label;
        }

        public static T Clickable<T>(T control, Action action) where T : Control
        {
            control.Cursor = Cursors.Hand;
            control.Click += (s, e) => action();
            return control;
        }

        // Makes the whole card clickable, including its labels and pictures.
        public static void ClickAll(Control control, Action action)
        {
            control.Cursor = Cursors.Hand;
            control.Click += (s, e) => action();

            foreach (Control child in control.Controls)
                ClickAll(child, action);
        }

        public static Card Chip(Control parent, string text, int x, int y, Color? fill = null,
                                Color? fore = null, float px = 11, Color? line = null)
        {
            Size size = TextRenderer.MeasureText(text, Theme.F(px));

            Card card = new Card
            {
                Radius = 6,
                Fill = fill ?? Theme.Bg,
                Line = line ?? Color.Transparent,
                Left = x,
                Top = y,
                Width = size.Width + 8,
                Height = (int)px + 11
            };

            L(card, text, 4, 5, px, false, fore ?? Theme.Ink);
            parent.Controls.Add(card);
            return card;
        }

        public static Card Circle(Control parent, int x, int y, int size, Color fill, string glyph, Color fore, float px = 13)
        {
            Card card = new Card
            {
                Radius = size / 2,
                Fill = fill,
                Line = Color.Transparent,
                Left = x,
                Top = y,
                Width = size,
                Height = size
            };

            L(card, glyph, 0, (size - (int)(px * 1.5f)) / 2, px, true, fore, size, (int)(px * 1.5f),
              ContentAlignment.TopCenter);

            parent.Controls.Add(card);
            return card;
        }

        public static PictureBox Pic(Control parent, string file, int x, int y, int w, int h)
        {
            PictureBox box = new PictureBox
            {
                Left = x,
                Top = y,
                Width = w,
                Height = h,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Image = Theme.Img(file)
            };

            parent.Controls.Add(box);
            return box;
        }

        public static ComboBox Combo(Control parent, int x, int y, int w, params string[] items)
        {
            ComboBox combo = new ComboBox
            {
                Left = x,
                Top = y,
                Width = w,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                Font = Theme.F(13),
                BackColor = Theme.Surface2,
                ForeColor = Theme.Ink
            };

            combo.Items.AddRange(items);
            if (items.Length > 0) combo.SelectedIndex = 0;

            parent.Controls.Add(combo);
            return combo;
        }

        // Rounded text box: a card with a borderless TextBox inside.
        public static TextBox Field(Control parent, int x, int y, int w, int h, string placeholder, bool password = false)
        {
            Card box = new Card
            {
                Radius = 10,
                Fill = Theme.Surface2,
                Line = Theme.Border,
                Left = x,
                Top = y,
                Width = w,
                Height = h
            };

            TextBox text = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Left = 12,
                Width = w - 24,
                Font = Theme.F(14),
                PlaceholderText = placeholder,
                BackColor = Theme.Surface2,
                ForeColor = Theme.Ink,
                UseSystemPasswordChar = password
            };

            box.Controls.Add(text);
            text.Top = (h - text.Height) / 2;
            parent.Controls.Add(box);
            return text;
        }

        public static RBtn Button(Control parent, string text, int x, int y, int w, int h, Action click,
                                  bool primary = true, int radius = 10)
        {
            RBtn button = new RBtn { Text = text, Left = x, Top = y, Width = w, Height = h, Radius = radius };

            if (!primary)
            {
                button.Fill = Theme.Surface2;
                button.Fore = Theme.Ink;
                button.Line = Theme.Border;
            }

            button.Click += (s, e) => click();
            parent.Controls.Add(button);
            return button;
        }

        public static CheckBox Check(Control parent, string text, int x, int y, bool on = false, float px = 13)
        {
            CheckBox box = new CheckBox
            {
                Text = text,
                Left = x,
                Top = y,
                AutoSize = true,
                Font = Theme.F(px),
                BackColor = Color.Transparent,
                ForeColor = Theme.Ink,
                Checked = on
            };

            parent.Controls.Add(box);
            return box;
        }

        // Dark themed read-only grid used by My Bookings, Tracking, Reviews and Rewards.
        public static DataGridView Grid(Control parent, int x, int y, int w, int h,
                                        params (string Key, string Head, int Weight)[] columns)
        {
            DataGridView grid = new DataGridView
            {
                Left = x,
                Top = y,
                Width = w,
                Height = h,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Theme.Surface,
                GridColor = Theme.Border,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = Theme.F(13),
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 36,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            };

            grid.RowTemplate.Height = 32;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Dark;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = Theme.F(12, true);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Dark;
            grid.DefaultCellStyle.BackColor = Theme.Surface;
            grid.DefaultCellStyle.ForeColor = Theme.Ink;
            grid.DefaultCellStyle.SelectionBackColor = Theme.BlueTint;
            grid.DefaultCellStyle.SelectionForeColor = Theme.Ink;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Theme.RowAlt;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = Theme.Ink;

            foreach ((string Key, string Head, int Weight) column in columns)
            {
                int index = grid.Columns.Add(column.Key, column.Head);
                grid.Columns[index].FillWeight = column.Weight;
                grid.Columns[index].SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            parent.Controls.Add(grid);
            return grid;
        }

        public static void Clear(Control host)
        {
            host.SuspendLayout();

            foreach (Control child in host.Controls.Cast<Control>().ToList())
            {
                host.Controls.Remove(child);
                child.Dispose();
            }

            host.ResumeLayout();
        }
    }

    // The dark brand column on the left of the sign up, login, car question and car check screens.
    public static class BrandPanel
    {
        public static Panel Create(Control parent, string line1, string line2, string subtitle1, string subtitle2)
        {
            Panel left = new Panel { Left = 0, Top = 0, Width = 600, Height = 800, BackColor = Theme.Dark };
            parent.Controls.Add(left);

            Card logoBox = new Card
            {
                Radius = 10,
                Fill = Theme.Surface,
                Line = Color.Transparent,
                Left = 48,
                Top = 44,
                Width = 184,
                Height = 48
            };

            Ui.L(logoBox, "CARVIXX", 18, 12, 22, true, Theme.Blue);
            left.Controls.Add(logoBox);

            Ui.L(left, line1, 48, 196, 34, true, Color.White, 520, 44);
            Ui.L(left, line2, 48, 240, 34, true, Theme.Blue, 520, 44);
            Ui.L(left, subtitle1, 48, 306, 14, false, Color.FromArgb(203, 213, 225), 500, 24);
            Ui.L(left, subtitle2, 48, 330, 14, false, Color.FromArgb(203, 213, 225), 500, 24);

            string[] selling =
            {
                "Vetted & certified service centers",
                "Same or next-day express booking",
                "Rewards points on every completed job"
            };

            for (int i = 0; i < selling.Length; i++)
            {
                Ui.Circle(left, 48, 386 + i * 40, 22, Theme.BlueTint, "\u2713", Theme.Blue, 12);
                Ui.L(left, selling[i], 82, 390 + i * 40, 13, false, Color.White);
            }

            Ui.Pic(left, "home_hero.png", 20, 560, 560, 225);
            return left;
        }
    }
}
