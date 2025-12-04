using LUXEO_SHOP.Services.Interface;
using Microsoft.Extensions.Logging;

namespace LUXEO_SHOP.Services
{
    public class ImageService : IImageService
    {
        private readonly string _imageDirectory;
        private readonly IWebHostEnvironment _environment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<ImageService> _logger;
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".bmp" };
        private readonly long _maxFileSize = 10 * 1024 * 1024; // 10MB

        public ImageService(
            IWebHostEnvironment environment,
            IHttpContextAccessor httpContextAccessor,
            ILogger<ImageService> logger)
        {
            _environment = environment;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;

            _imageDirectory = Path.Combine(
                _environment.WebRootPath ?? "wwwroot",
                "images",
                "products");

            // Create directory if it doesn't exist
            if (!Directory.Exists(_imageDirectory))
            {
                Directory.CreateDirectory(_imageDirectory);
            }
        }

        public async Task<List<string>> UploadImagesAsync(List<string> images)
        {
            var imageUrls = new List<string>();
            var tasks = new List<Task<string>>();

            foreach (var image in images)
            {
                if (string.IsNullOrWhiteSpace(image))
                    continue;

                tasks.Add(ProcessImageAsync(image));
            }

            var results = await Task.WhenAll(tasks);
            imageUrls.AddRange(results.Where(url => !string.IsNullOrEmpty(url)));

            return imageUrls;
        }

        public async Task<string> UploadImageAsync(string image)
        {
            if (string.IsNullOrWhiteSpace(image))
            {
                return null;
            }

            return await ProcessImageAsync(image);
        }

        private async Task<string> ProcessImageAsync(string image)
        {
            // Check if it's a URL (like in your example: "data:image/jpeg;base64,https://localhost...")
            if (IsUrlImage(image))
            {
                return ProcessUrlImage(image);
            }
            // Check if it's a valid base64 image
            else if (IsBase64Image(image))
            {
                return await ProcessBase64ImageAsync(image);
            }
            // Check if it's already a local image path/URL
            else if (IsLocalImagePath(image))
            {
                return EnsureFullUrl(image);
            }
            else
            {
                _logger.LogWarning($"Unsupported image format: {image.Substring(0, Math.Min(100, image.Length))}");
                return null;
            }
        }

        private bool IsUrlImage(string image)
        {
            return image.Contains("base64,") && image.IndexOf("base64,") < image.IndexOf("http");
        }

        private bool IsBase64Image(string image)
        {
            if (string.IsNullOrWhiteSpace(image))
                return false;

            // Check if it's a data URL with actual base64
            if (image.StartsWith("data:image/") && image.Contains("base64,"))
            {
                var commaIndex = image.IndexOf(",") + 1;
                if (commaIndex > 0 && commaIndex < image.Length)
                {
                    var base64Part = image.Substring(commaIndex);
                    return IsValidBase64String(base64Part);
                }
            }

            return false;
        }

        private bool IsLocalImagePath(string image)
        {
            if (string.IsNullOrWhiteSpace(image))
                return false;

            return image.Contains("/images/products/") ||
                   image.StartsWith("images/products/") ||
                   Path.GetExtension(image).ToLowerInvariant() switch
                   {
                       ".jpg" or ".jpeg" or ".png" or ".gif" or ".webp" or ".bmp" => true,
                       _ => false
                   };
        }

