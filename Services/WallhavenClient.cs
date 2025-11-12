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

    public async Task<WallhavenResponse> GetPopularWallpapersAsync(int page = 1, int perPage = 24, CancellationToken cancellationToken = default)
    {
        try
        {
            var url = $"{BaseUrl}?sorting=toplist&topRange=1M&page={page}&per_page={perPage}";
            var response = await _httpClient.GetFromJsonAsync<WallhavenResponse>(url, cancellationToken);
            return response ?? new WallhavenResponse { Data = new List<WallpaperItem>() };
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to fetch wallpapers: {ex.Message}", ex);
        }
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

