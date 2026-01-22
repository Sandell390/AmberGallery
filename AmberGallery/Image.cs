namespace AmberGallery
{
    public class Image
    {
        public string Id { get; set; }
        public string Url { get; set; }
        public string Title { get; set; }

        public string Extension { get; set; }
        public bool IsVideo { get; set; }

        public DateTime CreatedAt { get; set; }
        public Image(string id, string url, string title, bool isVideo, DateTime createdAt, string extension)
        {
            Id = id;
            Url = url;
            IsVideo = isVideo;
            Title = title;
            Extension = extension;
            CreatedAt = createdAt;
        }
    }
}
