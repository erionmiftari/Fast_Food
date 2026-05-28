namespace Airbnb.Models
{
    public class Listing
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public double Price { get; set; }
        public int OwnerId { get; set; }
        public string City { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
        public List<ListingImage> Images { get; set; } = new();
    }
}
