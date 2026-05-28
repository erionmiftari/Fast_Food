using Airbnb.Models;

namespace Airbnb.Data
{
    public class UserRepository : IUserRepository
    {
        private readonly string _filePath;
        private readonly List<User> _users = new();

        public UserRepository(string filePath)
        {
            _filePath = filePath;
        }

        public List<User> GetAll()
        {
            LoadFromCsv();
            return _users.ToList();
        }

        public User? GetByUsername(string username)
        {
            LoadFromCsv();
            return _users.FirstOrDefault(x =>
                string.Equals(x.Username, username, StringComparison.OrdinalIgnoreCase));
        }

        public User Add(User user)
        {
            LoadFromCsv();
            user.Id = _users.Count == 0 ? 1 : _users.Max(x => x.Id) + 1;
            _users.Add(user);
            Save();
            return user;
        }

        public bool Update(User user)
        {
            LoadFromCsv();
            var index = _users.FindIndex(x => x.Id == user.Id);
            if (index < 0)
            {
                return false;
            }

            _users[index] = user;
            Save();
            return true;
        }

        private void Save()
        {
            try
            {
                CsvFileHelper.EnsureDirectory(_filePath);
                using var sw = new StreamWriter(_filePath, false);
                sw.WriteLine("Id,Username,Password");

                foreach (var user in _users.OrderBy(x => x.Id))
                {
                    sw.WriteLine(
                        $"{user.Id},{CsvFileHelper.Escape(user.Username)},{CsvFileHelper.Escape(user.Password)}");
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error saving users file: {ex.Message}");
            }
        }

        private void LoadFromCsv()
        {
            _users.Clear();

            try
            {
                if (!File.Exists(_filePath))
                {
                    CsvFileHelper.EnsureDirectory(_filePath);
                    File.WriteAllText(_filePath, "Id,Username,Password" + Environment.NewLine);
                    return;
                }

                var lines = File.ReadAllLines(_filePath);
                foreach (var raw in lines.Skip(1))
                {
                    if (string.IsNullOrWhiteSpace(raw))
                    {
                        continue;
                    }

                    var parts = CsvFileHelper.SplitCsvLine(raw);
                    if (parts.Count < 3 || !int.TryParse(parts[0], out var id))
                    {
                        continue;
                    }

                    _users.Add(new User
                    {
                        Id = id,
                        Username = CsvFileHelper.Unescape(parts[1]),
                        Password = CsvFileHelper.Unescape(parts[2])
                    });
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error reading users file: {ex.Message}");
            }
        }
    }
}
