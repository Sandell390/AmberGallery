using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace AmberGallery.Pages
{
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly ImageManager _imageManager;

        public List<Image> Images { get; set; } = new List<Image>();
        public string ImageUrlBase { get; set; } = string.Empty;

        public IndexModel(ILogger<IndexModel> logger, ImageManager imageManager)
        {
            _logger = logger;
            _imageManager = imageManager;
        }

        public void OnGet()
        {
            Images = _imageManager.GetImages();
            Images.Sort((a, b) => b.CreatedAt.CompareTo(a.CreatedAt));
            ImageUrlBase = _imageManager.ImageUrlBase;
        }

        public string GetNextHighResImageUrl(Image image)
        {
            
            if (Images.IndexOf(image) == Images.Count - 1)
            {
                return "";
            }

            Image nextImage = Images[Images.IndexOf(image) + 1];
            if (nextImage != null)
            {
                return $"{ImageUrlBase}/highres/{nextImage.Id}{nextImage.Extension}";
            }
            else
            {
                return "";
            }

        }

        public string GetPreviousHighResImageUrl(Image image)
        {
            if (Images.IndexOf(image) == 0)
            {
                return "";
            }

            Image previousImage = Images[Images.IndexOf(image) - 1];
            if (previousImage != null)
            {
                return $"{ImageUrlBase}/highres/{previousImage.Id}{previousImage.Extension}";
            }
            else
            {
                return "";
            }
        }
    }
}
