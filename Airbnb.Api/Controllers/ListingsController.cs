using Airbnb.Api.Services;
using Airbnb.Models;
using Airbnb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json.Serialization;

namespace Airbnb.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ListingsController : ControllerBase
    {
        private readonly ListingService _listingService;
        private readonly ListingImageStorageService _listingImageStorageService;

        public ListingsController(
            ListingService listingService,
            ListingImageStorageService listingImageStorageService)
        {
            _listingService = listingService;
            _listingImageStorageService = listingImageStorageService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<ListingResponse>> GetAll(
            [FromQuery] string? title = null,
            [FromQuery] string? city = null,
            [FromQuery] double? minPrice = null,
            [FromQuery] double? maxPrice = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] string? order = null)
        {
            try
            {
                var sort = MapSortOption(sortBy, order);
                var items = _listingService.List(title, city, minPrice, maxPrice, sort);
                items = ApplyDescendingSortIfNeeded(items, sortBy, order);
                return Ok(items.Select(MapListing));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id:int}")]
        public ActionResult<ListingResponse> GetById(int id)
        {
            try
            {
                var item = _listingService.GetById(id);
                if (item == null)
                {
                    return NotFound(new { message = $"Listing with id {id} was not found." });
                }

                return Ok(MapListing(item));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize]
        [HttpPost]
        public ActionResult<ListingResponse> Create([FromBody] ListingRequest request)
        {
            try
            {
                if (!TryGetCurrentUserId(out var currentUserId))
                {
                    return Unauthorized(new { message = "Your session is missing or invalid. Please sign in again." });
                }

                var created = _listingService.Add(
                    request.Title,
                    request.Price,
                    currentUserId,
                    request.City,
                    request.Description);

                return CreatedAtAction(nameof(GetById), new { id = created.Id }, MapListing(created));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize]
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] ListingUpdateRequest request)
        {
            try
            {
                if (!TryGetCurrentUserId(out var currentUserId))
                {
                    return Unauthorized(new { message = "Your session is missing or invalid. Please sign in again." });
                }

                if (request.Id != 0 && request.Id != id)
                {
                    return BadRequest(new { message = "Body id must match the route id." });
                }

                var existing = _listingService.GetById(id);
                if (existing == null)
                {
                    return NotFound(new { message = $"Listing with id {id} was not found." });
                }

                if (existing.OwnerId != currentUserId)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new { message = "You are not allowed to edit this listing." });
                }

                var updated = _listingService.Update(
                    id,
                    request.Title,
                    request.Price,
                    existing.OwnerId,
                    request.City,
                    request.Description);

                if (!updated)
                {
                    return NotFound(new { message = $"Listing with id {id} was not found." });
                }

                var item = _listingService.GetById(id);
                return Ok(MapListing(item!));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            try
            {
                if (!TryGetCurrentUserId(out var currentUserId))
                {
                    return Unauthorized(new { message = "Your session is missing or invalid. Please sign in again." });
                }

                var existing = _listingService.GetById(id);
                if (existing == null)
                {
                    return NotFound(new { message = $"Listing with id {id} was not found." });
                }

                if (existing.OwnerId != currentUserId)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new { message = "You are not allowed to delete this listing." });
                }

                await _listingImageStorageService.DeleteAllAsync(existing.Images);

                var deleted = _listingService.Delete(id);
                if (!deleted)
                {
                    return NotFound(new { message = $"Listing with id {id} was not found." });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize]
        [HttpPost("{id:int}/images")]
        [RequestSizeLimit(25 * 1024 * 1024)]
        public async Task<IActionResult> UploadImages(
            int id,
            [FromForm] List<IFormFile> files,
            CancellationToken cancellationToken)
        {
            try
            {
                if (!TryGetCurrentUserId(out var currentUserId))
                {
                    return Unauthorized(new { message = "Your session is missing or invalid. Please sign in again." });
                }

                var existing = _listingService.GetById(id);
                if (existing == null)
                {
                    return NotFound(new { message = $"Listing with id {id} was not found." });
                }

                if (existing.OwnerId != currentUserId)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new { message = "You are not allowed to upload images for this listing." });
                }

                var uploadedImages = await _listingImageStorageService.UploadAsync(existing, files, cancellationToken);
                var refreshed = _listingService.GetById(id);

                return Ok(new
                {
                    message = $"{uploadedImages.Count} image(s) uploaded successfully.",
                    uploadedImages = uploadedImages.Select(MapImage),
                    listing = refreshed == null ? null : MapListing(refreshed)
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize]
        [HttpDelete("{listingId:int}/images/{imageId:int}")]
        public async Task<IActionResult> DeleteImage(
            int listingId,
            int imageId,
            CancellationToken cancellationToken)
        {
            try
            {
                if (!TryGetCurrentUserId(out var currentUserId))
                {
                    return Unauthorized(new { message = "Your session is missing or invalid. Please sign in again." });
                }

                var existing = _listingService.GetById(listingId);
                if (existing == null)
                {
                    return NotFound(new { message = $"Listing with id {listingId} was not found." });
                }

                if (existing.OwnerId != currentUserId)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new { message = "You are not allowed to remove images from this listing." });
                }

                var removed = await _listingImageStorageService.DeleteImageAsync(listingId, imageId, cancellationToken);
                if (!removed)
                {
                    return NotFound(new { message = $"Image with id {imageId} was not found on listing {listingId}." });
                }

                var refreshed = _listingService.GetById(listingId);
                return Ok(new
                {
                    message = "Image removed successfully.",
                    listing = refreshed == null ? null : MapListing(refreshed)
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("statistics")]
        public IActionResult GetStatistics(
            [FromQuery] string? title = null,
            [FromQuery] string? city = null,
            [FromQuery] double? minPrice = null,
            [FromQuery] double? maxPrice = null)
        {
            try
            {
                var stats = _listingService.GetStatistics(title, city, minPrice, maxPrice);
                return Ok(stats);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        private static ListingSortOption MapSortOption(string? sortBy, string? order)
        {
            var field = sortBy?.Trim().ToLowerInvariant();

            return field switch
            {
                "title" => ListingSortOption.TitleAsc,
                "price" when string.Equals(order, "desc", StringComparison.OrdinalIgnoreCase) => ListingSortOption.PriceDesc,
                "price" => ListingSortOption.PriceAsc,
                "id" => ListingSortOption.IdAsc,
                _ => ListingSortOption.IdAsc
            };
        }

        private static List<Listing> ApplyDescendingSortIfNeeded(List<Listing> items, string? sortBy, string? order)
        {
            if (!string.Equals(order, "desc", StringComparison.OrdinalIgnoreCase))
            {
                return items;
            }

            var field = sortBy?.Trim().ToLowerInvariant();
            return field switch
            {
                "id" => items.OrderByDescending(x => x.Id).ToList(),
                "title" => items.OrderByDescending(x => x.Title).ToList(),
                _ => items
            };
        }

        private static ListingResponse MapListing(Listing item)
        {
            var orderedImages = item.Images
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.Id)
                .Select(MapImage)
                .ToList();

            return new ListingResponse
            {
                Id = item.Id,
                Title = item.Title,
                Price = item.Price,
                OwnerId = item.OwnerId,
                City = item.City,
                Description = item.Description,
                CreatedAtUtc = item.CreatedAtUtc,
                UpdatedAtUtc = item.UpdatedAtUtc,
                Images = orderedImages,
                CoverImageUrl = orderedImages.FirstOrDefault()?.Url,
                ImageCount = orderedImages.Count
            };
        }

        private static ListingImageResponse MapImage(ListingImage image) =>
            new()
            {
                Id = image.Id,
                Url = image.Url,
                ContentType = image.ContentType,
                SizeInBytes = image.SizeInBytes,
                SortOrder = image.SortOrder
            };

        private bool TryGetCurrentUserId(out int currentUserId)
        {
            currentUserId = 0;
            var rawValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(rawValue, out currentUserId);
        }
    }

    public class ListingRequest
    {
        [JsonPropertyName("title")]
        public string Title { get; set; } = "";

        [JsonPropertyName("price")]
        public double Price { get; set; }

        [JsonPropertyName("city")]
        public string City { get; set; } = "";

        [JsonPropertyName("description")]
        public string Description { get; set; } = "";
    }

    public class ListingUpdateRequest : ListingRequest
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
    }

    public class ListingResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public double Price { get; set; }
        public int OwnerId { get; set; }
        public string City { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime CreatedAtUtc { get; set; }
        public DateTime UpdatedAtUtc { get; set; }
        public int ImageCount { get; set; }
        public string? CoverImageUrl { get; set; }
        public List<ListingImageResponse> Images { get; set; } = new();
    }

    public class ListingImageResponse
    {
        public int Id { get; set; }
        public string Url { get; set; } = "";
        public string ContentType { get; set; } = "";
        public long SizeInBytes { get; set; }
        public int SortOrder { get; set; }
    }
}
