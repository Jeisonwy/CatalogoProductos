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
        public async Task<ActionResult<Product>> Create([FromBody] Product product)
        {
            if (product.Id > 0)
            {
                _logger.LogWarning("Intento de creación fallido: El usuario envió un ID ({Id}).", product.Id);
                return BadRequest(new { message = "No debes enviar el campo 'Id' al crear un nuevo producto. El sistema lo genera automáticamente." });
            }

            try
            {
                var createdProduct = await _service.CreateAsync(product);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = createdProduct.Id },
                    createdProduct);
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Error al intentar crear el producto: {ProductName}", product.Name);

                return StatusCode(500, new { message = "Ocurrió un error interno en el servidor al guardar el producto. Por favor, intente más tarde." });
            }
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
                
                var products = await _service.SearchProductsAsync(name, category, sortBy);

                if (!products.Any())
                {
                    return Ok(new List<Product>());
                }

                return Ok(products);
            }
            catch (Exception ex)
            {
                
                _logger.LogError(ex, "Error crítico al buscar productos con los parámetros name: {Name}, category: {Category}", name, category);
                return StatusCode(500, "Ocurrió un error interno en el servidor. Por favor, intente más tarde.");
            }
        }
    
}


}