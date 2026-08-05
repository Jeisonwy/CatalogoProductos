using CatalogoProductosAPI.Models;

namespace CatalogoProductosAPI.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();

        Task<Product?> GetByIdAsync(int id);

        Task<Product> CreateAsync(Product product);

        Task<Product?> UpdateAsync(Product product);

        Task<bool> DeleteAsync(int id);

        Task<IEnumerable<Product>> SearchAsync(string? name, string? category, string? sortBy);
    }
}