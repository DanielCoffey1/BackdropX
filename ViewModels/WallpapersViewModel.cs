using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using BackdropX.Models;
using BackdropX.Services;

namespace BackdropX.ViewModels;

public class WallpapersViewModel : INotifyPropertyChanged
{
    private readonly WallhavenClient _client;
    private bool _isLoading;
    private bool _isLoadingMore;
    private string? _errorMessage;
    private int _currentPage = 1;
    private bool _hasMorePages = true;
    private string? _searchQuery;
    private string? _selectedCategory;
    private string? _selectedPurity;

    public ObservableCollection<WallpaperItem> Wallpapers { get; } = new();

    public string? SearchQuery
    {
        get => _searchQuery;
        set => SetProperty(ref _searchQuery, value);
    }

    public string? SelectedCategory
    {
        get => _selectedCategory;
        set => SetProperty(ref _selectedCategory, value);
    }

    // Combined search query (category + user search)
    private string? GetCombinedSearchQuery()
    {
        var queries = new List<string>();
        
        if (!string.IsNullOrEmpty(_selectedCategory))
        {
            queries.Add(_selectedCategory);
        }
        
        if (!string.IsNullOrEmpty(_searchQuery))
        {
            queries.Add(_searchQuery);
        }
        
        return queries.Count > 0 ? string.Join(" ", queries) : null;
    }

    public string? SelectedPurity
    {
        get => _selectedPurity;
        set => SetProperty(ref _selectedPurity, value);
    }
    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public bool IsLoadingMore
    {
        get => _isLoadingMore;
        set => SetProperty(ref _isLoadingMore, value);
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public WallpapersViewModel()
    {
        _client = new WallhavenClient();
    }

    public async Task LoadWallpapersAsync(CancellationToken cancellationToken = default)
    {
        IsLoading = true;
        ErrorMessage = null;
        _currentPage = 1;
        _hasMorePages = true;

        try
        {
            var combinedQuery = GetCombinedSearchQuery();
            var response = await _client.GetWallpapersAsync(
                page: _currentPage, 
                query: combinedQuery,
                categories: null, // Don't use categories parameter, use search instead
                purity: _selectedPurity,
                cancellationToken: cancellationToken);
            var wallpapers = response.Data;
            
            Wallpapers.Clear();
            foreach (var wallpaper in wallpapers)
            {
                Wallpapers.Add(wallpaper);
            }

            // Check if there are more pages using the API's meta information
            if (response.Meta != null)
            {
                _hasMorePages = _currentPage < response.Meta.LastPage;
            }
            else
            {
                // Fallback: if we got less than requested, we're at the end
                _hasMorePages = wallpapers.Count >= 24;
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task LoadMoreWallpapersAsync(CancellationToken cancellationToken = default)
    {
        if (!_hasMorePages || IsLoadingMore || IsLoading)
            return;

        IsLoadingMore = true;

        try
        {
            _currentPage++;
            var combinedQuery = GetCombinedSearchQuery();
            var response = await _client.GetWallpapersAsync(
                page: _currentPage,
                query: combinedQuery,
                categories: null, // Don't use categories parameter, use search instead
                purity: _selectedPurity,
                cancellationToken: cancellationToken);
            var wallpapers = response.Data;
            
            if (wallpapers.Count == 0)
            {
                _hasMorePages = false;
            }
            else
            {
                foreach (var wallpaper in wallpapers)
                {
                    // Avoid duplicates
                    if (!Wallpapers.Any(w => w.Id == wallpaper.Id))
                    {
                        Wallpapers.Add(wallpaper);
                    }
                }

                // Check if there are more pages using the API's meta information
                if (response.Meta != null)
                {
                    _hasMorePages = _currentPage < response.Meta.LastPage;
                }
                else
                {
                    // Fallback: if we got less than expected, we're likely at the end
                    _hasMorePages = wallpapers.Count >= 24;
                }
            }
        }
        catch (Exception ex)
        {
            // Don't show error for "load more" failures, just stop trying
            _hasMorePages = false;
            System.Diagnostics.Debug.WriteLine($"Failed to load more wallpapers: {ex.Message}");
        }
        finally
        {
            IsLoadingMore = false;
        }
    }

    public async Task SetWallpaperAsync(WallpaperItem wallpaper, CancellationToken cancellationToken = default)
    {
        try
        {
            var tempDir = Path.Combine(Path.GetTempPath(), "BackdropX");
            Directory.CreateDirectory(tempDir);

            var imageBytes = await _client.DownloadImageAsync(wallpaper.Path, cancellationToken);
            var extension = Path.GetExtension(wallpaper.Path).TrimStart('.');
            if (string.IsNullOrEmpty(extension))
                extension = "jpg";

            var filePath = Path.Combine(tempDir, $"{wallpaper.Id}.{extension}");
            await File.WriteAllBytesAsync(filePath, imageBytes, cancellationToken);

            WallpaperSetter.SetWallpaper(filePath);
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to set wallpaper: {ex.Message}", ex);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}

