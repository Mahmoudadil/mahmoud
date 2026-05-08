using ProductService.Dtos.Category;
using ProductService.Models;

namespace ProductService.Services.Abstraction
{
    public interface ICategoryServices
    {
        Task<List<CategoryDto>> GetAll();
        Task<CategoryDto?> GetById(int id);
        Task<CategoryDto?> Create(UpSertCategoryDto category);
        Task<bool> Update(int id, UpSertCategoryDto category);
        Task<bool> Delete(int id);
    }
}
