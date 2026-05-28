using System.Globalization;
using Airbnb.Models;

namespace Airbnb.Data
{
    public class ListingRepository : IRepository<Listing>
    {
        private readonly string _filePath;
        private readonly Action<string>? _onMissingFileCreated;
        private readonly List<Listing> _items = new();

        public ListingRepository(string filePath, Action<string>? onMissingFileCreated = null)
        {
            _filePath = filePath;
            _onMissingFileCreated = onMissingFileCreated;
        }

        public List<Listing> GetAll()
        {
            LoadFromCsv();
            return _items.ToList();
        }

        public Listing? GetById(int id)
        {
            LoadFromCsv();
            return _items.FirstOrDefault(x => x.Id == id);
        }

        public void Add(Listing item)
        {
            LoadFromCsv();
            _items.Add(item);
        }

        public bool Update(Listing item)
        {
            LoadFromCsv();
            var index = _items.FindIndex(x => x.Id == item.Id);
            if (index < 0)
            {
                return false;
            }

            _items[index] = item;
            return true;
        }

        public bool Delete(int id)
        {
            LoadFromCsv();
            return _items.RemoveAll(x => x.Id == id) > 0;
        }

        public void Save()
        {
            try
            {
                CsvFileHelper.EnsureDirectory(_filePath);
                using var sw = new StreamWriter(_filePath, false);
                sw.WriteLine("Id,Title,Price,OwnerId,City,Description,CreatedAtUtc,UpdatedAtUtc");

                foreach (var item in _items.OrderBy(x => x.Id))
                {
                    sw.WriteLine(
                        string.Join(
                            ",",
                            item.Id,
                            CsvFileHelper.Escape(item.Title),
                            item.Price.ToString(CultureInfo.InvariantCulture),
                            item.OwnerId,
                            CsvFileHelper.Escape(item.City),
                            CsvFileHelper.Escape(item.Description),
                            item.CreatedAtUtc.ToString("O", CultureInfo.InvariantCulture),
                            item.UpdatedAtUtc.ToString("O", CultureInfo.InvariantCulture)));
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error saving listings file: {ex.Message}");
            }
        }

        private void LoadFromCsv()
        {
            _items.Clear();

            try
            {
                if (!File.Exists(_filePath))
                {
                    CsvFileHelper.EnsureDirectory(_filePath);
                    File.WriteAllText(_filePath, "Id,Title,Price,OwnerId,City,Description,CreatedAtUtc,UpdatedAtUtc" + Environment.NewLine);
                    _onMissingFileCreated?.Invoke("Listings file was missing, so a new file was created.");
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
                    if (parts.Count < 4 || !int.TryParse(parts[0], out var id))
                    {
                        continue;
                    }

                    if (!double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var price))
                    {
                        continue;
                    }

                    if (!int.TryParse(parts[3], out var ownerId))
                    {
                        continue;
                    }

                    _items.Add(new Listing
                    {
                        Id = id,
                        Title = CsvFileHelper.Unescape(parts[1]),
                        Price = price,
                        OwnerId = ownerId,
                        City = parts.Count > 4 ? CsvFileHelper.Unescape(parts[4]) : "",
                        Description = parts.Count > 5 ? CsvFileHelper.Unescape(parts[5]) : "",
                        CreatedAtUtc = parts.Count > 6 && DateTime.TryParse(parts[6], out var createdAt)
                            ? DateTime.SpecifyKind(createdAt, DateTimeKind.Utc)
                            : DateTime.UtcNow,
                        UpdatedAtUtc = parts.Count > 7 && DateTime.TryParse(parts[7], out var updatedAt)
                            ? DateTime.SpecifyKind(updatedAt, DateTimeKind.Utc)
                            : DateTime.UtcNow
                    });
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error reading listings file: {ex.Message}");
            }
        }
    }
}
