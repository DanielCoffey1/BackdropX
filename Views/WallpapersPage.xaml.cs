using System;
using System.Threading;
using System.Threading.Tasks;
using BackdropX.Models;
using BackdropX.Services;
using BackdropX.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Windows.UI;

namespace BackdropX.Views;

public sealed partial class WallpapersPage : Page
{
    private readonly WallpapersViewModel _viewModel;
    private CancellationTokenSource? _cancellationTokenSource;
    private bool _isLoadingMore = false;
    private DispatcherTimer? _searchDebounceTimer;

    public WallpapersPage()
    {
        this.InitializeComponent();
        _viewModel = new WallpapersViewModel();
        this.DataContext = _viewModel;
        
        Loaded += WallpapersPage_Loaded;
        _viewModel.PropertyChanged += ViewModel_PropertyChanged;

        // Set up search debounce timer
        _searchDebounceTimer = new DispatcherTimer();
        _searchDebounceTimer.Interval = TimeSpan.FromMilliseconds(500);
        _searchDebounceTimer.Tick += SearchDebounceTimer_Tick;
    }

    private async void WallpapersPage_Loaded(object sender, RoutedEventArgs e)
    {
        // Set default category and purity to "All"
        if (CategoryComboBox.Items.Count > 0)
        {
            CategoryComboBox.SelectedIndex = 0;
        }
        if (PurityComboBox.Items.Count > 0)
        {
            PurityComboBox.SelectedIndex = 0;
        }
        if (ColorComboBox.Items.Count > 0)
        {
            ColorComboBox.SelectedIndex = 0;
        }
        
        // Display detected resolution and aspect ratio
        var resolution = DisplayService.GetScreenResolution();
        var aspectRatio = DisplayService.GetAspectRatioName();
        ResolutionText.Text = $"{resolution} ({aspectRatio})";
        _viewModel.ScreenResolution = resolution;
        
        await LoadWallpapersAsync();
    }

    public async void Refresh()
    {
        await LoadWallpapersAsync();
    }

    private async Task LoadWallpapersAsync()
    {
        _cancellationTokenSource?.Cancel();
        _cancellationTokenSource = new CancellationTokenSource();

        WallpapersGrid.ItemsSource = null;
        await _viewModel.LoadWallpapersAsync(_cancellationTokenSource.Token);
        WallpapersGrid.ItemsSource = _viewModel.Wallpapers;
    }

