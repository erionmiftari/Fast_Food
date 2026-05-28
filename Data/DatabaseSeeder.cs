using System.Globalization;
using Airbnb.Models;

namespace Airbnb.Data
{
    public static class DatabaseSeeder
    {
        public static void EnsureCreatedAndSeedFromCsv(
            AirbnbDbContext dbContext,
            string listingsCsvPath,
            string usersCsvPath)
        {
            if (!dbContext.Users.Any())
            {
                var users = LoadUsersFromCsv(usersCsvPath);
                if (users.Count > 0)
                {
                    dbContext.Users.AddRange(users);
                }
            }

            if (!dbContext.Listings.Any())
            {
                var listings = LoadListingsFromCsv(listingsCsvPath);
                if (listings.Count > 0)
                {
                    dbContext.Listings.AddRange(listings);
                }
            }

            dbContext.SaveChanges();
        }

        private static List<User> LoadUsersFromCsv(string filePath)
        {
            var users = new List<User>();
            if (!File.Exists(filePath))
            {
                return users;
            }

            foreach (var raw in File.ReadAllLines(filePath).Skip(1))
            {
                if (string.IsNullOrWhiteSpace(raw))
                {
                    continue;
                }

                var parts = CsvFileHelper.SplitCsvLine(raw);
                if (parts.Count < 3 || !int.TryParse(parts[0], out var id))
                {
                    continue;
                }

                users.Add(new User
                {
                    Id = id,
                    Username = CsvFileHelper.Unescape(parts[1]),
                    Password = CsvFileHelper.Unescape(parts[2])
                });
            }

            return users;
        }

        private static List<Listing> LoadListingsFromCsv(string filePath)
        {
            var listings = new List<Listing>();
            if (!File.Exists(filePath))
            {
                return listings;
            }

            foreach (var raw in File.ReadAllLines(filePath).Skip(1))
            {
                if (string.IsNullOrWhiteSpace(raw))
                {
                    continue;
                }

                var parts = CsvFileHelper.SplitCsvLine(raw);
                if (parts.Count < 4 || !int.TryParse(parts[0], out var id))
                {
                    continue;
                }

                if (!double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var price))
                {
                    continue;
                }

                if (!int.TryParse(parts[3], out var ownerId))
                {
                    continue;
                }

                listings.Add(new Listing
                {
                    Id = id,
                    Title = CsvFileHelper.Unescape(parts[1]),
                    Price = price,
                    OwnerId = ownerId,
                    City = parts.Count > 4 ? CsvFileHelper.Unescape(parts[4]) : "",
                    Description = parts.Count > 5 ? CsvFileHelper.Unescape(parts[5]) : "",
                    CreatedAtUtc = parts.Count > 6 && DateTime.TryParse(parts[6], out var createdAt)
                        ? DateTime.SpecifyKind(createdAt, DateTimeKind.Utc)
                        : DateTime.UtcNow,
                    UpdatedAtUtc = parts.Count > 7 && DateTime.TryParse(parts[7], out var updatedAt)
                        ? DateTime.SpecifyKind(updatedAt, DateTimeKind.Utc)
                        : DateTime.UtcNow
                });
            }

            return listings;
        }
    }
}
