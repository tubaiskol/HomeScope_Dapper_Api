using HomeScope_Dapper_Api.DTOs.ProductDTOs;
using HomeScope_Dapper_Api.Repositories.ProductRepository;
using HomeScope_Dapper_Api.Repositories.StatisticsRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _productRepository;
        private readonly IStatisticsRepository _statisticsRepository;

        public ProductsController(IProductRepository productRepository, IStatisticsRepository statisticsRepository)
        {
            _productRepository = productRepository;
            _statisticsRepository = statisticsRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _productRepository.GetAllProductsAsync();
            return Ok(products);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto createProductDto)
        {
            await _productRepository.CreateProductAsync(createProductDto);
            return Ok("Product created successfully.");
        }

        [HttpGet("with-category")]
        public async Task<IActionResult> GetAllProductsWithCategory()
        {
            var productsWithCategory = await _productRepository.GetAllProductsWithCategoryAsync();
            return Ok(productsWithCategory);
        }

        [HttpGet("last-5-product-list")]
        public async Task<ActionResult<List<ResultProductWithCategoryDto>>> GetLatestProducts()
        {
            var products = await _statisticsRepository.GetLatestProductsAsync();
            return Ok(products);
        }

        [HttpGet("{productId:int}")]
        public async Task<IActionResult> GetProductById(int productId)
        {
            var product = await _productRepository.GetProductByIdAsync(productId);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        [HttpPut("{productId:int}")]
        public async Task<IActionResult> UpdateProduct(int productId, UpdateProductDto updateProductDto)
        {
            var updated = await _productRepository.UpdateProductAsync(productId, updateProductDto);
            if (!updated)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{productId:int}")]
        public async Task<IActionResult> DeleteProduct(int productId)
        {
            var deleted = await _productRepository.DeleteProductAsync(productId);
            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
