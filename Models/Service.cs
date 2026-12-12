using Carvixx.Enums;

namespace Carvixx.Models
{
    // Replace Models/Service.cs  (only one new property: Importance)
    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public int Duration { get; set; }
        public int ServiceCenterId { get; set; }
        public ServiceImportance Importance { get; set; }      // NEW
    }
}
