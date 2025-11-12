using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using BackdropX.Views;

namespace BackdropX;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        this.InitializeComponent();
        this.Title = "BackdropX";
        
        // Navigate to wallpapers page on startup
        ContentFrame.Navigate(typeof(WallpapersPage));
        
        // Highlight wallpapers tab
        UpdateTabState();
    }

    private void WallpapersTab_Click(object sender, RoutedEventArgs e)
    {
        ContentFrame.Navigate(typeof(WallpapersPage));
        UpdateTabState();
    }

    private void RefreshButton_Click(object sender, RoutedEventArgs e)
    {
        if (ContentFrame.Content is WallpapersPage page)
        {
            page.Refresh();
        }
    }

    private void UpdateTabState()
    {
        WallpapersTab.Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(
            Microsoft.UI.Colors.Transparent);
    }

    private void ContentFrame_NavigationFailed(object sender, Microsoft.UI.Xaml.Navigation.NavigationFailedEventArgs e)
    {
        throw new Exception("Failed to load Page " + e.SourcePageType.FullName);
    }
}

