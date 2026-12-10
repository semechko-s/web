using System.Text.Json.Serialization;

namespace DiaryApi.Models;

public sealed class DiaryEntry
{
    [JsonIgnore]
    public int? OwnerId { get; set; }

    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}
