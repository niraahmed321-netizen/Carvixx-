using System.Collections.Generic;

namespace Carvixx.Models
{
    // Replace Models/ServiceCenter.cs  (5 new properties at the bottom)
    public class ServiceCenter
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public double Rating { get; set; }

        public string Governorate { get; set; } = "";                 // NEW  e.g. "Cairo"
        public string Area { get; set; } = "";                        // NEW  e.g. "Heliopolis"
        public List<string> Brands { get; set; } = new List<string>(); // NEW  e.g. BMW, MINI
        public string WorkingHours { get; set; } = "";                // NEW  e.g. "Mon-Sat, 12:00 PM - 4:00 PM"
        public string ImageName { get; set; } = "";                   // NEW  file name inside Images\ (no extension)
    }
}
