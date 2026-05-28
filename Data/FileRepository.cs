using Airbnb.Models;

namespace Airbnb.Data
{
    public class FileRepository : ListingRepository
    {
        public FileRepository(string filePath)
            : base(filePath)
        {
        }

        public FileRepository(string filePath, Action<string>? onMissingFileCreated)
            : base(filePath, onMissingFileCreated)
        {
        }
    }
}
