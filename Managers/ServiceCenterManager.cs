using System;
using System.Collections.Generic;
using System.Linq;
using Carvixx.Data;
using Carvixx.Models;

namespace Carvixx.Managers
{
    public class ServiceCenterManager
    {
        private readonly ApplicationState _state;

        public ServiceCenterManager(ApplicationState state)
        {
            _state = state;
        }

        public List<ServiceCenter> GetAllServiceCenters()
        {
            return _state.ServiceCenters;
        }

        public ServiceCenter? GetServiceCenterById(int id)
        {
            return _state.ServiceCenters
                .FirstOrDefault(center => center.Id == id);
        }

        public List<Service> GetServicesByCenterId(int centerId)
        {
            return _state.Services
                .Where(service => service.ServiceCenterId == centerId)
                .ToList();
        }

        public List<ServiceCenter> SearchServiceCentersByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return new List<ServiceCenter>();

            return _state.ServiceCenters
                .Where(center =>
                    !string.IsNullOrEmpty(center.Name) &&
                    center.Name.Contains(
                        name.Trim(),
                        StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public bool IsServiceCenterExists(int id)
        {
            return _state.ServiceCenters
                .Any(center => center.Id == id);
        }

        public double CalculateTotalPrice(IEnumerable<Service> services)
        {
            return services.Sum(service => service.Price);
        }

        public int CalculateTotalDuration(IEnumerable<Service> services)
        {
            return services.Sum(service => service.Duration);
        }
    }
}