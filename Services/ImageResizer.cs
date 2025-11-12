using System;
using System.IO;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Graphics.Imaging;
using Windows.Storage.Streams;

namespace BackdropX.Services;

public static class ImageResizer
{
    public static async Task<byte[]> ResizeImageAsync(byte[] imageBytes, int targetWidth, int targetHeight)
    {
        try
        {
            using var inputStream = new MemoryStream(imageBytes).AsRandomAccessStream();
            var decoder = await BitmapDecoder.CreateAsync(inputStream);
            
            var originalWidth = decoder.PixelWidth;
            var originalHeight = decoder.PixelHeight;
            var targetAspectRatio = (double)targetWidth / targetHeight;
            var originalAspectRatio = (double)originalWidth / originalHeight;
            
            uint cropWidth, cropHeight;
            uint cropX = 0, cropY = 0;
            
            // Calculate crop to match target aspect ratio
            if (originalAspectRatio > targetAspectRatio)
            {
                // Image is wider - crop width
                cropHeight = originalHeight;
                cropWidth = (uint)(originalHeight * targetAspectRatio);
                cropX = (originalWidth - cropWidth) / 2; // Center the crop
            }
            else
            {
                // Image is taller - crop height
                cropWidth = originalWidth;
                cropHeight = (uint)(originalWidth / targetAspectRatio);
                cropY = (originalHeight - cropHeight) / 2; // Center the crop
            }
            
            // Scale the cropped image to target dimensions
            var scaleX = (double)targetWidth / cropWidth;
            var scaleY = (double)targetHeight / cropHeight;
            var scale = Math.Min(scaleX, scaleY); // Should be equal, but use min to be safe
            
            var newWidth = (uint)(cropWidth * scale);
            var newHeight = (uint)(cropHeight * scale);
            
            // Create transform to crop and resize
            var transform = new BitmapTransform
            {
                Bounds = new BitmapBounds
                {
                    X = cropX,
                    Y = cropY,
                    Width = cropWidth,
                    Height = cropHeight
                },
                ScaledWidth = newWidth,
                ScaledHeight = newHeight,
                InterpolationMode = BitmapInterpolationMode.Fant
            };
            
            // Get pixel data with crop and resize
            var pixelData = await decoder.GetPixelDataAsync(
                decoder.BitmapPixelFormat,
                decoder.BitmapAlphaMode,
                transform,
                ExifOrientationMode.RespectExifOrientation,
                ColorManagementMode.ColorManageToSRgb);
            
            // Create final bitmap with exact target dimensions
            using var outputStream = new InMemoryRandomAccessStream();
            var encoder = await BitmapEncoder.CreateAsync(BitmapEncoder.BmpEncoderId, outputStream);
            
            // If the scaled size doesn't match target exactly, center it
            if (newWidth == (uint)targetWidth && newHeight == (uint)targetHeight)
            {
                // Perfect match - use directly
                encoder.SetPixelData(
                    decoder.BitmapPixelFormat,
                    decoder.BitmapAlphaMode,
                    (uint)targetWidth,
                    (uint)targetHeight,
                    decoder.DpiX,
                    decoder.DpiY,
                    pixelData.DetachPixelData());
            }
            else
            {
                // Need to center on target canvas
                encoder.SetPixelData(
                    decoder.BitmapPixelFormat,
                    decoder.BitmapAlphaMode,
                    (uint)targetWidth,
                    (uint)targetHeight,
                    decoder.DpiX,
                    decoder.DpiY,
                    CreateCenteredPixelData(pixelData.DetachPixelData(), newWidth, newHeight, (uint)targetWidth, (uint)targetHeight, decoder.BitmapPixelFormat));
            }
            
            await encoder.FlushAsync();
            
            // Read the resized image
            outputStream.Seek(0);
            var buffer = new byte[outputStream.Size];
            await outputStream.ReadAsync(buffer.AsBuffer(), (uint)outputStream.Size, InputStreamOptions.None);
            
            return buffer;
        }
        catch (Exception ex)
        {
            // If resizing fails, return original image
            System.Diagnostics.Debug.WriteLine($"Failed to resize image: {ex.Message}");
            return imageBytes;
        }
    }

    private static byte[] CreateCenteredPixelData(byte[] sourcePixels, uint sourceWidth, uint sourceHeight, uint targetWidth, uint targetHeight, BitmapPixelFormat format)
    {
        var bytesPerPixel = format == BitmapPixelFormat.Bgra8 ? 4 : 4; // Default to 4 bytes per pixel
        
        // Create target buffer filled with black (0x00)
        var targetBuffer = new byte[targetWidth * targetHeight * bytesPerPixel];
        
        // Calculate centering offsets
        var offsetX = (targetWidth - sourceWidth) / 2;
        var offsetY = (targetHeight - sourceHeight) / 2;
        
        // Copy source pixels to centered position in target buffer
        for (uint y = 0; y < sourceHeight; y++)
        {
            var sourceIndex = (int)(y * sourceWidth * bytesPerPixel);
            var targetIndex = (int)(((offsetY + y) * targetWidth + offsetX) * bytesPerPixel);
            if (targetIndex >= 0 && targetIndex + sourceWidth * bytesPerPixel <= targetBuffer.Length)
            {
                Array.Copy(sourcePixels, sourceIndex, targetBuffer, targetIndex, (int)(sourceWidth * bytesPerPixel));
            }
        }
        
        return targetBuffer;
    }
}

