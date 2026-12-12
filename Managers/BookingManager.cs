using Carvixx.Data;
using Carvixx.Enums;
using Carvixx.Models;

namespace Carvixx.Managers
{
    // TEMPORARY - only so your project compiles until Member 4 pushes the real BookingManager.
    // Do NOT commit this file. Delete it when Member 4's BookingManager arrives,
    // and make sure the real one has the same CreateBooking signature.
    public class BookingManager
    {
        private readonly ApplicationState state;
        public BookingManager(ApplicationState state) { this.state = state; }

        public Booking CreateBooking(User user, Vehicle vehicle, ServiceCenter center,
                                     List<Service> services, ServicePriority priority)
        {
            Booking b = new Booking
            {
                Id = Helpers.IdGenerator.GenerateId(state.Bookings, x => x.Id),
                UserId = user.Id,
                VehicleId = vehicle.Id,
                ServiceCenterId = center.Id,
                BookingDate = DateTime.Now,
                Status = BookingStatus.Pending
            };
            state.Bookings.Add(b);
            foreach (Service s in services)
                state.BookingServices.Add(new BookingService
                {
                    Id = Helpers.IdGenerator.GenerateId(state.BookingServices, x => x.Id),
                    BookingId = b.Id, ServiceId = s.Id, Priority = priority
                });
            return b;
        }
    }
}
