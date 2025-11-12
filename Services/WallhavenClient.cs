using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using BackdropX.Models;
using System.Text.Json;

namespace BackdropX.Services;

public class WallhavenClient : IDisposable
{
    private static readonly HttpClient _httpClient = new()
    {
        DefaultRequestHeaders = { { "User-Agent", "BackdropX/1.0" } }
    };
    private const string BaseUrl = "https://wallhaven.cc/api/v1/search";

    public async Task<WallhavenResponse> GetWallpapersAsync(
        int page = 1, 
        int perPage = 24, 
        string? query = null, 
        string? categories = null,
        string? purity = null,
        string? resolutions = null,
        string? colors = null,
        string sorting = "toplist",
        string topRange = "1M",
        CancellationToken cancellationToken = default)
    {
        try
        {
            var urlParams = new List<string>
            {
                $"page={page}",
                $"per_page={perPage}",
                $"sorting={sorting}"
            };

            if (sorting == "toplist" && !string.IsNullOrEmpty(topRange))
            {
                urlParams.Add($"topRange={topRange}");
            }

            if (!string.IsNullOrEmpty(query))
            {
                urlParams.Add($"q={Uri.EscapeDataString(query)}");
            }

            if (!string.IsNullOrEmpty(categories))
            {
                urlParams.Add($"categories={categories}");
            }

            if (!string.IsNullOrEmpty(purity))
            {
                urlParams.Add($"purity={purity}");
            }

            if (!string.IsNullOrEmpty(resolutions))
            {
                urlParams.Add($"resolutions={resolutions}");
            }

            if (!string.IsNullOrEmpty(colors))
            {
                urlParams.Add($"colors={Uri.EscapeDataString(colors)}");
            }

            var url = $"{BaseUrl}?{string.Join("&", urlParams)}";
            var response = await _httpClient.GetFromJsonAsync<WallhavenResponse>(url, cancellationToken);
            return response ?? new WallhavenResponse { Data = new List<WallpaperItem>() };
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to fetch wallpapers: {ex.Message}", ex);
        }
    }

    public async Task<WallhavenResponse> GetPopularWallpapersAsync(int page = 1, int perPage = 24, CancellationToken cancellationToken = default)
    {
        return await GetWallpapersAsync(page, perPage, null, null, null, null, null, "toplist", "1M", cancellationToken);
    }

    public async Task<byte[]> DownloadImageAsync(string url, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsByteArrayAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to download image: {ex.Message}", ex);
        }
    }

    public void Dispose()
    {
        // Static HttpClient, no disposal needed
    }
}

