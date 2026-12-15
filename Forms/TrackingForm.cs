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
    // Tracking (Part 5): progress of one booking, then payment and review.
    public class TrackingForm : Form
    {
        private readonly List<Booking> bookings;
        private readonly ComboBox cmbBooking;
        private readonly Label lblStatus, lblStage, lblTotal, lblReceipt;
        private readonly Panel fill;
        private readonly RBtn btnAdvance, btnPay, btnReview;
        private readonly ComboBox cmbMethod, cmbStars;
        private readonly TextBox txtCard, txtExpiry, txtCvv, txtComment;

        public TrackingForm()
        {
            ClientSize = new Size(1264, 800);
            BackColor = Theme.Bg;
            ForeColor = Theme.Ink;
            Font = Theme.F(13);
            FormBorderStyle = FormBorderStyle.None;
            AutoScroll = true;

            bookings = AppState.Bookings.ActiveFor(AppState.CurrentUserId);

            Ui.L(this, "TRACKING", 24, 28, 34, true, Theme.Ink);
            Ui.L(this, "Follow your booking, pay and rate the service.", 24, 88, 14, false, Theme.Muted);

            Card top = new Card { Left = 24, Top = 124, Width = 1199, Height = 180 };
            Controls.Add(top);
            cmbBooking = Ui.Combo(top, 20, 20, 500);
            btnAdvance = Ui.Button(top, "Advance progress", 989, 14, 190, 40, Advance);
            lblStatus = Ui.L(top, "", 20, 70, 20, true, Theme.Blue, 1100, 30);
            lblStage = Ui.L(top, "", 20, 104, 13, false, Theme.Muted, 1100, 22);
            Panel track = new Panel { Left = 20, Top = 142, Width = 1159, Height = 14, BackColor = Theme.Surface2 };
            fill = new Panel { Height = 14, BackColor = Theme.Blue };
            track.Controls.Add(fill);
            top.Controls.Add(track);

            Card pay = new Card { Left = 24, Top = 320, Width = 590, Height = 440 };
            Controls.Add(pay);
            Ui.L(pay, "PAYMENT (DEMO)", 20, 18, 18, true);
            lblTotal = Ui.L(pay, "", 20, 52, 16, true, Theme.Green, 540, 26);
            cmbMethod = Ui.Combo(pay, 20, 90, 200, "Cash", "Visa");
            txtCard = Ui.Field(pay, 20, 132, 550, 40, "Card number (16 digits)");
            txtExpiry = Ui.Field(pay, 20, 182, 270, 40, "MM/YY");
            txtCvv = Ui.Field(pay, 300, 182, 270, 40, "CVV", true);
            btnPay = Ui.Button(pay, "Pay", 20, 234, 550, 40, Pay);
            lblReceipt = Ui.L(pay, "", 20, 286, 12, false, Theme.Muted, 550, 145);

            Card rate = new Card { Left = 633, Top = 320, Width = 590, Height = 440 };
            Controls.Add(rate);
            Ui.L(rate, "REVIEW", 20, 18, 18, true);
            cmbStars = Ui.Combo(rate, 20, 60, 200, "5 stars", "4 stars", "3 stars", "2 stars", "1 star");
            txtComment = Ui.Field(rate, 20, 104, 550, 40, "Comment (optional)");
            btnReview = Ui.Button(rate, "Submit review", 20, 156, 550, 40, SubmitReview);

            foreach (Booking booking in bookings)
                cmbBooking.Items.Add("#" + booking.Id + "  |  " + AppState.Bookings.CenterName(booking)
                                     + "  |  " + Fmt.ShortDate(booking.BookingDate));
            cmbBooking.SelectedIndexChanged += (s, e) => RefreshView();
            cmbMethod.SelectedIndexChanged += (s, e) => RefreshView();
            if (bookings.Count > 0) cmbBooking.SelectedIndex = bookings.Count - 1;

            RefreshView();
            AutoScrollMinSize = new Size(0, 780);
        }

        private Booking? Selected
        {
            get { return cmbBooking.SelectedIndex < 0 ? null : bookings[cmbBooking.SelectedIndex]; }
        }

        private void RefreshView()
        {
            Booking? booking = Selected;
            lblStatus.Text = booking == null ? "No bookings yet" : booking.Status.ToString();
            lblStage.Text = AppState.Tracking.GetStageDescription(booking);
            fill.Width = 1159 * AppState.Tracking.GetProgressPercentage(booking) / 100;

            btnAdvance.Enabled = booking != null && (booking.Status == BookingStatus.Confirmed
                                                     || booking.Status == BookingStatus.InProgress);
            btnPay.Enabled = AppState.Payment.CanPay(booking, out _);
            btnReview.Enabled = booking != null && booking.Status == BookingStatus.Completed
                                && !AppState.Review.HasReview(booking.Id);

            bool visa = cmbMethod.Text == "Visa";
            txtCard.Enabled = txtExpiry.Enabled = txtCvv.Enabled = visa;

            lblTotal.Text = booking == null ? "" : "Total: " + Fmt.Money(AppState.Bookings.TotalPrice(booking));
            lblReceipt.Text = AppState.Payment.Receipt(booking);
        }

        private void Advance()
        {
            if (Selected == null) return;
            AppState.Bookings.Advance(Selected);
            RefreshView();
        }

        private void Pay()
        {
            Booking? booking = Selected;
            if (!AppState.Payment.Pay(booking, cmbMethod.Text == "Visa", txtCard.Text, txtExpiry.Text,
                                      txtCvv.Text, out string error))
            {
                MessageBox.Show(error, "Payment");
                return;
            }

            int points = AppState.Reward.Award(booking!, AppState.Bookings.TotalPrice(booking));
            txtCard.Clear();
            txtExpiry.Clear();
            txtCvv.Clear();
            RefreshView();
            MessageBox.Show("Payment done. You earned " + points + " points.", "Payment");
        }

        private void SubmitReview()
        {
            int stars = 5 - cmbStars.SelectedIndex;
            if (!AppState.Review.Add(Selected, stars, txtComment.Text, out string error))
            {
                MessageBox.Show(error, "Review");
                return;
            }

            txtComment.Clear();
            RefreshView();
            MessageBox.Show("Thanks for your review!", "Review");
        }
    }
}
