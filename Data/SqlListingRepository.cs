using Airbnb.Models;
using Microsoft.EntityFrameworkCore;

namespace Airbnb.Data
{
    public class SqlListingRepository : IRepository<Listing>
    {
        private readonly AirbnbDbContext _dbContext;

        public SqlListingRepository(AirbnbDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<Listing> GetAll() =>
            _dbContext.Listings
                .Include(x => x.Images)
                .AsNoTracking()
                .OrderByDescending(x => x.UpdatedAtUtc)
                .ThenBy(x => x.Id)
                .ToList()
                .Select(OrderImages)
                .ToList();

        public Listing? GetById(int id) =>
            _dbContext.Listings
                .Include(x => x.Images)
                .AsNoTracking()
                .FirstOrDefault(x => x.Id == id) is { } listing
                    ? OrderImages(listing)
                    : null;

        public void Add(Listing item)
        {
            _dbContext.Listings.Add(item);
        }

        public bool Update(Listing item)
        {
            var existing = _dbContext.Listings.FirstOrDefault(x => x.Id == item.Id);
            if (existing == null)
            {
                return false;
            }

            existing.Title = item.Title;
            existing.Price = item.Price;
            existing.OwnerId = item.OwnerId;
            existing.City = item.City;
            existing.Description = item.Description;
            existing.CreatedAtUtc = item.CreatedAtUtc;
            existing.UpdatedAtUtc = item.UpdatedAtUtc;
            return true;
        }

        public bool Delete(int id)
        {
            var existing = _dbContext.Listings.FirstOrDefault(x => x.Id == id);
            if (existing == null)
            {
                return false;
            }

            _dbContext.Listings.Remove(existing);
            return true;
        }

        public void Save()
        {
            _dbContext.SaveChanges();
        }

        private static Listing OrderImages(Listing listing)
        {
            listing.Images = listing.Images
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.Id)
                .ToList();

            return listing;
        }
    }
}
