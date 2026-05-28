using System.Data;
using Microsoft.EntityFrameworkCore;

namespace Airbnb.Data
{
    public static class DatabaseBootstrapper
    {
        public static void EnsureSchema(AirbnbDbContext dbContext)
        {
            dbContext.Database.EnsureCreated();
            dbContext.Database.ExecuteSqlRaw("PRAGMA foreign_keys = ON;");

            EnsureColumn(dbContext, "Listings", "City", "\"City\" TEXT NOT NULL DEFAULT ''");
            EnsureColumn(dbContext, "Listings", "Description", "\"Description\" TEXT NOT NULL DEFAULT ''");
            EnsureColumn(dbContext, "Listings", "CreatedAtUtc", "\"CreatedAtUtc\" TEXT NOT NULL DEFAULT '1970-01-01T00:00:00.0000000Z'");
            EnsureColumn(dbContext, "Listings", "UpdatedAtUtc", "\"UpdatedAtUtc\" TEXT NOT NULL DEFAULT '1970-01-01T00:00:00.0000000Z'");

            dbContext.Database.ExecuteSqlRaw(
                """
                CREATE TABLE IF NOT EXISTS "ListingImages" (
                    "Id" INTEGER NOT NULL CONSTRAINT "PK_ListingImages" PRIMARY KEY AUTOINCREMENT,
                    "ListingId" INTEGER NOT NULL,
                    "FileName" TEXT NOT NULL,
                    "Url" TEXT NOT NULL,
                    "ContentType" TEXT NOT NULL,
                    "SizeInBytes" INTEGER NOT NULL,
                    "SortOrder" INTEGER NOT NULL DEFAULT 0,
                    "CreatedAtUtc" TEXT NOT NULL,
                    CONSTRAINT "FK_ListingImages_Listings_ListingId" FOREIGN KEY ("ListingId") REFERENCES "Listings" ("Id") ON DELETE CASCADE
                );
                """);

            dbContext.Database.ExecuteSqlRaw(
                "CREATE INDEX IF NOT EXISTS \"IX_ListingImages_ListingId\" ON \"ListingImages\" (\"ListingId\");");

            var now = DateTime.UtcNow.ToString("O");
            dbContext.Database.ExecuteSqlInterpolated(
                $"UPDATE \"Listings\" SET \"CreatedAtUtc\" = {now} WHERE \"CreatedAtUtc\" IS NULL OR \"CreatedAtUtc\" = '' OR \"CreatedAtUtc\" = '1970-01-01T00:00:00.0000000Z';");
            dbContext.Database.ExecuteSqlInterpolated(
                $"UPDATE \"Listings\" SET \"UpdatedAtUtc\" = {now} WHERE \"UpdatedAtUtc\" IS NULL OR \"UpdatedAtUtc\" = '' OR \"UpdatedAtUtc\" = '1970-01-01T00:00:00.0000000Z';");
        }

        private static void EnsureColumn(
            AirbnbDbContext dbContext,
            string tableName,
            string columnName,
            string columnDefinition)
        {
            if (ColumnExists(dbContext, tableName, columnName))
            {
                return;
            }

            var sql = $"ALTER TABLE \"{tableName}\" ADD COLUMN {columnDefinition};";
            dbContext.Database.ExecuteSqlRaw(sql);
        }

        private static bool ColumnExists(AirbnbDbContext dbContext, string tableName, string columnName)
        {
            var connection = dbContext.Database.GetDbConnection();
            var shouldClose = connection.State != ConnectionState.Open;

            if (shouldClose)
            {
                connection.Open();
            }

            try
            {
                using var command = connection.CreateCommand();
                command.CommandText = $"PRAGMA table_info(\"{tableName}\");";

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    if (string.Equals(reader["name"]?.ToString(), columnName, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }

                return false;
            }
            finally
            {
                if (shouldClose)
                {
                    connection.Close();
                }
            }
        }
    }
}
