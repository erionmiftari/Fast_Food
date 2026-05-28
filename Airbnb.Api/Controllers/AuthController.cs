using Airbnb.Api.Services;
using Airbnb.Services;
using Microsoft.AspNetCore.Mvc;

namespace Airbnb.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly JwtTokenService _jwtTokenService;

        public AuthController(UserService userService, JwtTokenService jwtTokenService)
        {
            _userService = userService;
            _jwtTokenService = jwtTokenService;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequest request)
        {
            try
            {
                var user = _userService.Register(request.Username, request.Password);
                return Ok(BuildResponse(user));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            try
            {
                var user = _userService.Login(request.Username, request.Password);
                if (user == null)
                {
                    return Unauthorized(new { message = "Invalid credentials." });
                }

                return Ok(BuildResponse(user));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        private AuthResponse BuildResponse(Airbnb.Models.User user)
        {
            var token = _jwtTokenService.CreateToken(user);

            return new AuthResponse
            {
                Id = user.Id,
                Username = user.Username,
                Token = token.AccessToken,
                ExpiresAtUtc = token.ExpiresAtUtc
            };
        }
    }

    public class RegisterRequest
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public class LoginRequest
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public class AuthResponse
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Token { get; set; } = "";
        public DateTime ExpiresAtUtc { get; set; }
    }
}
