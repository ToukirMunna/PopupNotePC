using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PopupNotePC;

public sealed class NoteItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Content { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    [JsonIgnore]
    public string PreviewLine
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Content))
                return "(Empty note)";

            foreach (var rawLine in Content.Split('\n'))
            {
                var trimmed = rawLine.Trim();
                if (!string.IsNullOrEmpty(trimmed))
                    return trimmed;
            }

            return "(Empty note)";
        }
    }

    [JsonIgnore]
    public string FormattedTimestamp => UpdatedAt.ToString("MMM d, yyyy  h:mm tt");
}

public static class NoteStore
{
    private static readonly string StoreDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "PopupNotePC");

    private static readonly string StoreFilePath = Path.Combine(StoreDirectory, "notes.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = false
    };

    public static List<NoteItem> Load()
    {
        try
        {
            if (!File.Exists(StoreFilePath))
                return [];

            var json = File.ReadAllText(StoreFilePath);
            var items = JsonSerializer.Deserialize<List<NoteItem>>(json, JsonOptions);
            return items?
                .OrderByDescending(n => n.UpdatedAt)
                .ToList() ?? [];
        }
        catch
        {
            return [];
        }
    }

    public static void Save(IEnumerable<NoteItem> notes)
    {
        Directory.CreateDirectory(StoreDirectory);
        var ordered = notes.OrderByDescending(n => n.UpdatedAt).ToList();
        var json = JsonSerializer.Serialize(ordered, JsonOptions);
        File.WriteAllText(StoreFilePath, json);
    }
}
