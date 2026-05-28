namespace Airbnb.Api.Configuration
{
    public sealed class CsvSeedOptions
    {
        public const string SectionName = "CsvSeed";

        public string ListingsPath { get; set; } = "../Data/listings.csv";

        public string UsersPath { get; set; } = "../Data/users.csv";
    }
}
