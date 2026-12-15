using System;
using System.Collections.Generic;

namespace Carvixx.Helpers
{
    // The makes the seeded service centers work on, and the models sold under each make.
    // The Home page "Find a service center" card uses this for its Model dropdown: the brand
    // dropdown lists the makes that exist in ApplicationState.ServiceCenters, and the model
    // list is whatever this table has for the chosen make.
    public static class CarCatalog
    {
        private static readonly Dictionary<string, string[]> Models =
            new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            { "Audi", new[] { "A3", "A4", "A5", "A6", "A8", "Q3", "Q5", "Q7", "Q8", "e-tron" } },
            { "BMW", new[] { "1 Series", "2 Series", "3 Series", "4 Series", "5 Series", "7 Series",
                             "X1", "X3", "X5", "X6", "M3", "M5", "i4", "iX" } },
            { "Hyundai", new[] { "Accent", "Elantra", "Verna", "Creta", "i10", "i20",
                                 "Tucson", "Santa Fe", "Azera" } },
            { "Kia", new[] { "Picanto", "Rio", "Cerato", "K5", "Seltos", "Sportage", "Sorento", "Carnival" } },
            { "Mercedes-Benz", new[] { "A-Class", "C-Class", "E-Class", "S-Class", "CLA", "GLA", "GLC",
                                       "GLE", "G-Class", "Sprinter" } },
            { "MINI", new[] { "Cooper", "Cooper S", "Cooper Convertible", "Countryman", "Clubman", "JCW" } },
            { "Nissan", new[] { "Sunny", "Sentra", "Altima", "Kicks", "Juke", "Qashqai", "X-Trail", "Patrol" } },
            { "SEAT", new[] { "Ibiza", "Leon", "Arona", "Ateca", "Tarraco" } },
            { "Toyota", new[] { "Corolla", "Camry", "Yaris", "C-HR", "RAV4", "Fortuner", "Land Cruiser", "Hilux" } },
            { "Volkswagen", new[] { "Polo", "Golf", "Jetta", "Passat", "Tiguan", "Touareg", "ID.4" } }
        };

        // Models of one make, or an empty list when the make is not in the table.
        public static List<string> ModelsFor(string? brand)
        {
            List<string> list = new List<string>();
            if (string.IsNullOrWhiteSpace(brand)) return list;

            foreach (KeyValuePair<string, string[]> pair in Models)
                if (string.Equals(pair.Key, brand.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    list.AddRange(pair.Value);
                    break;
                }

            return list;
        }

        public static bool HasBrand(string? brand)
        {
            if (string.IsNullOrWhiteSpace(brand)) return false;
            foreach (KeyValuePair<string, string[]> pair in Models)
                if (string.Equals(pair.Key, brand.Trim(), StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }
    }
}
