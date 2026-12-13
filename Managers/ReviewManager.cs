using System.Collections.Generic;
using Carvixx.Data;
using Carvixx.Enums;
using Carvixx.Helpers;
using Carvixx.Models;

namespace Carvixx.Managers
{
    // Member 5: one review for each completed booking.
    public class ReviewManager
    {
        public bool HasReview(int bookingId)
        {
            foreach (Review review in AppState.Data.Reviews)
                if (review.BookingId == bookingId) return true;
            return false;
        }

        public bool Add(Booking? booking, int stars, string comment, out string error)
        {
            error = "";
            if (booking == null) error = "No booking selected.";
            else if (booking.Status != BookingStatus.Completed) error = "You can review only a completed booking.";
            else if (stars < 1 || stars > 5) error = "Stars must be from 1 to 5.";
            else if (HasReview(booking.Id)) error = "This booking already has a review.";
            if (error.Length > 0) return false;

            AppState.Data.Reviews.Add(new Review
            {
                Id = IdGenerator.GenerateId(AppState.Data.Reviews, r => r.Id),
                UserId = booking!.UserId,
                BookingId = booking.Id,
                Rating = stars,
                Comment = comment.Trim()
            });

            AppState.Save();
            return true;
        }

        // newest first
        public List<Review> ForCenter(int centerId)
        {
            List<Review> list = new List<Review>();
            foreach (Review review in AppState.Data.Reviews)
            {
                Booking? booking = AppState.Bookings.Find(review.BookingId);
                if (booking != null && booking.ServiceCenterId == centerId) list.Insert(0, review);
            }
            return list;
        }
    }
}
