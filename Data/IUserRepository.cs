using Airbnb.Models;

namespace Airbnb.Data
{
    public interface IUserRepository
    {
        List<User> GetAll();
        User? GetByUsername(string username);
        User Add(User user);
        bool Update(User user);
    }
}
