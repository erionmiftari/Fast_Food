using System;

namespace Airbnb.Models
{
    public class Message
    {
        public int Id { get; set; }
        public string FromUserId { get; set; } = string.Empty;
        public string ToOwnerId { get; set; } = string.Empty;
        public int ListingId { get; set; }
        public string MessageText { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
