using Airbnb.Models;
using Microsoft.EntityFrameworkCore;

namespace Airbnb.Data
{
    public class SqlUserRepository : IUserRepository
    {
        private readonly AirbnbDbContext _dbContext;

        public SqlUserRepository(AirbnbDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<User> GetAll() =>
            _dbContext.Users
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .ToList();

        public User? GetByUsername(string username) =>
            _dbContext.Users
                .AsNoTracking()
                .FirstOrDefault(x => x.Username.ToLower() == username.ToLower());

        public User Add(User user)
        {
            _dbContext.Users.Add(user);
            _dbContext.SaveChanges();
            return user;
        }

        public bool Update(User user)
        {
            var existing = _dbContext.Users.FirstOrDefault(x => x.Id == user.Id);
            if (existing == null)
            {
                return false;
            }

            existing.Username = user.Username;
            existing.Password = user.Password;
            _dbContext.SaveChanges();
            return true;
        }
    }
}
