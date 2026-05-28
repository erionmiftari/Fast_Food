using Airbnb.Data;
using Airbnb.Models;
using Airbnb.Services;

namespace Airbnb.Tests;

public class ListingServiceTests
{
    [Fact]
    public void Add_ValidListing_ReturnsSuccess()
    {
        var repo = new InMemoryListingRepository();
        var service = new ListingService(repo);

        var added = service.Add("Laptop", 1200, 1);

        Assert.NotNull(added);
        Assert.Equal("Laptop", added.Title);
        Assert.Single(repo.GetAll());
    }

    [Fact]
    public void Add_EmptyTitle_ThrowsArgumentException()
    {
        var repo = new InMemoryListingRepository();
        var service = new ListingService(repo);

        Assert.Throws<ArgumentException>(() => service.Add("", 100, 1));
    }

    [Fact]
    public void List_WithTitleFilter_ExistingAndNonExisting_BehavesCorrectly()
    {
        var repo = new InMemoryListingRepository();
        repo.Add(new Listing { Id = 1, Title = "Laptop", Price = 500, OwnerId = 1 });
        repo.Add(new Listing { Id = 2, Title = "Phone", Price = 300, OwnerId = 1 });

        var service = new ListingService(repo);

        var existing = service.List(titleContains: "Laptop");
        var nonExisting = service.List(titleContains: "Missing");

        Assert.Single(existing);
        Assert.Equal("Laptop", existing[0].Title);
        Assert.Empty(nonExisting);
    }

    [Fact]
    public void List_MinPriceGreaterThanMax_ThrowsArgumentException()
    {
        var repo = new InMemoryListingRepository();
        var service = new ListingService(repo);

        Assert.Throws<ArgumentException>(() => service.List(minPrice: 100, maxPrice: 50));
    }

    [Fact]
    public void Add_OwnerIdZero_ThrowsArgumentException()
    {
        var repo = new InMemoryListingRepository();
        var service = new ListingService(repo);

        Assert.Throws<ArgumentException>(() => service.Add("Valid", 99, 0));
    }

    [Fact]
    public void GetStatistics_ReturnsCorrectTotals()
    {
        var repo = new InMemoryListingRepository();
        repo.Add(new Listing { Id = 1, Title = "A", Price = 10, OwnerId = 1 });
        repo.Add(new Listing { Id = 2, Title = "B", Price = 30, OwnerId = 2 });

        var service = new ListingService(repo);
        var stats = service.GetStatistics();

        Assert.Equal(2, stats.Count);
        Assert.Equal(40, stats.TotalPrice);
        Assert.Equal(20, stats.AveragePrice);
        Assert.Equal(10, stats.MinPrice);
        Assert.Equal(30, stats.MaxPrice);
    }
}

public class UserServiceTests
{
    [Fact]
    public void Register_NewUser_AssignsNextId()
    {
        var repo = new InMemoryUserRepository();
        var service = new UserService(repo);

        var user = service.Register("erion", "1234");

        Assert.Equal(1, user.Id);
        Assert.Equal("erion", user.Username);
        Assert.NotEqual("1234", user.Password);
    }

    [Fact]
    public void Register_DuplicateUsername_ThrowsInvalidOperationException()
    {
        var repo = new InMemoryUserRepository();
        repo.Add(new User { Id = 1, Username = "erion", Password = "1234" });

        var service = new UserService(repo);

        Assert.Throws<InvalidOperationException>(() => service.Register("Erion", "abcd"));
    }

    [Fact]
    public void Login_WithCorrectCredentials_ReturnsUser()
    {
        var repo = new InMemoryUserRepository();
        repo.Add(new User { Id = 1, Username = "erion", Password = "1234" });

        var service = new UserService(repo);
        var user = service.Login("erion", "1234");

        Assert.NotNull(user);
        Assert.Equal(1, user!.Id);
    }

    [Fact]
    public void Login_WithWrongPassword_ReturnsNull()
    {
        var repo = new InMemoryUserRepository();
        repo.Add(new User { Id = 1, Username = "erion", Password = "1234" });

        var service = new UserService(repo);

        Assert.Null(service.Login("erion", "wrong"));
    }
}

internal class InMemoryListingRepository : IRepository<Listing>
{
    private readonly List<Listing> _items = new();

    public List<Listing> GetAll() => _items.Select(x => new Listing
    {
        Id = x.Id,
        Title = x.Title,
        Price = x.Price,
        OwnerId = x.OwnerId,
        City = x.City,
        Description = x.Description,
        CreatedAtUtc = x.CreatedAtUtc,
        UpdatedAtUtc = x.UpdatedAtUtc,
        Images = x.Images.Select(image => new ListingImage
        {
            Id = image.Id,
            ListingId = image.ListingId,
            FileName = image.FileName,
            Url = image.Url,
            ContentType = image.ContentType,
            SizeInBytes = image.SizeInBytes,
            SortOrder = image.SortOrder,
            CreatedAtUtc = image.CreatedAtUtc
        }).ToList()
    }).ToList();

    public Listing? GetById(int id) => _items.FirstOrDefault(x => x.Id == id);

    public void Add(Listing item) => _items.Add(item);

    public bool Update(Listing item)
    {
        var idx = _items.FindIndex(x => x.Id == item.Id);
        if (idx < 0)
        {
            return false;
        }

        _items[idx] = item;
        return true;
    }

    public bool Delete(int id) => _items.RemoveAll(x => x.Id == id) > 0;

    public void Save()
    {
    }
}

internal class InMemoryUserRepository : IUserRepository
{
    private readonly List<User> _users = new();

    public List<User> GetAll() => _users.Select(x => new User
    {
        Id = x.Id,
        Username = x.Username,
        Password = x.Password
    }).ToList();

    public User? GetByUsername(string username) =>
        _users.FirstOrDefault(x => string.Equals(x.Username, username, StringComparison.OrdinalIgnoreCase));

    public User Add(User user)
    {
        if (user.Id == 0)
        {
            user.Id = _users.Count == 0 ? 1 : _users.Max(x => x.Id) + 1;
        }

        _users.Add(user);
        return user;
    }

    public bool Update(User user)
    {
        var index = _users.FindIndex(x => x.Id == user.Id);
        if (index < 0)
        {
            return false;
        }

        _users[index] = user;
        return true;
    }
}
