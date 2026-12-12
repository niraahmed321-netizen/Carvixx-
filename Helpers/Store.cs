using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Carvixx.Data;
using Carvixx.Models;

namespace Carvixx.Helpers
{
    // Everything the app keeps between runs. The team's ApplicationState is saved as it is, next to
    // the two short lists the repo's models have no room for: the demo payments and the reward points.
    public class StoreData
    {
        // First run: the team's own seed data, so there is a demo account and one center to start with.
        public ApplicationState State { get; set; } = SeedData.Create();
        public List<Payment> Payments { get; set; } = new List<Payment>();
        public List<RewardEntry> Rewards { get; set; } = new List<RewardEntry>();
    }

    // One JSON file in %AppData%\Carvixx, so a second copy of the project never reads this one's data.
    public static class Store
    {
        private static readonly string Folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Carvixx");

        private static readonly string FilePath = Path.Combine(Folder, "data.json");

        public static StoreData Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    string json = File.ReadAllText(FilePath);
                    StoreData? loaded = JsonSerializer.Deserialize<StoreData>(json);

                    if (loaded != null && loaded.State != null && loaded.Payments != null && loaded.Rewards != null)
                        return loaded;
                }
            }
            catch (Exception)
            {
                // A damaged file must never stop the app: fall back to the seed data.
            }

            return new StoreData();
        }

        public static void Save(StoreData data)
        {
            try
            {
                Directory.CreateDirectory(Folder);
                string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(FilePath, json);
            }
            catch (Exception)
            {
                // Saving is best effort; the app keeps working in memory.
            }
        }

        public static string FileLocation => FilePath;
    }
}
