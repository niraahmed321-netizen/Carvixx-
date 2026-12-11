using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Carvixx.Data;
using Carvixx.Managers;
using Carvixx.Models;

namespace Carvixx.Forms
{
    public partial class ServiceCentersForm : Form
    {
        private readonly ServiceCenterManager _manager;
        private readonly Action<ServiceCenter>? _onCenterSelected;

        private static readonly Color Bg = Color.FromArgb(8, 11, 20);
        private static readonly Color Panel1 = Color.FromArgb(15, 21, 37);
        private static readonly Color Panel2 = Color.FromArgb(25, 32, 58);
        private static readonly Color Line = Color.FromArgb(42, 51, 80);
        private static readonly Color Accent = Color.FromArgb(47, 107, 255);
        private static readonly Color White = Color.FromArgb(242, 245, 252);
        private static readonly Color Muted = Color.FromArgb(137, 144, 162);
        private static readonly Color Soft = Color.FromArgb(184, 191, 211);

        private RoundedPanel filterPanel = new RoundedPanel();
        private ComboBox makesCombo = new ComboBox();
        private ComboBox areasCombo = new ComboBox();
        private FlowLayoutPanel centersContainer = new FlowLayoutPanel();

        public ServiceCentersForm(ApplicationState state, Action<ServiceCenter>? onCenterSelected = null)
        {
            InitializeComponent();
            _manager = new ServiceCenterManager(state);
            _onCenterSelected = onCenterSelected;
            BuildUi();
        }

        private static Font Px(float px, bool bold) =>
            new Font("Segoe UI", px, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);

        private void BuildUi()
        {
            Text = "Service Centers";
            BackColor = Bg;
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            DoubleBuffered = true;

            Label title = new Label
            {
                Text = "SERVICE CENTERS",
                Font = Px(36, true),
                ForeColor = White,
                BackColor = Color.Transparent,
                Location = new Point(24, 124),
                AutoSize = true
            };

            Label subtitle = new Label
            {
                Text = "Find a trusted center and book your service online.",
                Font = Px(14, false),
                ForeColor = Muted,
                BackColor = Color.Transparent,
                Location = new Point(26, 170),
                AutoSize = true
            };

            filterPanel.Fill = Panel1;
            filterPanel.Border = Line;
            filterPanel.Radius = 12;
            filterPanel.Location = new Point(24, 204);
            filterPanel.Size = new Size(1216, 68);

            Label govLabel = new Label
            {
                Text = "Governorate: Cairo",
                Location = new Point(20, 24),
                AutoSize = true,
                Font = Px(13, false),
                ForeColor = Soft,
                BackColor = Color.Transparent
            };

            makesCombo = CreateComboBox("All Makes", 268, 17);
            areasCombo = CreateComboBox("All areas", 514, 17);

            filterPanel.Controls.Add(govLabel);
            filterPanel.Controls.Add(makesCombo);
            filterPanel.Controls.Add(areasCombo);

            centersContainer.Location = new Point(24, 292);
            centersContainer.Size = new Size(1216, 480);
            centersContainer.BackColor = Bg;
            centersContainer.AutoScroll = true;
            centersContainer.WrapContents = true;
            centersContainer.FlowDirection = FlowDirection.LeftToRight;
            centersContainer.Padding = new Padding(0);

            LoadCenters();

            Controls.Add(title);
            Controls.Add(subtitle);
            Controls.Add(filterPanel);
            Controls.Add(centersContainer);

            Resize += OnFormResize;
            OnFormResize(null, EventArgs.Empty);
        }

        private void OnFormResize(object? sender, EventArgs e)
        {
            int contentWidth = Math.Max(600, ClientSize.Width - 48);
            filterPanel.Width = contentWidth;
            centersContainer.Size = new Size(contentWidth, Math.Max(200, ClientSize.Height - 308));
        }

        private void LoadCenters()
        {
            centersContainer.Controls.Clear();

            var centers = _manager.GetAllServiceCenters();
            foreach (ServiceCenter center in centers)
            {
                ServiceCenterCard card = new ServiceCenterCard(center);
                card.MouseClick += OnCenterCardClick;
                centersContainer.Controls.Add(card);
            }
        }

        private void OnCenterCardClick(object? sender, MouseEventArgs e)
        {
            if (sender is ServiceCenterCard card)
                _onCenterSelected?.Invoke(card.Center);
        }

        private ComboBox CreateComboBox(string placeholder, int x, int y)
        {
            ComboBox combo = new ComboBox
            {
                Location = new Point(x, y),
                Size = new Size(224, 34),
                Font = Px(13, false),
                BackColor = Panel2,
                ForeColor = White,
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            combo.Items.Add(placeholder);
            combo.SelectedIndex = 0;

            return combo;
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

        private static GraphicsPath TopRoundRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddLine(r.Right, r.Bottom, r.X, r.Bottom);
            p.CloseFigure();
            return p;
        }

        private class RoundedPanel : Panel
        {
            public Color Fill = Panel1;
            public Color Border = Line;
            public int Radius = 12;

            public RoundedPanel()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
                BackColor = Bg;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.Clear(Parent != null ? Parent.BackColor : Bg);

                using GraphicsPath path = RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), Radius);
                using SolidBrush fill = new SolidBrush(Fill);
                using Pen pen = new Pen(Border);
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(pen, path);
            }
        }

        private class ServiceCenterCard : Control
        {
            public ServiceCenter Center { get; }
            private bool hover;

            public ServiceCenterCard(ServiceCenter center)
            {
                Center = center;
                Size = new Size(285, 244);
                Margin = new Padding(0, 0, 16, 16);
                Cursor = Cursors.Hand;
                DoubleBuffered = true;
            }

            protected override void OnMouseEnter(EventArgs e)
            {
                hover = true;
                Invalidate();
                base.OnMouseEnter(e);
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                hover = false;
                Invalidate();
                base.OnMouseLeave(e);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Bg);

                const int radius = 12;
                const int imageHeight = 132;

                using GraphicsPath cardPath = RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), radius);
                using (SolidBrush cardBg = new SolidBrush(Panel1))
                    g.FillPath(cardBg, cardPath);

                Rectangle imgRect = new Rectangle(1, 1, Width - 2, imageHeight);
                using (GraphicsPath imgClip = TopRoundRect(imgRect, radius - 1))
                {
                    g.SetClip(imgClip);
                    using (LinearGradientBrush placeholder = new LinearGradientBrush(
                        imgRect, Color.FromArgb(26, 36, 66), Panel1, 45f))
                    {
                        g.FillRectangle(placeholder, imgRect);
                    }
                    g.ResetClip();
                }

                using (Pen sep = new Pen(Line))
                    g.DrawLine(sep, 1, imageHeight, Width - 2, imageHeight);

                TextRenderer.DrawText(
                    g,
                    Center.Name ?? string.Empty,
                    Px(15, true),
                    new Rectangle(14, 144, Width - 28, 24),
                    White,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                using (SolidBrush pinBrush = new SolidBrush(Muted))
                    g.FillEllipse(pinBrush, 16, 179, 8, 8);

                TextRenderer.DrawText(
                    g,
                    Center.Address ?? string.Empty,
                    Px(12, false),
                    new Rectangle(29, 173, Width - 43, 20),
                    Muted,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                using Pen borderPen = new Pen(hover ? Accent : Line, hover ? 1.5f : 1f);
                g.DrawPath(borderPen, cardPath);
            }
        }
    }
}