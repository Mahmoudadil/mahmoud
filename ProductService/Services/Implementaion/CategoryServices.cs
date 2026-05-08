using Microsoft.EntityFrameworkCore;
using ProductService.Database;
using ProductService.Dtos.Category;
using ProductService.Helper;
using ProductService.Models;
using ProductService.Services.Abstraction;

namespace ProductService.Services.Implementaion
{
    public class CategoryServices : ICategoryServices
    {
        private readonly ProductDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly string _baseUrl;
        private const string FolderName = "Category";
        public CategoryServices(ProductDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
            _baseUrl = _configuration["ServerSettings:BaseUrl"] ?? "";

        }

        private string BuildImageUrl(string imageName)
        {
            return $"{_baseUrl}/Images/{FolderName}/{imageName}";
        }

        public async Task<List<CategoryDto>> GetAll()
        {
            var data = await _context.Categories
                                 .Select(c => new CategoryDto
                                 {
                                     Id = c.Id,
                                     Name = c.Name,
                                     Description = c.Description,
                                     Image = c.Image
                                 })
                                 .ToListAsync();
            foreach (var item in data)
            {
                if (!string.IsNullOrEmpty(item.Image))
                    item.Image = BuildImageUrl(item.Image);
            }

            return data;
        }

        public async Task<CategoryDto?> GetById(int id)
        {
            var data = await _context.Categories
                                .Select(c => new CategoryDto
                                {
                                    Id = c.Id,
                                    Name = c.Name,
                                    Description = c.Description,
                                    Image = c.Image
                                }).FirstOrDefaultAsync(e => e.Id == id);

            if (!string.IsNullOrEmpty(data?.Image))
                data.Image = BuildImageUrl(data.Image);

            return data;
        }

        public async Task<CategoryDto?> Create(UpSertCategoryDto dto)
        {
            string? uploadedImageName = null;
            try
            {
                if (dto.ImageUrl != null)
                {
                    var imagePath = await FileManager.UploadImage(FolderName, dto.ImageUrl);
                    if (imagePath != null)
                    {
                        uploadedImageName = imagePath;
                        dto.Image = imagePath;
                    }
                    else
                        return null;
                }
                var newCategory = new Category
                {
                    Name = dto.Name,
                    Description = dto.Description,
                    Image = dto.Image
                };

                await _context.Categories.AddAsync(newCategory);
                await _context.SaveChangesAsync();
                return new CategoryDto
                {
                    Id = newCategory.Id,
                    Name = newCategory.Name,
                    Description = newCategory.Description,
                    Image = BuildImageUrl(newCategory.Image),
                };

            }
            catch
            {
                if (!string.IsNullOrEmpty(uploadedImageName))
                    await FileManager.RemoveImage(FolderName, uploadedImageName);

                return null;
            }

        }

        public async Task<bool> Update(int id, UpSertCategoryDto dto)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return false;

            string? newImage = null;
            var oldImage = category.Image;

            try
            {
                if (dto.ImageUrl != null)
                {
                    var imagePath = await FileManager.UploadImage(FolderName, dto.ImageUrl);
                    if (imagePath != null)
                    {
                        newImage = imagePath;
                    }

                    else
                        return false;
                }

                category.Name = dto.Name;
                category.Description = dto.Description;
                category.Image = newImage ?? oldImage;

                await _context.SaveChangesAsync();

                if (newImage != null && oldImage != null)
                    await FileManager.RemoveImage(FolderName, oldImage);

                return true;
            }
            catch
            {
                if (newImage != null)
                    await FileManager.RemoveImage(FolderName, newImage);

                return false;
            }

        }

        public async Task<bool> Delete(int id)
        {
            var category = await _context.Categories
               .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return false;

            try
            {
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();

                if (!string.IsNullOrEmpty(category.Image))
                    await FileManager.RemoveImage(FolderName, category.Image);

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
