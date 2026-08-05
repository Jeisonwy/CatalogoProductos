using CatalogoProductosAPI.Models;
using CatalogoProductosAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoProductosAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }
    }
}