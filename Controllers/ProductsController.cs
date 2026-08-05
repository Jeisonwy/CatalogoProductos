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




        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Product product)
        {
            if (id != product.Id)
            {
                _logger.LogWarning(
                    "Intento de actualización fallido: El id de la URL ({UrlId}) no coincide con el id del cuerpo ({BodyId}).",
                    id, product.Id);

                return BadRequest(new
                {
                    message = "El ID de la URL debe coincidir con el ID del producto."
                });
            }

            try
            {
                var existingProduct = await _service.GetByIdAsync(id);

                if (existingProduct == null)
                {
                    _logger.LogWarning(
                        "Intento de actualizar un producto inexistente. Id: {Id}",
                        id);

                    return NotFound(new
                    {
                        message = $"No existe un producto con Id = {id}."
                    });
                }

                var updatedProduct = await _service.UpdateAsync(product);

                if (updatedProduct is null)
                {
                    _logger.LogWarning(
                        "Intento de actualizar un producto inexistente. Id: {Id}",
                        id);

                    return NotFound(new
                    {
                        message = $"No existe un producto con Id = {id}."
                    });
                }

                _logger.LogInformation(
                    "Producto actualizado correctamente. Id: {Id}",
                    updatedProduct.Id);

                return Ok(updatedProduct);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al actualizar el producto con Id {Id}",
                    id);

                return StatusCode(500, new
                {
                    message = "Ocurrió un error interno al actualizar el producto."
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var product = await _service.GetByIdAsync(id);

                if (product == null)
                {
                    _logger.LogWarning("Intento de eliminar un producto inexistente. Id: {Id}", id);
                    return NotFound(new { message = $"No existe un producto con Id = {id}." });
                }

                await _service.DeleteAsync(id);

                _logger.LogInformation("Producto eliminado correctamente. Id: {Id}", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el producto con Id {Id}", id);

                return StatusCode(500, new
                {
                    message = "Ocurrió un error interno al eliminar el producto."
                });
            }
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