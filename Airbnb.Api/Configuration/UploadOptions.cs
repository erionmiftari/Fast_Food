namespace Airbnb.Api.Configuration
{
    public class UploadOptions
    {
        public const string SectionName = "Uploads";

        public string RelativeRoot { get; set; } = "uploads/listings";
        public long MaxFileSizeBytes { get; set; } = 5 * 1024 * 1024;
        public int MaxFilesPerListing { get; set; } = 8;
        public string[] AllowedExtensions { get; set; } = [".jpg", ".jpeg", ".png", ".webp"];
    }
}
