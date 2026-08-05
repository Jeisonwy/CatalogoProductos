using CatalogoProductosAPI.Models;
using CatalogoProductosAPI.Repositories.Interfaces;
using CatalogoProductosAPI.Services.Interfaces;

namespace CatalogoProductosAPI.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly ILogger<ProductService> _logger;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Product> CreateAsync(Product product)
        {
            
            return await _repository.CreateAsync(product);
        }

        public async Task<Product?> UpdateAsync(Product product)
        {
            return await _repository.UpdateAsync(product);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }


        public ProductService(IProductRepository repository, ILogger<ProductService> logger)
        {
            _repository = repository;
            _logger = logger;
        }


        public async Task<IEnumerable<Product>> SearchProductsAsync(string? name, string? category, string? sortBy)
        {
            
            _logger.LogInformation("Iniciando búsqueda de productos. Nombre: {Name}, Categoría: {Category}, Orden: {SortBy}", name, category, sortBy);


            var results = await _repository.SearchAsync(name, category, sortBy);

            _logger.LogInformation("Búsqueda finalizada. Se encontraron {Count} productos.", results.Count());

            return results;
        }
    }
}