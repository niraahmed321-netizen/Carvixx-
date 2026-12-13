using System.Drawing;
using System.Windows.Forms;
using Carvixx.Data;
using Carvixx.DataStructures;
using Carvixx.Helpers;
using Carvixx.Models;

namespace Carvixx.Forms
{
    // Rewards (Part 5): total points and recent activity, newest first.
    public class RewardsForm : Form
    {
        public RewardsForm()
        {
            ClientSize = new Size(1264, 800);
            BackColor = Theme.Bg;
            ForeColor = Theme.Ink;
            Font = Theme.F(13);
            FormBorderStyle = FormBorderStyle.None;
            AutoScroll = true;

            int userId = AppState.CurrentUserId;

            Ui.L(this, "REWARDS", 24, 28, 34, true, Theme.Ink);
            Ui.L(this, "1 point for every 10 EGP you pay.", 24, 76, 14, false, Theme.Muted);

            Card total = new Card { Left = 24, Top = 112, Width = 1199, Height = 110 };
            Controls.Add(total);
            Ui.L(total, AppState.Reward.TotalPoints(userId).ToString(), 24, 16, 46, true, Theme.Blue);
            Ui.L(total, "total points", 26, 76, 13, false, Theme.Muted);

            DataGridView grid = Ui.Grid(this, 24, 240, 1199, 460,
                ("date", "Date", 120),
                ("booking", "Booking", 80),
                ("center", "Center", 200),
                ("points", "Points", 80));

            for (Node<RewardEntry>? node = AppState.Reward.Recent(userId).Head; node != null; node = node.Next)
            {
                RewardEntry entry = node.Data;
                Booking? booking = AppState.Bookings.Find(entry.BookingId);
                grid.Rows.Add(Fmt.ShortDateTime(entry.CreatedAt), entry.BookingId,
                              AppState.Bookings.CenterName(booking), "+" + entry.Points);
            }

            AutoScrollMinSize = new Size(0, 720);
        }
    }
}
