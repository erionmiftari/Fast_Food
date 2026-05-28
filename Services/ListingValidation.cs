namespace Airbnb.Services
{
    internal static class ListingValidation
    {
        public static void ValidateTitle(string? title)
        {
            var normalizedTitle = title?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(normalizedTitle))
            {
                throw new ArgumentException("Title is required.");
            }

            if (normalizedTitle.Length > 200)
            {
                throw new ArgumentException("Title cannot be longer than 200 characters.");
            }
        }

        public static void ValidatePrice(double price)
        {
            if (price <= 0)
            {
                throw new ArgumentException("Price must be greater than zero.");
            }
        }

        public static void ValidateOwnerId(int ownerId)
        {
            if (ownerId <= 0)
            {
                throw new ArgumentException("OwnerId must be a positive number.");
            }
        }

        public static void ValidateCity(string? city)
        {
            var normalizedCity = city?.Trim() ?? "";
            if (normalizedCity.Length > 120)
            {
                throw new ArgumentException("City cannot be longer than 120 characters.");
            }
        }

        public static void ValidateDescription(string? description)
        {
            var normalizedDescription = description?.Trim() ?? "";
            if (normalizedDescription.Length > 2_000)
            {
                throw new ArgumentException("Description cannot be longer than 2000 characters.");
            }
        }

        public static void ValidatePriceFilterRange(double? minPrice, double? maxPrice)
        {
            if (minPrice.HasValue && maxPrice.HasValue && minPrice.Value > maxPrice.Value)
            {
                throw new ArgumentException("Minimum price cannot be greater than maximum price.");
            }
        }
    }
}
