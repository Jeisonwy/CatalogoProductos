using CatalogoProductosAPI.Models;
using CatalogoProductosAPI.Services;
using CatalogoProductosAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CatalogoProductosAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(IProductService service, ILogger<ProductsController> logger)
        {
            _service = service;
            _logger = logger; 
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetAll()
        {
            var products = await _service.GetAllAsync();

            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetById(int id)
        {
            var product = await _service.GetByIdAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);



        }

        [HttpPost]
        public async Task<ActionResult<Product>> Create(Product product)
        {
            var createdProduct = await _service.CreateAsync(product);

            return CreatedAtAction(
                nameof(GetById),
                new { id = createdProduct.Id },
                createdProduct);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            
            var product = await _service.GetByIdAsync(id);

            if (product == null)
            {
                return NotFound(); 
            }

            
            await _service.DeleteAsync(id);

            
            return NoContent();
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Product>>> Search(
                    [FromQuery] string? name,
                    [FromQuery] string? category,
                    [FromQuery] string? sortBy)
        {
            try
            {
                // CAMBIO: Ahora usamos _service en lugar de _productService para que coincida con tu variable
                var products = await _service.SearchProductsAsync(name, category, sortBy);

                if (!products.Any())
                {
                    return Ok(new List<Product>());
                }

                return Ok(products);
            }
            catch (Exception ex)
            {
                // Ahora _logger sí existe y funciona correctamente
                _logger.LogError(ex, "Error crítico al buscar productos con los parámetros name: {Name}, category: {Category}", name, category);
                return StatusCode(500, "Ocurrió un error interno en el servidor. Por favor, intente más tarde.");
            }
        }
    
}


}