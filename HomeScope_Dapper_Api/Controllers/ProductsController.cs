using HomeScope_Dapper_Api.DTOs.ProductDTOs;
using HomeScope_Dapper_Api.Repositories.CategoryRepository;
using HomeScope_Dapper_Api.Hubs;
using HomeScope_Dapper_Api.Repositories.ProductRepository;
using HomeScope_Dapper_Api.Repositories.StatisticsRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;

namespace HomeScope_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _productRepository;
        private readonly IStatisticsRepository _statisticsRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly LiveNotifications _notifications;

        public ProductsController(IProductRepository productRepository, IStatisticsRepository statisticsRepository,
            ICategoryRepository categoryRepository, LiveNotifications notifications)
        {
            _productRepository = productRepository;
            _statisticsRepository = statisticsRepository;
            _categoryRepository = categoryRepository;
            _notifications = notifications;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _productRepository.GetAllProductsAsync();
            return Ok(products);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto createProductDto)
        {
            if (!await ValidateCategoryAsync(createProductDto.CategoryId))
            {
                return ValidationProblem();
            }

            await _productRepository.CreateProductAsync(createProductDto);
            await _notifications.ProductsChangedAsync(createProductDto.DealOfTheDay);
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

        [HttpGet("deals")]
        public Task<List<ResultProductWithCategoryDto>> GetDeals(CancellationToken cancellationToken)
            => _productRepository.GetDealsAsync(cancellationToken);

        [HttpGet("{productId:int}/with-category")]
        public async Task<ActionResult<ResultProductWithCategoryDto>> GetProductWithCategory(int productId, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetProductWithCategoryByIdAsync(productId, cancellationToken);
            return product is null ? NotFound() : Ok(product);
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

        [Authorize(Roles = "Admin")]
        [HttpPut("{productId:int}")]
        public async Task<IActionResult> UpdateProduct(int productId, UpdateProductDto updateProductDto)
        {
            if (!await ValidateCategoryAsync(updateProductDto.CategoryId))
            {
                return ValidationProblem();
            }

            var wasDeal = await _productRepository.UpdateProductAsync(productId, updateProductDto);
            if (wasDeal is null)
            {
                return NotFound();
            }

            await _notifications.ProductsChangedAsync(wasDeal.Value || updateProductDto.DealOfTheDay, productId);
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

        [Authorize(Roles = "Admin")]
        [HttpDelete("{productId:int}")]
        public async Task<IActionResult> DeleteProduct(int productId)
        {
            var wasDeal = await _productRepository.DeleteProductAsync(productId);
            if (wasDeal is null)
            {
                return NotFound();
            }

            await _notifications.ProductsChangedAsync(wasDeal.Value, productId);
            return NoContent();
        }

        [HttpGet("by-employee/{employeeId:int}")]
        public async Task<ActionResult<ResultProductAdvertByEmployeeDto>> ProductAdvertsListByEmployeeId(int employeeId)
        {
            var products = await _productRepository.GetProductsByEmployeeIdAsync(employeeId);
            return Ok(products);
        }
    }
}