        private string ProcessUrlImage(string image)
        {
            try
            {
                _logger.LogInformation($"Processing URL image: {image.Substring(0, Math.Min(100, image.Length))}");

                // The format is: "data:image/jpeg;base64,/images/products/2da507e1-00e1-477d-b800-03713bcb25c4.webp"
                // Extract everything after "base64," and convert to full URL

                var base64Marker = "base64,";
                var base64Index = image.IndexOf(base64Marker, StringComparison.OrdinalIgnoreCase);

                if (base64Index > 0 && base64Index + base64Marker.Length < image.Length)
                {
                    var pathOrUrl = image.Substring(base64Index + base64Marker.Length).Trim();

                    _logger.LogInformation($"Extracted path/URL: {pathOrUrl}");

                    // If it's already a full URL starting with http:// or https://
                    if (pathOrUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                        pathOrUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                    {
                        // Return full URL as-is
                        _logger.LogInformation($"Returning existing full URL: {pathOrUrl}");
                        return pathOrUrl;
                    }

                    // If it's a relative path starting with /images/products/
                    if (pathOrUrl.StartsWith("/images/products/", StringComparison.OrdinalIgnoreCase))
                    {
                        // Convert relative path to full URL
                        var fullUrl = ConvertRelativePathToFullUrl(pathOrUrl);
                        _logger.LogInformation($"Converted relative path to full URL: {fullUrl}");
                        return fullUrl;
                    }

                    // If it's just a filename like "2da507e1-00e1-477d-b800-03713bcb25c4.webp"
                    if (IsImageFileName(pathOrUrl))
                    {
                        // Assume it's in the products directory
                        var fullUrl = GenerateImageUrl(pathOrUrl);
                        _logger.LogInformation($"Converted filename to full URL: {fullUrl}");
                        return fullUrl;
                    }

                    _logger.LogWarning($"Extracted string is not a valid image path/URL: {pathOrUrl}");
                }
                else
                {
                    _logger.LogWarning($"No 'base64,' marker found in image string");
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing URL image");
                return null;
            }
        }

        private string ConvertRelativePathToFullUrl(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return relativePath;

            var request = _httpContextAccessor.HttpContext?.Request;
            if (request == null)
            {
                // Fallback without HttpContext - return the relative path as-is
                return relativePath;
            }

            // Remove leading slash if present (for consistency)
            var cleanPath = relativePath.StartsWith("/") ? relativePath : "/" + relativePath;

            // Generate full URL
            return $"{request.Scheme}://{request.Host}{cleanPath}";
        }

        private bool IsImageFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return false;

            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return _allowedExtensions.Contains(extension);
        }
        private async Task<string> ProcessBase64ImageAsync(string base64Image)
        {
            try
            {
                // Extract the base64 data
                var base64Data = ExtractBase64Data(base64Image);

                if (string.IsNullOrEmpty(base64Data))
                {
                    _logger.LogWarning("Invalid base64 image format");
                    return null;
                }

                // Validate base64 data
                if (!IsValidBase64String(base64Data))
                {
                    _logger.LogWarning("Invalid base64 data");
                    return null;
                }

                // Decode base64 to bytes
                var imageBytes = Convert.FromBase64String(base64Data);

                // Validate file size
                if (imageBytes.Length > _maxFileSize)
                {
                    _logger.LogWarning($"Image size {imageBytes.Length} exceeds maximum allowed size {_maxFileSize}");
                    return null;
                }

                // Validate image format
                var imageFormat = GetImageFormat(imageBytes);
                if (imageFormat == ImageFormat.Unknown)
                {
                    _logger.LogWarning("Unknown or invalid image format");
                    return null;
                }

                // Generate unique filename with proper extension
                var extension = GetFileExtension(imageFormat);
                var fileName = $"{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(_imageDirectory, fileName);

                // Save file
                await File.WriteAllBytesAsync(filePath, imageBytes);

                // Generate URL
                var imageUrl = GenerateImageUrl(fileName);

                _logger.LogInformation($"Image uploaded successfully: {fileName}");
                return imageUrl;
            }
            catch (FormatException ex)
            {
                _logger.LogError(ex, "Invalid base64 string format");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error uploading image: {ex.Message}");
                return null;
            }
        }

        private string ExtractBase64Data(string base64Image)
        {
            if (string.IsNullOrWhiteSpace(base64Image))
                return null;

            // Remove data URL prefix if present
            if (base64Image.StartsWith("data:image/"))
            {
                var commaIndex = base64Image.IndexOf(",");
                if (commaIndex > 0 && commaIndex < base64Image.Length - 1)
                {
                    var base64Part = base64Image.Substring(commaIndex + 1);

                    // Additional check to ensure it's actually base64 and not a URL
                    if (!base64Part.StartsWith("http"))
                    {
                        return base64Part;
                    }
                }
            }

            // Assume it's already pure base64
            return base64Image.Trim();
        }

        private bool IsValidBase64String(string base64String)
        {
            if (string.IsNullOrWhiteSpace(base64String))
                return false;

            // Basic validation
            try
            {
                // Check if string length is a multiple of 4
                if (base64String.Length % 4 != 0)
                    return false;

                // Check for valid base64 characters
                var regex = new System.Text.RegularExpressions.Regex(
                    @"^[a-zA-Z0-9\+/]*={0,2}$");

                if (!regex.IsMatch(base64String))
                    return false;

                // Try to decode it (this will throw if invalid)
                Convert.FromBase64String(base64String);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private string EnsureFullUrl(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return imagePath;

            // If it's already a full URL, return it
            if (imagePath.StartsWith("http://") || imagePath.StartsWith("https://"))
                return imagePath;

            // If it starts with /, it's a relative URL
            if (imagePath.StartsWith("/"))
                return GenerateImageUrl(imagePath.TrimStart('/'));

            // If it's just a filename, assume it's in the products directory
            if (!imagePath.Contains("/"))
                return GenerateImageUrl(imagePath);

            // For other cases, return as-is
            return imagePath;
        }

        private enum ImageFormat
        {
            Unknown,
            Jpeg,
            Png,
            Gif,
            Bmp,
            Webp
        }

        private ImageFormat GetImageFormat(byte[] bytes)
        {
            if (bytes.Length < 8)
                return ImageFormat.Unknown;

            // Check for JPEG
            if (bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF)
                return ImageFormat.Jpeg;

            // Check for PNG
            if (bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47)
                return ImageFormat.Png;

            // Check for GIF
            if (bytes[0] == 0x47 && bytes[1] == 0x49 && bytes[2] == 0x46)
                return ImageFormat.Gif;

            // Check for BMP
            if (bytes[0] == 0x42 && bytes[1] == 0x4D)
                return ImageFormat.Bmp;

            // Check for WebP
            if (bytes[0] == 0x52 && bytes[1] == 0x49 && bytes[2] == 0x46 && bytes[3] == 0x46 &&
                bytes[8] == 0x57 && bytes[9] == 0x45 && bytes[10] == 0x42 && bytes[11] == 0x50)
                return ImageFormat.Webp;

            return ImageFormat.Unknown;
        }

        private string GetFileExtension(ImageFormat format)
        {
            return format switch
            {
                ImageFormat.Jpeg => ".jpg",
                ImageFormat.Png => ".png",
                ImageFormat.Gif => ".gif",
                ImageFormat.Bmp => ".bmp",
                ImageFormat.Webp => ".webp",
                _ => ".jpg" // default fallback
            };
        }

        public string GetImageUrl(string imageName)
        {
            if (string.IsNullOrWhiteSpace(imageName))
                return string.Empty;

            return GenerateImageUrl(imageName);
        }

        private string GenerateImageUrl(string fileName)
        {
            var request = _httpContextAccessor.HttpContext?.Request;
            if (request == null)
            {
                // Fallback for scenarios without HttpContext
                return $"/images/products/{fileName}";
            }

            // Remove any leading slash or directory path
            var cleanFileName = Path.GetFileName(fileName);

            return $"{request.Scheme}://{request.Host}/images/products/{cleanFileName}";
        }

        public async Task<bool> DeleteImageAsync(string imageUrl)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(imageUrl))
                    return false;

                // Extract filename from URL
                var fileName = Path.GetFileName(imageUrl);
                if (string.IsNullOrEmpty(fileName))
                    return false;

                var filePath = Path.Combine(_imageDirectory, fileName);

                if (File.Exists(filePath))
                {
                    await Task.Run(() => File.Delete(filePath));
                    _logger.LogInformation($"Image deleted successfully: {fileName}");
                    return true;
                }

                _logger.LogWarning($"Image not found: {fileName}");
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting image: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteImagesAsync(List<string> imageUrls)
        {
            if (imageUrls == null || !imageUrls.Any())
                return true;

            var deleteTasks = imageUrls.Select(url => DeleteImageAsync(url));
            var results = await Task.WhenAll(deleteTasks);

            return results.All(result => result);
        }

        public async Task<string> ResizeAndUploadImageAsync(string base64Image, int maxWidth, int maxHeight)
        {
            // This method would require additional image processing library like ImageSharp or System.Drawing
            // For now, it's a placeholder structure
            _logger.LogInformation("Image resizing functionality requires additional implementation");

            // For now, just upload the original image
            return await UploadImageAsync(base64Image);
        }
    }
}