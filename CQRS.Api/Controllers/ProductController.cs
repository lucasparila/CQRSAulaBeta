using CQRS.Application.Commands;
using CQRS.Application.Handlers;
using CQRS.Domain.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CQRS.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly CreateProductHandler _createProductHandler;
        private readonly GetProductByIdHandler _getProductByIdHandler;
        private readonly GetAllProductsHandler _getAllProductsHandler;
        public ProductController(CreateProductHandler createProductHandler, GetProductByIdHandler getProductByIdHandler, GetAllProductsHandler getAllProductsHandler)
        {
            _createProductHandler = createProductHandler;
            _getProductByIdHandler = getProductByIdHandler;
            _getAllProductsHandler = getAllProductsHandler;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductCommand command)
        {
            var result = await _createProductHandler.Handle(command);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDTO>> GetProductById(int id)
        {
            var product = await _getProductByIdHandler.Handle(id);
            if (product is null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        [HttpGet("All")]
        public async Task<ActionResult<List<ProductDTO>>> GetAllProduct()
        {
            var products = await _getAllProductsHandler.GetAllproducts();
            return Ok(products);
        }
    }
}
