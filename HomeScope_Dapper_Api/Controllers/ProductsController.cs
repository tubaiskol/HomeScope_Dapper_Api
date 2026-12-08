using HomeScope_Dapper_Api.DTOs.ProductDTOs;
using HomeScope_Dapper_Api.Repositories.CategoryRepository;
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
        private readonly ICategoryRepository _categoryRepository;

        public ProductsController(IProductRepository productRepository, IStatisticsRepository statisticsRepository,
            ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _statisticsRepository = statisticsRepository;
            _categoryRepository = categoryRepository;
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
            if (!await ValidateCategoryAsync(createProductDto.CategoryId))
            {
                return ValidationProblem();
            }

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
            if (!await ValidateCategoryAsync(updateProductDto.CategoryId))
            {
                return ValidationProblem();
            }

            var updated = await _productRepository.UpdateProductAsync(productId, updateProductDto);
            if (!updated)
            {
                return NotFound();
            }

            return NoContent();
        }

        private async Task<bool> ValidateCategoryAsync(int categoryId)
        {
            if (await _categoryRepository.GetCategoryByIdAsync(categoryId) is not null)
            {
                return true;
            }

            ModelState.AddModelError(nameof(CreateProductDto.CategoryId), "Select an existing category.");
            return false;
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
