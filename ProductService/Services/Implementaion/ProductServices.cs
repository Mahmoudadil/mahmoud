using Microsoft.EntityFrameworkCore;
using ProductService.Database;
using ProductService.Dtos.Product;
using ProductService.Helper;
using ProductService.Models;
using ProductService.Services.Abstraction;
using static Confluent.Kafka.ConfigPropertyNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProductService.Services.Implementaion
{
    public class ProductServices:IProductServices
    {
        private readonly ProductDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly string _baseUrl;
        private const string FolderName = "Product";
        public ProductServices(ProductDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
            _baseUrl = _configuration["ServerSettings:BaseUrl"] ?? "";
        }
        private string BuildImageUrl(string imageName)
        {
            return $"{_baseUrl}/Images/{FolderName}/{imageName}";
        }
        public async Task<List<ProductDto>> GetAll()
        {
            var data= await _context.Products
                                 .Select(p => new ProductDto
                                 {
                                     Id = p.Id,
                                     Name = p.Name,
                                     Description = p.Description,
                                     Quantity = p.Quantity,
                                     CategoryName = p.Category.Name,
                                     Price = p.Price,
                                     Image = p.Image

                                 })
                                 .ToListAsync();
            foreach (var product in data)
            {
                if (!string.IsNullOrEmpty(product.Image))
                {
                    product.Image = BuildImageUrl(product.Image);
                }
            }
            return data;
        }

        public async Task<ProductDto?> GetById(int id)
        {
            var product = await _context.Products
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Quantity = p.Quantity,
                    CategoryName = p.Category.Name,
                    Price = p.Price,
                    Image = p.Image

                })
                .FirstOrDefaultAsync(p => p.Id == id);

            if (!string.IsNullOrEmpty(product?.Image))
                product.Image = BuildImageUrl(product.Image);

            return product;
        }

        public async Task<ProductDto?> Create(UpSertProductDto dto)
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

                var newProduct = new Product
                {
                    Name = dto.Name,
                    Description = dto.Description,
                    Quantity = dto.Quantity,
                    CategoryId = dto.CategoryId,
                    Price = dto.Price,
                    Image=dto.Image
                    
                };

                await _context.Products.AddAsync(newProduct);
                await _context.SaveChangesAsync();
                var resul = await _context.Products
                    .Select(e => new ProductDto
                    {
                        Id = e.Id,
                        Name = e.Name,
                        Description= e.Description,
                        CategoryName=e.Category.Name,
                        Price=e.Price,
                        Image=e.Image
                    }).FirstOrDefaultAsync();   
                if(!string.IsNullOrEmpty(resul.Image))
                {
                    resul.Image =BuildImageUrl(resul.Image);
                }
                return resul;
            }
            catch
            {
                if (!string.IsNullOrEmpty(uploadedImageName))
                    await FileManager.RemoveImage(FolderName, uploadedImageName);

                return null;
            }
            
        }

        public async Task<bool> Update(int id, UpSertProductDto product)
        {
            var existing =await _context.Products.FirstOrDefaultAsync(e=>e.Id == id);
            if (existing == null) return false;

            string? newImage = null;
            var oldImage = existing.Image;

            try
            {
                if (product.ImageUrl != null)
                {
                    var imagePath = await FileManager.UploadImage(FolderName, product.ImageUrl);
                    if (imagePath != null)
                    {
                        newImage = imagePath;
                    }

                    else
                        return false;
                }

                existing.Name = product.Name;
                existing.Description = product.Description;
                existing.Quantity = product.Quantity;
                existing.CategoryId = product.CategoryId;
                existing.Price = product.Price;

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
            var product =await _context.Products.FirstOrDefaultAsync(e => e.Id == id);
            if (product == null)
                return false;

            try
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();

                if (!string.IsNullOrEmpty(product.Image))
                    await FileManager.RemoveImage(FolderName, product.Image);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ReduceQuantity(int productId, int quantity)
        {
            var product =await _context.Products.FirstOrDefaultAsync(e => e.Id == productId);
            if (product == null)
                return false;
            if(product.Quantity < quantity)
                return false;

            product.Quantity -= quantity;
            //_context.Products.Update(product);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> IncreaseQuantity(int productId, int quantity)
        {
            var product =await _context.Products.FirstOrDefaultAsync(e => e.Id == productId);
            if (product == null)
                return false;
            product.Quantity += quantity;
            //_context.Products.Update(product);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
