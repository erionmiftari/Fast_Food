using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Airbnb.Models;

namespace Airbnb.Data
{
    public class MessageRepository
    {
        private readonly string _filePath;
        private static readonly object _lock = new object();

        public MessageRepository()
        {
            // Gjejmë rrugën absolute relative me ContentRoot ose CurrentDirectory të API-t
            _filePath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "messages.csv");
            EnsureFileExists();
        }

        public MessageRepository(string filePath)
        {
            _filePath = filePath;
            EnsureFileExists();
        }

        private void EnsureFileExists()
        {
            var directory = Path.GetDirectoryName(_filePath);
            if (directory != null && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            if (!File.Exists(_filePath))
            {
                lock (_lock)
                {
                    if (!File.Exists(_filePath))
                    {
                        File.WriteAllText(_filePath, "Id,FromUserId,ToOwnerId,ListingId,Message,CreatedAt" + Environment.NewLine, Encoding.UTF8);
                    }
                }
            }
        }

        public List<Message> GetAll()
        {
            var messages = new List<Message>();
            if (!File.Exists(_filePath)) return messages;

            lock (_lock)
            {
                try
                {
                    var lines = File.ReadAllLines(_filePath);
                    if (lines.Length <= 1) return messages; // Vetëm header

                    foreach (var line in lines.Skip(1))
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        var parts = SplitCsvLine(line);
                        if (parts.Length >= 6)
                        {
                            if (int.TryParse(parts[0], out var id) &&
                                int.TryParse(parts[3], out var listingId))
                            {
                                DateTime.TryParse(parts[5], out var createdAt);

                                messages.Add(new Message
                                {
                                    Id = id,
                                    FromUserId = parts[1],
                                    ToOwnerId = parts[2],
                                    ListingId = listingId,
                                    MessageText = parts[4],
                                    CreatedAt = createdAt == default ? DateTime.UtcNow : createdAt
                                });
                            }
                        }
                    }
                }
                catch (IOException)
                {
                    // Fallback në rast bllokimi skedari
                }
            }

            return messages;
        }

        public void Add(Message message)
        {
            lock (_lock)
            {
                var messages = GetAll();
                message.Id = messages.Count > 0 ? messages.Max(m => m.Id) + 1 : 1;
                message.CreatedAt = DateTime.UtcNow;

                var line = string.Join(",", 
                    message.Id,
                    EscapeCsvField(message.FromUserId),
                    EscapeCsvField(message.ToOwnerId),
                    message.ListingId,
                    EscapeCsvField(message.MessageText),
                    message.CreatedAt.ToString("o")
                );

                File.AppendAllText(_filePath, line + Environment.NewLine, Encoding.UTF8);
            }
        }

        private static string[] SplitCsvLine(string line)
        {
            var result = new List<string>();
            var inQuotes = false;
            var currentField = new StringBuilder();

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        currentField.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ',' && !inQuotes)
                {
                    result.Add(currentField.ToString());
                    currentField.Clear();
                }
                else
                {
                    currentField.Append(c);
                }
            }
            result.Add(currentField.ToString());
            return result.ToArray();
        }

        private static string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field)) return string.Empty;
            if (field.Contains(",") || field.Contains("\"") || field.Contains("\n") || field.Contains("\r"))
            {
                return "\"" + field.Replace("\"", "\"\"") + "\"";
            }
            return field;
        }
    }
}
