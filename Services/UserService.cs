using Airbnb.Data;
using Airbnb.Models;

namespace Airbnb.Services
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public User Register(string username, string password)
        {
            username = (username ?? "").Trim();
            password ??= "";

            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ArgumentException("Username is required.");
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Password is required.");
            }

            var existing = _userRepository.GetByUsername(username);
            if (existing != null)
            {
                throw new InvalidOperationException("That username already exists.");
            }

            var user = new User
            {
                Username = username,
                Password = PasswordSecurity.HashPassword(password)
            };

            return _userRepository.Add(user);
        }

        public User? Login(string username, string password)
        {
            username = (username ?? "").Trim();
            password ??= "";

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            var user = _userRepository.GetByUsername(username);
            if (user == null)
            {
                return null;
            }

            var isValid = PasswordSecurity.VerifyPassword(password, user.Password, out var needsUpgrade);
            if (!isValid)
            {
                return null;
            }

            if (needsUpgrade)
            {
                user.Password = PasswordSecurity.HashPassword(password);
                _userRepository.Update(user);
            }

            return user;
        }
    }
}
