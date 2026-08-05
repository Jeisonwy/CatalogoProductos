using CatalogoProductosAPI.Models;

namespace CatalogoProductosAPI.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllAsync();

        Task<Product?> GetByIdAsync(int id);

        Task<Product> CreateAsync(Product product);

        Task<Product?> UpdateAsync(Product product);

        Task<bool> DeleteAsync(int id);

        Task<IEnumerable<Product>> SearchProductsAsync(string? name, string? category, string? sortBy);
    }
}