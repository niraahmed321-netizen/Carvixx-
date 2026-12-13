using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Carvixx.Data;
using Carvixx.Enums;
using Carvixx.Helpers;
using Carvixx.Models;

namespace Carvixx.Managers
{
    // Member 5: demo payment. Card numbers are never saved, only the last 4 digits.
    public class PaymentManager
    {
        public Payment? Find(int bookingId)
        {
            foreach (Payment payment in AppState.Payments)
                if (payment.BookingId == bookingId) return payment;
            return null;
        }

        public bool CanPay(Booking? booking, out string reason)
        {
            reason = "";
            if (booking == null) reason = "No booking selected.";
            else if (booking.Status != BookingStatus.Completed) reason = "Payment opens when the booking is Completed.";
            else if (Find(booking.Id) != null) reason = "This booking has already been paid.";
            return reason.Length == 0;
        }

        public bool ValidateVisa(string card, string expiry, string cvv, out string error)
        {
            error = "";
            Match date = Regex.Match(expiry.Trim(), @"^(0[1-9]|1[0-2])/(\d{2})$");

            if (!Regex.IsMatch(card.Replace(" ", ""), @"^\d{16}$")) error = "Card number must be exactly 16 digits.";
            else if (!date.Success) error = "Expiry must be in MM/YY format.";
            else if (new DateTime(2000 + int.Parse(date.Groups[2].Value), int.Parse(date.Groups[1].Value), 1)
                     .AddMonths(1) <= DateTime.Today) error = "This card has expired.";
            else if (!Regex.IsMatch(cvv.Trim(), @"^\d{3}$")) error = "CVV must be 3 digits.";

            return error.Length == 0;
        }

        public bool Pay(Booking? booking, bool visa, string card, string expiry, string cvv, out string error)
        {
            if (!CanPay(booking, out error)) return false;
            if (visa && !ValidateVisa(card, expiry, cvv, out error)) return false;

            string digits = card.Replace(" ", "");

            AppState.Payments.Add(new Payment
            {
                Id = IdGenerator.GenerateId(AppState.Payments, p => p.Id),
                BookingId = booking!.Id,
                UserId = booking.UserId,
                Amount = AppState.Bookings.TotalPrice(booking),
                Method = visa ? "Visa" : "Cash",
                Last4 = visa ? digits.Substring(digits.Length - 4) : "",
                PaidAt = DateTime.Now
            });

            // a paid booking must not be undone
            AppState.Bookings.ClearHistory();
            AppState.Save();
            return true;
        }

        public string Receipt(Booking? booking)
        {
            Payment? payment = booking == null ? null : Find(booking.Id);
            if (booking == null || payment == null) return "";

            StringBuilder text = new StringBuilder();
            text.AppendLine("CARVIXX - DEMO RECEIPT");
            text.AppendLine("Receipt #: " + payment.Id + "     Booking #: " + booking.Id);
            text.AppendLine("Date: " + Fmt.ShortDateTime(payment.PaidAt));
            text.AppendLine("Customer: " + AppState.Bookings.CustomerName(booking));
            text.AppendLine("Vehicle: " + AppState.Bookings.VehicleText(booking));
            text.AppendLine("Services: " + AppState.Bookings.ServiceNames(booking));
            text.AppendLine("Method: " + payment.Method + (payment.Last4.Length > 0 ? " (****" + payment.Last4 + ")" : ""));
            text.AppendLine("TOTAL PAID: " + Fmt.Money(payment.Amount));
            return text.ToString();
        }
    }
}
