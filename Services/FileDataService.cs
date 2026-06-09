using CollectionManager.Models;
using System.Text;
using System.IO;

namespace CollectionManager.Services
{
    public class FileDataService
    {
        private readonly string _mainFilePath = Path.Combine(FileSystem.AppDataDirectory, "collections.txt");

        public List<CollectionModel> LoadCollections()
        {
            var collections = new List<CollectionModel>();
            if (!File.Exists(_mainFilePath)) return collections;

            var lines = File.ReadAllLines(_mainFilePath);
            foreach (var line in lines)
            {
                var parts = line.Split('|');
                if (parts.Length == 3)
                {
                    collections.Add(new CollectionModel { Id = parts[0], Name = parts[1], Description = parts[2] });
                }
            }
            return collections;
        }

        public void SaveCollections(List<CollectionModel> collections)
        {
            var sb = new StringBuilder();
            foreach (var col in collections)
            {
                sb.AppendLine($"{col.Id}|{col.Name}|{col.Description}");
            }
            File.WriteAllText(_mainFilePath, sb.ToString());
        }

        public List<ItemModel> LoadItems(string collectionId)
        {
            var items = new List<ItemModel>();
            string path = GetItemPath(collectionId);
            if (!File.Exists(path)) return items;

            var lines = File.ReadAllLines(path);
            foreach (var line in lines)
            {
                var parts = line.Split('|');
                if (parts.Length == 4)
                {
                    items.Add(new ItemModel { Name = parts[0], Details = parts[1], Price = parts[2], Status = parts[3] });
                }
            }
            return items;
        }

        public void SaveItems(string collectionId, List<ItemModel> items)
        {
            string path = GetItemPath(collectionId);
            var sb = new StringBuilder();
            foreach (var item in items)
            {
                sb.AppendLine($"{item.Name}|{item.Details}|{item.Price}|{item.Status}");
            }
            File.WriteAllText(path, sb.ToString());
        }

        private string GetItemPath(string id) => Path.Combine(FileSystem.AppDataDirectory, $"items_{id}.txt");
    }
}