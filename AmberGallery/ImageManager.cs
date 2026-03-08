using ImageMagick;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace AmberGallery
{
    public class ImageManager
    {
        private readonly string? apiKey;
        private readonly string? apiBaseUrl;
        private readonly string? albumId;
        private readonly string imageDir;

        public string ImageDir => imageDir;
        public string ImageUrlBase { get; }

        private const int fetchDelayMilliseconds = 1 * 60 * 60 * 1000;

        List<Image> images = new();

        public ImageManager()
        {
            apiKey = Environment.GetEnvironmentVariable("IMMICH_API_KEY");
            apiBaseUrl = Environment.GetEnvironmentVariable("IMMICH_API_BASE_URL");
            albumId = Environment.GetEnvironmentVariable("IMMICH_ALBUM_ID");
            imageDir = Environment.GetEnvironmentVariable("IMAGE_DIR") ?? Path.Combine("wwwroot", "Images");
            ImageUrlBase = "~/" + Path.GetFileName(imageDir.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));

            if (string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(apiBaseUrl))
            {
                throw new InvalidOperationException("API key or base URL is not set in environment variables.");
            }

            // Ensure directories exist
            Directory.CreateDirectory(imageDir);
            Directory.CreateDirectory(Path.Combine(imageDir, "highres"));
            Directory.CreateDirectory(Path.Combine(imageDir, "thumbs"));

            StartFetchTask();
        }

        private void StartFetchTask()
        {
            // Load existing metadata if available
            string metadataPath = Path.Combine("metadata.json");
            if (File.Exists(metadataPath))
            {
                string metadataJson = File.ReadAllText(metadataPath);
                images = JsonSerializer.Deserialize<List<Image>>(metadataJson) ?? new List<Image>();
            }

            Task.Run(async () =>
            {
                while (true)
                {
                    try
                    {
                        await FetchImagesAsync();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error in fetch loop: " + ex);
                    }

                    await Task.Delay(fetchDelayMilliseconds);
                }
            });
        }

        private static string EnsureDotPrefix(string ext)
        {
            if (string.IsNullOrEmpty(ext))
                return ".bin";
            return ext.StartsWith('.') ? ext : "." + ext;
        }

        private static string GetExtensionFromContentType(string? mediaType, string fallback)
        {
            if (string.IsNullOrEmpty(mediaType))
                return EnsureDotPrefix(fallback);

            string mt = mediaType.ToLowerInvariant();
            return mt switch
            {
                "image/jpeg" or "image/jpg" => ".jpg",
                "image/png" => ".png",
                "image/gif" => ".gif",
                "image/webp" => ".webp",
                "image/heic" => ".heic",
                "image/heif" => ".heif",
                "image/tiff" or "image/x-tiff" => ".tiff",
                "image/svg+xml" => ".svg",
                "video/mp4" => ".mp4",
                "video/quicktime" or "video/qt" => ".mov",
                "video/x-msvideo" => ".avi",
                "video/x-ms-wmv" => ".wmv",
                "video/mpeg" => ".mpeg",
                "application/octet-stream" => EnsureDotPrefix(fallback),
                _ => EnsureDotPrefix(fallback)
            };
        }

        private async Task FetchImagesAsync()
        {
            Console.WriteLine("Starting Fetching");
            string uri = $"{apiBaseUrl}/api/albums/{albumId}?apiKey={apiKey}";
            using HttpClient client = new HttpClient();
            HttpResponseMessage response = await client.GetAsync(uri);
            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                // Process the data
                JsonObject? jsonObject = JsonSerializer.Deserialize<JsonObject>(data);

                if (jsonObject == null || !jsonObject.ContainsKey("assets"))
                {
                    Console.WriteLine("No assets found in album JSON.");
                    return;
                }

                foreach (var item in jsonObject["assets"].AsArray())
                {
                    string id = item["id"].ToString();
                    Console.WriteLine($"Starting processing for {id}");
                    string url = $"{apiBaseUrl}/api/assets/{id}/original?apiKey={apiKey}";
                    string title = item["originalFileName"]?.ToString() ?? id;
                    DateTime createdAt = DateTime.Parse(item["fileCreatedAt"].ToString());

                    if (!images.Exists(img => img.Id == id))
                    {
                        bool isVideo = item["type"].ToString().StartsWith("VIDEO");
                        // Prepare fallback extension from original file name
                        string fallbackExt = Path.GetExtension(title);
                        if (string.IsNullOrEmpty(fallbackExt))
                        {
                            fallbackExt = ".bin";
                        }

                        Console.WriteLine("Saving highres image....");
                        // Save highres image locally
                        HttpResponseMessage imgResponse = await client.GetAsync(url);
                        imgResponse.EnsureSuccessStatusCode();
                        byte[] imgData = await imgResponse.Content.ReadAsByteArrayAsync();

                        string mediaTypeHigh = imgResponse.Content.Headers.ContentType?.MediaType;
                        string highresExt = GetExtensionFromContentType(mediaTypeHigh, fallbackExt);

                        string localPath = Path.Combine(imageDir, "highres", id + highresExt);
                        await File.WriteAllBytesAsync(localPath, imgData);

                        if (highresExt == ".heic" || highresExt == ".heif" || highresExt == ".avif")
                        {
                            using (MagickImage image = new MagickImage(localPath))
                            {
                                image.Format = MagickFormat.Jpeg;
                                // Save frame as jpg
                                image.Write(Path.Combine(imageDir, "highres", id + ".jpg"));
                            }
                            highresExt = ".jpg";
                            File.Delete(localPath);
                        }

                        Console.WriteLine($"Downloaded and saved image: {title} -> {localPath}");

                        Console.WriteLine("Saving thumbnail image....");
                        // Save thumbnail
                        string thumbUrl = $"{apiBaseUrl}/api/assets/{id}/thumbnail?apiKey={apiKey}";
                        HttpResponseMessage thumbResponse = await client.GetAsync(thumbUrl);
                        thumbResponse.EnsureSuccessStatusCode();
                        byte[] thumbData = await thumbResponse.Content.ReadAsByteArrayAsync();

                        string mediaTypeThumb = thumbResponse.Content.Headers.ContentType?.MediaType;
                        // For thumbnail fallback use the original fallback but thumbnails are commonly JPEG
                        string thumbFallback = ".jpg";
                        if (string.IsNullOrEmpty(mediaTypeThumb))
                        {
                            // If thumbnail content type missing, try to use fallback from original title
                            thumbFallback = fallbackExt;
                        }

                        string thumbExt = GetExtensionFromContentType(mediaTypeThumb, thumbFallback);
                        string thumbPath = Path.Combine(imageDir, "thumbs", id + thumbExt);
                        await File.WriteAllBytesAsync(thumbPath, thumbData);
                        Console.WriteLine($"Downloaded and saved thumbnail: {title} -> {thumbPath}");

                        images.Add(new Image(id, url, title, isVideo, createdAt, highresExt));
                    }
                }

                Console.WriteLine("Finished Fetching Images.");

                // Save metadata to JSON file
                string metadataPath = Path.Combine("metadata.json");
                string metadataJson = JsonSerializer.Serialize(images, new JsonSerializerOptions { WriteIndented = true });
                await File.WriteAllTextAsync(metadataPath, metadataJson);
                Console.WriteLine("Saved metadata to JSON file.");
            }
            else
            {
                Console.WriteLine("Error fetching images: " + response.StatusCode);
            }
        }

        public List<Image> GetImages()
        {
            return images;
        }

        public string GetLastestImage() { 
            if (images.Count == 0) return "";
            images.Sort((a, b) => b.CreatedAt.CompareTo(a.CreatedAt));
            return $"{ImageUrlBase.Remove(0, 1)}/thumbs/{images[0].Id}.webp";
        }
    }
}