    private async void ViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(WallpapersViewModel.IsLoading))
        {
            LoadingRing.IsActive = _viewModel.IsLoading;
            WallpapersGrid.Visibility = _viewModel.IsLoading ? Visibility.Collapsed : Visibility.Visible;
            
            // After initial load completes, check if we need to preload more to make it scrollable
            if (!_viewModel.IsLoading && _viewModel.Wallpapers.Count > 0)
            {
                await Task.Delay(100); // Wait for UI to update
                await EnsureScrollableContent();
            }
        }
        else if (e.PropertyName == nameof(WallpapersViewModel.IsLoadingMore))
        {
            // Show a subtle loading indicator at the bottom when loading more
            _isLoadingMore = _viewModel.IsLoadingMore;
            
            // After loading more completes, check if we still need more content
            if (!_viewModel.IsLoadingMore)
            {
                await Task.Delay(100); // Wait for UI to update
                await EnsureScrollableContent();
            }
        }
        else if (e.PropertyName == nameof(WallpapersViewModel.ErrorMessage))
        {
            if (!string.IsNullOrEmpty(_viewModel.ErrorMessage))
            {
                ErrorText.Text = _viewModel.ErrorMessage;
                ErrorBorder.Visibility = Visibility.Visible;
            }
            else
            {
                ErrorBorder.Visibility = Visibility.Collapsed;
            }
        }
    }

    private async Task EnsureScrollableContent()
    {
        // Keep loading more pages until we have scrollable content or run out of pages
        while (!_isLoadingMore && !_viewModel.IsLoading)
        {
            var scrollViewer = WallpapersScrollViewer;
            if (scrollViewer == null)
                break;

            var scrollableHeight = scrollViewer.ScrollableHeight;
            var viewportHeight = scrollViewer.ViewportHeight;

            // If content is not scrollable (or barely scrollable), load more
            if (scrollableHeight <= 0 || scrollableHeight < viewportHeight * 1.5)
            {
                await LoadMoreWallpapersAsync();
                await Task.Delay(200); // Wait for load to complete
            }
            else
            {
                // We have enough content to scroll, stop preloading
                break;
            }
        }
    }

    private async void WallpapersScrollViewer_ViewChanged(object sender, Microsoft.UI.Xaml.Controls.ScrollViewerViewChangedEventArgs e)
    {
        if (_isLoadingMore || _viewModel.IsLoading)
            return;

        var scrollViewer = sender as ScrollViewer;
        if (scrollViewer == null)
            return;

        // Check if we're near the bottom (within 500 pixels for more aggressive loading)
        var scrollPosition = scrollViewer.VerticalOffset;
        var maxScroll = scrollViewer.ScrollableHeight;
        var viewportHeight = scrollViewer.ViewportHeight;
        var threshold = 500.0;

        // Load more when we're within threshold of the bottom, or when scrollable height is small
        if (maxScroll > 0 && (maxScroll - scrollPosition < threshold || maxScroll < viewportHeight * 2))
        {
            // Load more wallpapers
            await LoadMoreWallpapersAsync();
        }
    }

    private async Task LoadMoreWallpapersAsync()
    {
        if (_isLoadingMore)
            return;

        _cancellationTokenSource?.Cancel();
        _cancellationTokenSource = new CancellationTokenSource();

        await _viewModel.LoadMoreWallpapersAsync(_cancellationTokenSource.Token);
    }

    private async void SetWallpaper_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is WallpaperItem wallpaper)
        {
            try
            {
                button.IsEnabled = false;
                button.Content = "Setting...";
                
                await _viewModel.SetWallpaperAsync(wallpaper);
                
                // Show success toast (simple inline message)
                ShowToast("Wallpaper set successfully!");
            }
            catch (Exception ex)
            {
                ShowToast($"Error: {ex.Message}");
            }
            finally
            {
                button.IsEnabled = true;
                button.Content = "Set as Background";
            }
        }
    }

    private void ShowToast(string message)
    {
        ErrorText.Text = message;
        ErrorBorder.Background = new SolidColorBrush(Color.FromArgb(255, 0, 120, 212));
        ErrorBorder.Visibility = Visibility.Visible;
        
        // Auto-hide after 3 seconds
        var timer = new DispatcherTimer();
        timer.Interval = TimeSpan.FromSeconds(3);
        timer.Tick += (s, e) =>
        {
            ErrorBorder.Visibility = Visibility.Collapsed;
            timer.Stop();
        };
        timer.Start();
    }

    private void Card_PointerEntered(object sender, Microsoft.UI.Xaml.Input.PointerRoutedEventArgs e)
    {
        if (sender is Grid grid)
        {
            // Find the HoverOverlay Border in the Grid's children
            var overlay = FindChild<Border>(grid, "HoverOverlay");
            if (overlay != null)
            {
                var animation = new DoubleAnimation
                {
                    To = 1,
                    Duration = TimeSpan.FromMilliseconds(200)
                };
                Storyboard.SetTarget(animation, overlay);
                Storyboard.SetTargetProperty(animation, "Opacity");
                var storyboard = new Storyboard();
                storyboard.Children.Add(animation);
                storyboard.Begin();
            }
        }
    }

    private void Card_PointerExited(object sender, Microsoft.UI.Xaml.Input.PointerRoutedEventArgs e)
    {
        if (sender is Grid grid)
        {
            var overlay = FindChild<Border>(grid, "HoverOverlay");
            if (overlay != null)
            {
                var animation = new DoubleAnimation
                {
                    To = 0,
                    Duration = TimeSpan.FromMilliseconds(200)
                };
                Storyboard.SetTarget(animation, overlay);
                Storyboard.SetTargetProperty(animation, "Opacity");
                var storyboard = new Storyboard();
                storyboard.Children.Add(animation);
                storyboard.Begin();
            }
        }
    }

    private static T? FindChild<T>(DependencyObject parent, string name) where T : DependencyObject
    {
        if (parent == null) return null;

        for (int i = 0; i < Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChild(parent, i);
            if (child is T t && (child as FrameworkElement)?.Name == name)
                return t;

            var childOfChild = FindChild<T>(child, name);
            if (childOfChild != null)
                return childOfChild;
        }

        return null;
    }

    private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        // Debounce search to avoid too many API calls
        _searchDebounceTimer?.Stop();
        _searchDebounceTimer?.Start();
    }

    private async void SearchDebounceTimer_Tick(object? sender, object e)
    {
        _searchDebounceTimer?.Stop();
        
        var query = SearchTextBox.Text.Trim();
        // Only update if different (to avoid unnecessary reloads)
        if (_viewModel.SearchQuery != query)
        {
            _viewModel.SearchQuery = string.IsNullOrEmpty(query) ? null : query;
            await LoadWallpapersAsync();
        }
    }

    private async void CategoryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CategoryComboBox.SelectedItem is ComboBoxItem item && item.Tag is string category)
        {
            _viewModel.SelectedCategory = string.IsNullOrEmpty(category) ? null : category;
            // Clear the search box when category changes (category acts as the main filter)
            SearchTextBox.Text = "";
            await LoadWallpapersAsync();
        }
    }

    private async void PurityComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (PurityComboBox.SelectedItem is ComboBoxItem item && item.Tag is string purity)
        {
            _viewModel.SelectedPurity = string.IsNullOrEmpty(purity) ? null : purity;
            await LoadWallpapersAsync();
        }
    }

    private async void ColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ColorComboBox.SelectedItem is ComboBoxItem item && item.Tag is string color)
        {
            _viewModel.SelectedColor = string.IsNullOrEmpty(color) ? null : color;
            await LoadWallpapersAsync();
        }
    }
}

