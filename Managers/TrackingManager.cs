using Carvixx.Enums;
using Carvixx.Models;

namespace Carvixx.Managers
{
    // Member 5: progress and stage text for a booking.
    public class TrackingManager
    {
        public int GetProgressPercentage(Booking? booking)
        {
            if (booking == null) return 0;

            switch (booking.Status)
            {
                case BookingStatus.Pending: return 25;
                case BookingStatus.Confirmed: return 50;
                case BookingStatus.InProgress: return 75;
                case BookingStatus.Completed: return 100;
                default: return 0;
            }
        }

        public string GetStageDescription(Booking? booking)
        {
            if (booking == null) return "No booking selected.";

            switch (booking.Status)
            {
                case BookingStatus.Pending: return "Waiting in the queue. Process it from My Bookings.";
                case BookingStatus.Confirmed: return "Booking confirmed. Waiting for the service bay.";
                case BookingStatus.InProgress: return "Technicians are working on your vehicle.";
                case BookingStatus.Completed: return "All services are done. Ready for payment and pickup.";
                default: return "Booking was cancelled.";
            }
        }
    }
}
