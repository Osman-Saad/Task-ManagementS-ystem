namespace TaskManagementSystem.PL.Helpers
{
    public class FileManager
    {
        private readonly IWebHostEnvironment webHost;

        public FileManager(IWebHostEnvironment webHost)
        {
            this.webHost = webHost;
        }

        public async Task<string?> UploadFile(IFormFile? file)
        {
            if (file != null)
            {
                var folderPath = Path.Combine(webHost.WebRootPath, "images", "uploads");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);
                var extension = Path.GetExtension(file.FileName);
                var fileName = $"{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(folderPath, fileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await file.CopyToAsync(stream);
                return $"images/uploads/{fileName}";
            }
            return null;
        }

        public void DeleteFile(string filePath)
        {
            if (!string.IsNullOrEmpty(filePath))
            {
                var fullPath = Path.Combine(webHost.WebRootPath, filePath);
                if (File.Exists(fullPath))
                    File.Delete(fullPath);
            }
        }
    }
}
