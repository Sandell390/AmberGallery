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

        public IndexModel(ILogger<IndexModel> logger, ImageManager imageManager)
        {
            _logger = logger;
            _imageManager = imageManager;
        }

        public void OnGet()
        {
            Images = _imageManager.GetImages();
        }

    }
}
