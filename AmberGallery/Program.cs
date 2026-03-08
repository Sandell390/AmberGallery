using Microsoft.Extensions.FileProviders;

namespace AmberGallery
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages();

            builder.Services.AddSingleton<ImageManager>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
            }

            app.UseRouting();

            app.UseAuthorization();
            app.UseStaticFiles();

            // Serve images from IMAGE_DIR, mounting it at the URL path derived from the directory name
            var imageManager = app.Services.GetRequiredService<ImageManager>();
            string imageRequestPath = "/" + imageManager.ImageUrlBase.TrimStart('~', '/');
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(Path.GetFullPath(imageManager.ImageDir)),
                RequestPath = imageRequestPath
            });

            app.UseStaticFiles(); // For wwwroot

            app.MapStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();

            app.Run();
        }
    }
}
