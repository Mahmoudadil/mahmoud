namespace ProductService.Helper
{
    public static class FileManager
    {
        public static async Task<string> UploadImage(string FolderName, IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName).ToLower();

            string imageName = Guid.NewGuid().ToString() + ".jpg";
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot/Images/" + FolderName, imageName);
            using (var stream = System.IO.File.Create(filePath))
            {
                await file.CopyToAsync(stream);
                //return imageName;
            }
            return imageName;


        }
        public static async Task<bool> RemoveImage(string FolderName, string fileName)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot/Images/" + FolderName, fileName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                return true;
            }
            else
                return false;
        }
    }
}
