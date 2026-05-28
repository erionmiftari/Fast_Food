using Airbnb.Api.Configuration;
using Airbnb.Data;
using Airbnb.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Airbnb.Api.Services
{
    public sealed class ListingImageStorageService
    {
        private readonly AirbnbDbContext _dbContext;
        private readonly IWebHostEnvironment _environment;
        private readonly UploadOptions _uploadOptions;

        public ListingImageStorageService(
            AirbnbDbContext dbContext,
            IWebHostEnvironment environment,
            IOptions<UploadOptions> uploadOptions)
        {
            _dbContext = dbContext;
            _environment = environment;
            _uploadOptions = uploadOptions.Value;
        }

        public async Task<IReadOnlyList<ListingImage>> UploadAsync(
            Listing listing,
            IReadOnlyList<IFormFile> files,
            CancellationToken cancellationToken = default)
        {
            if (files.Count == 0)
            {
                throw new InvalidOperationException("Select at least one image before uploading.");
            }

            var existingCount = await _dbContext.ListingImages.CountAsync(x => x.ListingId == listing.Id, cancellationToken);
            if (existingCount + files.Count > _uploadOptions.MaxFilesPerListing)
            {
                throw new InvalidOperationException($"A listing can have up to {_uploadOptions.MaxFilesPerListing} images.");
            }

            var createdImages = new List<ListingImage>();
            var nextSortOrder = existingCount;
            var listingFolder = Path.Combine(GetUploadsRootPath(), listing.Id.ToString());
            Directory.CreateDirectory(listingFolder);

            foreach (var file in files)
            {
                ValidateFile(file);

                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                var fileName = $"{DateTime.UtcNow:yyyyMMddHHmmssfff}_{Guid.NewGuid():N}{extension}";
                var absolutePath = Path.Combine(listingFolder, fileName);

                await using (var stream = new FileStream(absolutePath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    await file.CopyToAsync(stream, cancellationToken);
                }

                nextSortOrder++;
                var image = new ListingImage
                {
                    ListingId = listing.Id,
                    FileName = fileName,
                    Url = BuildPublicUrl(listing.Id, fileName),
                    ContentType = file.ContentType,
                    SizeInBytes = file.Length,
                    SortOrder = nextSortOrder,
                    CreatedAtUtc = DateTime.UtcNow
                };

                createdImages.Add(image);
                _dbContext.ListingImages.Add(image);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return createdImages;
        }

        public async Task<bool> DeleteImageAsync(int listingId, int imageId, CancellationToken cancellationToken = default)
        {
            var image = await _dbContext.ListingImages.FirstOrDefaultAsync(
                x => x.Id == imageId && x.ListingId == listingId,
                cancellationToken);

            if (image == null)
            {
                return false;
            }

            DeleteFile(image);
            _dbContext.ListingImages.Remove(image);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }

        public Task DeleteAllAsync(IEnumerable<ListingImage> images)
        {
            foreach (var image in images)
            {
                DeleteFile(image);
            }

            return Task.CompletedTask;
        }

        private void ValidateFile(IFormFile file)
        {
            if (file.Length <= 0)
            {
                throw new InvalidOperationException($"The file '{file.FileName}' is empty.");
            }

            if (file.Length > _uploadOptions.MaxFileSizeBytes)
            {
                throw new InvalidOperationException(
                    $"The file '{file.FileName}' exceeds the {_uploadOptions.MaxFileSizeBytes / 1024 / 1024} MB limit.");
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_uploadOptions.AllowedExtensions.Contains(extension))
            {
                throw new InvalidOperationException(
                    $"The file '{file.FileName}' is not a supported image type.");
            }

            if (!file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"The file '{file.FileName}' is not a valid image.");
            }
        }

        private string GetUploadsRootPath()
        {
            var webRoot = _environment.WebRootPath;
            if (string.IsNullOrWhiteSpace(webRoot))
            {
                webRoot = Path.Combine(_environment.ContentRootPath, "wwwroot");
            }

            var relativeSegments = _uploadOptions.RelativeRoot
                .Split(['/', '\\'], StringSplitOptions.RemoveEmptyEntries);

            var absoluteRoot = Path.Combine(new[] { webRoot }.Concat(relativeSegments).ToArray());
            Directory.CreateDirectory(absoluteRoot);
            return absoluteRoot;
        }

        private string BuildPublicUrl(int listingId, string fileName)
        {
            var normalizedRoot = _uploadOptions.RelativeRoot
                .Replace('\\', '/')
                .Trim('/')
                .Trim();

            return $"/{normalizedRoot}/{listingId}/{fileName}";
        }

        private void DeleteFile(ListingImage image)
        {
            var relativeUrl = image.Url.Replace('/', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar);
            var webRoot = _environment.WebRootPath;
            if (string.IsNullOrWhiteSpace(webRoot))
            {
                webRoot = Path.Combine(_environment.ContentRootPath, "wwwroot");
            }

            var absolutePath = Path.Combine(webRoot, relativeUrl);
            if (File.Exists(absolutePath))
            {
                File.Delete(absolutePath);
            }
        }
    }
}
