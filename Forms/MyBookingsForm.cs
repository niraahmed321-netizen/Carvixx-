using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Carvixx.Data;
using Carvixx.Enums;
using Carvixx.Helpers;
using Carvixx.Models;

namespace Carvixx.Forms
{
    // My Bookings (Part 4): the booking table, the search, the two "process next" buttons that serve
    // the queues, cancel, undo and redo. Undo and redo restore the real status of the record.
    public class MyBookingsForm : Form
    {
        private readonly DataGridView grid;
        private readonly Label lblSummary;
        private readonly Label lblQueues;
        private readonly TextBox txtSearch;
        private readonly ComboBox cmbSort;

        public MyBookingsForm()
        {
            ClientSize = new Size(1264, 800);
            BackColor = Theme.Bg;
            ForeColor = Theme.Ink;
            Font = Theme.F(13);
            FormBorderStyle = FormBorderStyle.None;
            AutoScroll = true;

            Ui.L(this, "MY BOOKINGS", 24, 28, 34, true, Theme.Ink);
            lblSummary = Ui.L(this, "", 24, 76, 14, false, Theme.Muted);

            Card bar = new Card { Radius = 18, Left = 24, Top = 112, Width = 1199, Height = 64 };
            Controls.Add(bar);

            txtSearch = Ui.Field(bar, 12, 12, 250, 40, "Search booking, car, center");
            cmbSort = Ui.Combo(bar, 274, 18, 160, "Newest first", "Oldest first", "Status", "Priority", "Center");

            Ui.Button(bar, "Process next express", 446, 12, 190, 40, ProcessExpress, true, 10);
            Ui.Button(bar, "Process next standard", 646, 12, 200, 40, ProcessStandard, true, 10);
            Ui.Button(bar, "Cancel", 856, 12, 90, 40, CancelSelected, false, 10);
            Ui.Button(bar, "Undo", 956, 12, 110, 40, Undo, false, 10);
            Ui.Button(bar, "Redo", 1076, 12, 110, 40, Redo, false, 10);

            grid = Ui.Grid(this, 24, 196, 1199, 420,
                ("id", "Booking", 70),
                ("customer", "Customer", 110),
                ("vehicle", "Vehicle", 130),
                ("center", "Center", 140),
                ("services", "Services", 180),
                ("date", "Date", 90),
                ("priority", "Priority", 80),
                ("time", "Est. time", 80),
                ("status", "Status", 90));

            lblQueues = Ui.L(this, "", 24, 632, 12, false, Theme.Muted, 1199, 60);

            txtSearch.TextChanged += (s, e) => RefreshView();
            cmbSort.SelectedIndexChanged += (s, e) => RefreshView();

            RefreshView();
            AutoScrollMinSize = new Size(0, 760);
        }

        private void RefreshView()
        {
            List<Booking> list = AppState.Bookings.Search(AppState.CurrentUserId, txtSearch.Text);
            list = AppState.Bookings.Sort(list, cmbSort.Text);

            grid.Rows.Clear();

            foreach (Booking booking in list)
            {
                grid.Rows.Add(
                    booking.Id,
                    AppState.Bookings.CustomerName(booking),
                    AppState.Bookings.VehicleText(booking),
                    AppState.Bookings.CenterName(booking),
                    AppState.Bookings.ServiceSummary(booking),
                    Fmt.ShortDate(booking.BookingDate),
                    AppState.Bookings.PriorityOf(booking),
                    Fmt.TimeText(AppState.Bookings.TotalMinutes(booking)),
                    booking.Status);
            }

            lblSummary.Text = list.Count + (list.Count == 1 ? " booking" : " bookings")
                              + "   |   Waiting: " + AppState.Bookings.StandardCount + " standard, "
                              + AppState.Bookings.ExpressCount + " express"
                              + "   |   Completed: " + AppState.Bookings.CountByStatus(BookingStatus.Completed)
                              + "   |   Cancelled: " + AppState.Bookings.CountByStatus(BookingStatus.Cancelled);

            lblQueues.Text =
                "Queues: Normal bookings wait in the standard queue (first in, first out). High and Emergency wait "
                + "in the priority queue (Emergency first, then High, and first in, first out inside the same priority)."
                + Environment.NewLine
                + "Undo stack: " + AppState.Bookings.UndoStack.Count + " step(s)   |   Redo stack: "
                + AppState.Bookings.RedoStack.Count + " step(s). Undo and redo restore the real booking status and put "
                + "the booking back in, or take it out of, its queue.";
        }

        private void ProcessExpress()
        {
            Booking? booking = AppState.Bookings.ProcessNextExpress();

            if (booking == null)
            {
                MessageBox.Show("The express queue is empty. High and Emergency bookings wait there.", "Queue");
                return;
            }

            MessageBox.Show("Confirmed " + booking.Id + " for " + AppState.Bookings.CustomerName(booking)
                            + " from the express queue.", "Queue");
            RefreshView();
        }

        private void ProcessStandard()
        {
            Booking? booking = AppState.Bookings.ProcessNextStandard();

            if (booking == null)
            {
                MessageBox.Show("The standard queue is empty. Normal bookings wait there.", "Queue");
                return;
            }

            MessageBox.Show("Confirmed " + booking.Id + " for " + AppState.Bookings.CustomerName(booking)
                            + " from the standard queue.", "Queue");
            RefreshView();
        }

        private int SelectedBookingId()
        {
            if (grid.CurrentRow == null) return 0;

            object? value = grid.CurrentRow.Cells[0].Value;

            if (value == null) return 0;

            if (!int.TryParse(value.ToString(), out int id)) return 0;

            return id;
        }

        private void CancelSelected()
        {
            int id = SelectedBookingId();

            if (id == 0)
            {
                MessageBox.Show("Select a booking in the table first.", "Cancel");
                return;
            }

            Booking? booking = AppState.Bookings.Find(id);

            if (booking == null)
            {
                RefreshView();
                return;
            }

            if (MessageBox.Show("Cancel booking " + booking.Id + "?", "Cancel",
                                MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            if (!AppState.Bookings.Cancel(id))
                MessageBox.Show("Only a pending or confirmed booking can be cancelled.", "Cancel");

            RefreshView();
        }

        private void Undo()
        {
            string? text = AppState.Bookings.Undo();

            MessageBox.Show(text == null ? "Nothing to undo." : "Undone: " + text, "Undo");
            RefreshView();
        }

        private void Redo()
        {
            string? text = AppState.Bookings.Redo();

            MessageBox.Show(text == null ? "Nothing to redo." : "Redone: " + text, "Redo");
            RefreshView();
        }
    }
}
