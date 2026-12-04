using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;
using Carvixx.Models;

namespace Carvixx.Data
{
    public class ApplicationState
    {
        public List<User> Users { get; set; } = new List<User>();
        public List<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
        public List<ServiceCenter> ServiceCenters { get; set; } = new List<ServiceCenter>();
        public List<Service> Services { get; set; } = new List<Service>();
        public List<Booking> Bookings { get; set; } = new List<Booking>();
        public List<BookingService> BookingServices { get; set; } = new List<BookingService>();
        public List<Review> Reviews { get; set; } = new List<Review>();
        public List<Activity> Activities { get; set; } = new List<Activity>();
    }
}