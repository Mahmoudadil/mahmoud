using ProductService.Dtos.Product;
using ProductService.Models;

namespace ProductService.Services.Abstraction
{
    public interface IProductServices
    {
        Task<List<ProductDto>> GetAll();
        Task<ProductDto?> GetById(int id);
        Task<ProductDto?> Create(UpSertProductDto product);
        Task<bool> Update(int id, UpSertProductDto product);
        Task<bool> Delete(int id);
        Task<bool> ReduceQuantity(int productId, int quantity);
        Task<bool> IncreaseQuantity(int productId, int quantity);
    }
}
