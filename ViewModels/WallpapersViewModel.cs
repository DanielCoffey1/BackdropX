using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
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
    private string? _errorMessage;

    public ObservableCollection<WallpaperItem> Wallpapers { get; } = new();
    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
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

        try
        {
            var wallpapers = await _client.GetPopularWallpapersAsync(cancellationToken: cancellationToken);
            
            Wallpapers.Clear();
            foreach (var wallpaper in wallpapers)
            {
                Wallpapers.Add(wallpaper);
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

