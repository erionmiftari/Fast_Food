using System.Globalization;
using Airbnb.Data;
using Airbnb.Models;

namespace Airbnb.Services
{
    public enum ListingSortOption
    {
        IdAsc = 1,
        TitleAsc = 2,
        PriceAsc = 3,
        PriceDesc = 4
    }

    public class ListingStatistics
    {
        public int Count { get; set; }
        public double TotalPrice { get; set; }
        public double AveragePrice { get; set; }
        public double MinPrice { get; set; }
        public double MaxPrice { get; set; }
    }

    public class ListingService
    {
        private readonly IRepository<Listing> _repo;

        public ListingService(IRepository<Listing> repo)
        {
            _repo = repo;
        }

        public List<Listing> List(
            string? titleContains = null,
            string? cityContains = null,
            double? minPrice = null,
            double? maxPrice = null,
            ListingSortOption sort = ListingSortOption.IdAsc)
        {
            ListingValidation.ValidatePriceFilterRange(minPrice, maxPrice);

            var items = _repo.GetAll().AsEnumerable();

            if (!string.IsNullOrWhiteSpace(titleContains))
            {
                items = items.Where(x => (x.Title ?? "").Contains(titleContains, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(cityContains))
            {
                items = items.Where(x => (x.City ?? "").Contains(cityContains, StringComparison.OrdinalIgnoreCase));
            }

            if (minPrice.HasValue)
            {
                items = items.Where(x => x.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                items = items.Where(x => x.Price <= maxPrice.Value);
            }

            items = sort switch
            {
                ListingSortOption.TitleAsc => items.OrderBy(x => x.Title),
                ListingSortOption.PriceAsc => items.OrderBy(x => x.Price),
                ListingSortOption.PriceDesc => items.OrderByDescending(x => x.Price),
                _ => items.OrderBy(x => x.Id)
            };

            return items.ToList();
        }

        public ListingStatistics GetStatistics(
            string? titleContains = null,
            string? cityContains = null,
            double? minPrice = null,
            double? maxPrice = null)
        {
            var items = List(titleContains, cityContains, minPrice, maxPrice);
            if (items.Count == 0)
            {
                return new ListingStatistics();
            }

            return new ListingStatistics
            {
                Count = items.Count,
                TotalPrice = items.Sum(x => x.Price),
                AveragePrice = items.Average(x => x.Price),
                MinPrice = items.Min(x => x.Price),
                MaxPrice = items.Max(x => x.Price)
            };
        }

        public Listing? GetById(int id) => _repo.GetById(id);

        public Listing Add(
            string title,
            double price,
            int ownerId,
            string? city = null,
            string? description = null)
        {
            ListingValidation.ValidateTitle(title);
            ListingValidation.ValidatePrice(price);
            ListingValidation.ValidateOwnerId(ownerId);
            ListingValidation.ValidateCity(city);
            ListingValidation.ValidateDescription(description);

            title = title!.Trim();
            city = (city ?? "").Trim();
            description = (description ?? "").Trim();

            var all = _repo.GetAll();
            var nextId = all.Count == 0 ? 1 : all.Max(x => x.Id) + 1;
            var now = DateTime.UtcNow;

            var item = new Listing
            {
                Id = nextId,
                Title = title,
                Price = price,
                OwnerId = ownerId,
                City = city,
                Description = description,
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            };

            _repo.Add(item);
            _repo.Save();
            return item;
        }

        public bool TryAdd(string title, string priceRaw, string ownerIdRaw, out Listing? added, out string message)
        {
            added = null;
            message = "";

            try
            {
                if (!double.TryParse(priceRaw, NumberStyles.Float, CultureInfo.InvariantCulture, out var price))
                {
                    message = "Please enter a valid price.";
                    return false;
                }

                if (!int.TryParse(ownerIdRaw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var ownerId))
                {
                    message = "Please enter a valid OwnerId.";
                    return false;
                }

                added = Add(title, price, ownerId);
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }
        }

        public bool Update(
            int id,
            string title,
            double price,
            int ownerId,
            string? city = null,
            string? description = null)
        {
            ListingValidation.ValidateTitle(title);
            ListingValidation.ValidatePrice(price);
            ListingValidation.ValidateOwnerId(ownerId);
            ListingValidation.ValidateCity(city);
            ListingValidation.ValidateDescription(description);

            title = title!.Trim();
            city = (city ?? "").Trim();
            description = (description ?? "").Trim();

            var existing = _repo.GetById(id);
            if (existing == null)
            {
                return false;
            }

            var ok = _repo.Update(new Listing
            {
                Id = id,
                Title = title,
                Price = price,
                OwnerId = ownerId,
                City = city,
                Description = description,
                CreatedAtUtc = existing.CreatedAtUtc,
                UpdatedAtUtc = DateTime.UtcNow,
                Images = existing.Images
            });

            if (ok)
            {
                _repo.Save();
            }

            return ok;
        }

        public bool Delete(int id)
        {
            var ok = _repo.Delete(id);
            if (ok)
            {
                _repo.Save();
            }

            return ok;
        }

        public bool TryUpdate(int id, string title, string priceRaw, string ownerIdRaw, out string message)
        {
            message = "";

            try
            {
                if (!double.TryParse(priceRaw, NumberStyles.Float, CultureInfo.InvariantCulture, out var price))
                {
                    message = "Please enter a valid price.";
                    return false;
                }

                if (!int.TryParse(ownerIdRaw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var ownerId))
                {
                    message = "Please enter a valid OwnerId.";
                    return false;
                }

                var ok = Update(id, title, price, ownerId);
                message = ok ? "Listing updated successfully." : "Listing was not found.";
                return ok;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }
        }
    }
}
