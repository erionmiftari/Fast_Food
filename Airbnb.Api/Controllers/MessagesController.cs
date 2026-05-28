using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Airbnb.Models;
using Airbnb.Data;

namespace Airbnb.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessagesController : ControllerBase
    {
        private readonly MessageRepository _messageRepository;

        public MessagesController(MessageRepository messageRepository)
        {
            _messageRepository = messageRepository;
        }

        // POST /api/messages
        [HttpPost]
        public IActionResult SendMessage([FromBody] CreateMessageRequest request)
        {
            if (request == null)
            {
                return BadRequest(new { error = "Body i kërkesës nuk mund të jetë bosh." });
            }

            if (string.IsNullOrWhiteSpace(request.FromUserId))
            {
                return BadRequest(new { error = "Fusha 'fromUserId' është e detyrueshme." });
            }

            if (string.IsNullOrWhiteSpace(request.ToOwnerId))
            {
                return BadRequest(new { error = "Fusha 'toOwnerId' është e detyrueshme." });
            }

            if (request.ListingId <= 0)
            {
                return BadRequest(new { error = "Fusha 'listingId' duhet të jetë më e madhe se 0." });
            }

            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest(new { error = "Fusha 'message' është e detyrueshme." });
            }

            var newMessage = new Message
            {
                FromUserId = request.FromUserId.Trim(),
                ToOwnerId = request.ToOwnerId.Trim(),
                ListingId = request.ListingId,
                MessageText = request.Message.Trim()
            };

            _messageRepository.Add(newMessage);

            var response = new
            {
                id = newMessage.Id,
                fromUserId = newMessage.FromUserId,
                toOwnerId = newMessage.ToOwnerId,
                listingId = newMessage.ListingId,
                message = newMessage.MessageText,
                createdAt = newMessage.CreatedAt
            };

            return CreatedAtAction(nameof(GetMessagesForUser), new { userId = newMessage.FromUserId }, response);
        }

        // GET /api/messages/{userId}
        [HttpGet("{userId}")]
        public IActionResult GetMessagesForUser(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return BadRequest(new { error = "Fusha 'userId' nuk mund të jetë bosh." });
            }

            var cleanUserId = userId.Trim();

            var messages = _messageRepository.GetAll()
                .Where(m => m.FromUserId.Equals(cleanUserId, StringComparison.OrdinalIgnoreCase) || 
                            m.ToOwnerId.Equals(cleanUserId, StringComparison.OrdinalIgnoreCase))
                .OrderBy(m => m.CreatedAt)
                .Select(m => new
                {
                    id = m.Id,
                    fromUserId = m.FromUserId,
                    toOwnerId = m.ToOwnerId,
                    listingId = m.ListingId,
                    message = m.MessageText,
                    createdAt = m.CreatedAt
                })
                .ToList();

            return Ok(messages);
        }
    }

    public class CreateMessageRequest
    {
        public string FromUserId { get; set; } = string.Empty;
        public string ToOwnerId { get; set; } = string.Empty;
        public int ListingId { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
