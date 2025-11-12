using System;
using System.Runtime.InteropServices;
using Microsoft.UI.Windowing;

namespace BackdropX.Services;

public static class DisplayService
{
    [DllImport("user32.dll")]
    private static extern int GetSystemMetrics(int nIndex);

    private const int SM_CXSCREEN = 0;
    private const int SM_CYSCREEN = 1;

    public static string GetScreenResolution()
    {
        try
        {
            // Get primary display resolution
            var width = GetSystemMetrics(SM_CXSCREEN);
            var height = GetSystemMetrics(SM_CYSCREEN);
            return $"{width}x{height}";
        }
        catch
        {
            // Fallback to common resolution
            return "1920x1080";
        }
    }

    public static (int Width, int Height) GetScreenResolutionDimensions()
    {
        try
        {
            var width = GetSystemMetrics(SM_CXSCREEN);
            var height = GetSystemMetrics(SM_CYSCREEN);
            return (width, height);
        }
        catch
        {
            return (1920, 1080);
        }
    }

    public static double GetScreenAspectRatio()
    {
        var (width, height) = GetScreenResolutionDimensions();
        return (double)width / height;
    }

    public static string GetAspectRatioName()
    {
        var ratio = GetScreenAspectRatio();
        
        // Common aspect ratios (with some tolerance)
        if (Math.Abs(ratio - 16.0/9.0) < 0.1) return "16:9";
        if (Math.Abs(ratio - 21.0/9.0) < 0.1) return "21:9";
        if (Math.Abs(ratio - 32.0/9.0) < 0.1) return "32:9";
        if (Math.Abs(ratio - 16.0/10.0) < 0.1) return "16:10";
        if (Math.Abs(ratio - 4.0/3.0) < 0.1) return "4:3";
        if (Math.Abs(ratio - 5.0/4.0) < 0.1) return "5:4";
        if (Math.Abs(ratio - 3.0/2.0) < 0.1) return "3:2";
        if (Math.Abs(ratio - 1.0) < 0.1) return "1:1";
        
        // Return the actual ratio if it doesn't match common ones
        return $"{ratio:F2}:1";
    }
}

