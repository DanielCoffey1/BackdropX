using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace BackdropX.Models;

public class WallpaperItem
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("path")]
    public string Path { get; set; } = string.Empty;

    [JsonPropertyName("thumbs")]
    public Thumbs? Thumbs { get; set; }

    [JsonPropertyName("resolution")]
    public string Resolution { get; set; } = string.Empty;
}

public class Thumbs
{
    [JsonPropertyName("small")]
    public string Small { get; set; } = string.Empty;

    [JsonPropertyName("large")]
    public string Large { get; set; } = string.Empty;
}

public class WallhavenResponse
{
    [JsonPropertyName("data")]
    public List<WallpaperItem> Data { get; set; } = new();

    [JsonPropertyName("meta")]
    public Meta? Meta { get; set; }
}

public class Meta
{
    [JsonPropertyName("current_page")]
    public int CurrentPage { get; set; }

    [JsonPropertyName("last_page")]
    public int LastPage { get; set; }

    [JsonPropertyName("per_page")]
    public int PerPage { get; set; }

    [JsonPropertyName("total")]
    public int Total { get; set; }
}

