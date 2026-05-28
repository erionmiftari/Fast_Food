namespace Airbnb.Models
{
    public class ListingImage
    {
        public int Id { get; set; }
        public int ListingId { get; set; }
        public string FileName { get; set; } = "";
        public string Url { get; set; } = "";
        public string ContentType { get; set; } = "";
        public long SizeInBytes { get; set; }
        public int SortOrder { get; set; }
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public Listing? Listing { get; set; }
    }
}
