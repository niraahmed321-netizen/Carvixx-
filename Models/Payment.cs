namespace Carvixx.Models
{
    // A demo payment. The team's Booking has no payment fields, so the payment is kept next to it
    // and joined by BookingId. No card number is ever stored: only the last 4 digits.
    public class Payment
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public int UserId { get; set; }
        public double Amount { get; set; }
        public string Method { get; set; } = "";
        public string Last4 { get; set; } = "";
        public System.DateTime PaidAt { get; set; }
    }
}
