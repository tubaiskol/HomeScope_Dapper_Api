using HomeScope_Dapper_Api.DTOs.ProductDTOs;
using HomeScope_Dapper_Api.Repositories.CategoryRepository;
using HomeScope_Dapper_Api.Hubs;
using HomeScope_Dapper_Api.Repositories.ProductRepository;
using HomeScope_Dapper_Api.Repositories.StatisticsRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;
using HomeScope_Dapper_Api.Services;
using HomeScope_Dapper_Api.Repositories.UserRepository;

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
        private readonly IUserRepository _users;
        private readonly ICurrentUserService _currentUser;

        public ProductsController(IProductRepository productRepository, IStatisticsRepository statisticsRepository,
            ICategoryRepository categoryRepository, LiveNotifications notifications, IUserRepository users, ICurrentUserService currentUser)
        {
            _productRepository = productRepository;
            _statisticsRepository = statisticsRepository;
            _categoryRepository = categoryRepository;
            _notifications = notifications;
            _users = users;
            _currentUser = currentUser;
        }

        [AllowAnonymous]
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

        [AllowAnonymous]
        [HttpGet("with-category")]
        public async Task<IActionResult> GetAllProductsWithCategory()
        {
            var productsWithCategory = await _productRepository.GetAllProductsWithCategoryAsync();
            return Ok(productsWithCategory);
        }

        [AllowAnonymous]
        [HttpGet("last-5-product-list")]
        public async Task<ActionResult<List<ResultProductWithCategoryDto>>> GetLatestProducts()
        {
            var products = await _statisticsRepository.GetLatestProductsAsync();
            return Ok(products);
        }

        [AllowAnonymous]
        [HttpGet("deals")]
        public Task<List<ResultProductWithCategoryDto>> GetDeals(CancellationToken cancellationToken)
            => _productRepository.GetDealsAsync(cancellationToken);

        [AllowAnonymous]
        [HttpGet("search")]
        public Task<PagedProductSearchResultDto> Search([FromQuery] ProductSearchQueryDto query, CancellationToken cancellationToken)
            => _productRepository.SearchProductsAsync(query ?? new ProductSearchQueryDto(), cancellationToken);

        [AllowAnonymous]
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

        [Authorize(Roles = "Agent")]
        [HttpGet("mine")]
        [HttpGet("by-employee/{employeeId:int}")]
        public async Task<ActionResult<List<ResultProductAdvertByEmployeeDto>>> ProductAdvertsListByEmployeeId(
            [FromRoute] int? employeeId, [FromQuery(Name = "employeeId")] int? queryEmployeeId, CancellationToken cancellationToken)
        {
            if (_currentUser.UserId is not { } userId)
                return Unauthorized();
            var ownEmployeeId = await _users.GetEmployeeIdAsync(userId, cancellationToken);
            if (ownEmployeeId is null || (employeeId.HasValue && employeeId.Value != ownEmployeeId.Value)
                || (queryEmployeeId.HasValue && queryEmployeeId.Value != ownEmployeeId.Value))
                return Forbid();

            var products = await _productRepository.GetProductsByUserIdAsync(userId, cancellationToken);
            return Ok(products);
        }

        [Authorize(Roles = "Agent")]
        [HttpGet("mine/{productId:int:min(1)}")]
        public async Task<ActionResult<ResultProductDto>> GetMyProductById(int productId, CancellationToken cancellationToken)
        {
            if (_currentUser.UserId is not { } userId)
                return Unauthorized();
            var ownEmployeeId = await _users.GetEmployeeIdAsync(userId, cancellationToken);
            if (ownEmployeeId is null)
                return Forbid();

            var ownership = await _productRepository.GetProductOwnershipAsync(productId, cancellationToken);
            if (!ownership.Exists)
                return NotFound();
            if (ownership.EmployeeId != ownEmployeeId.Value)
                return Forbid();

            var product = await _productRepository.GetProductByIdForEmployeeAsync(productId, ownEmployeeId.Value, cancellationToken);
            return product is null ? NotFound() : Ok(product);
        }

        [Authorize(Roles = "Agent")]
        [HttpPost("mine")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateMyProduct(CreateProductDto createProductDto, CancellationToken cancellationToken)
        {
            if (_currentUser.UserId is not { } userId)
                return Unauthorized();
            var ownEmployeeId = await _users.GetEmployeeIdAsync(userId, cancellationToken);
            if (ownEmployeeId is null)
                return Forbid();

            if (!await ValidateCategoryAsync(createProductDto.CategoryId))
                return ValidationProblem();

            createProductDto.DealOfTheDay = false;
            var productId = await _productRepository.CreateProductForEmployeeAsync(ownEmployeeId.Value, createProductDto, cancellationToken);
            await _notifications.ProductsChangedAsync(false, productId);
            return CreatedAtAction(nameof(GetMyProductById), new { productId }, new { productId });
        }

        [Authorize(Roles = "Agent")]
        [HttpPut("mine/{productId:int:min(1)}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> UpdateMyProduct(int productId, UpdateProductDto updateProductDto, CancellationToken cancellationToken)
        {
            if (_currentUser.UserId is not { } userId)
                return Unauthorized();
            var ownEmployeeId = await _users.GetEmployeeIdAsync(userId, cancellationToken);
            if (ownEmployeeId is null)
                return Forbid();

            if (!await ValidateCategoryAsync(updateProductDto.CategoryId))
                return ValidationProblem();

            var ownership = await _productRepository.GetProductOwnershipAsync(productId, cancellationToken);
            if (!ownership.Exists)
                return NotFound();
            if (ownership.EmployeeId != ownEmployeeId.Value)
                return Forbid();

            var wasDeal = await _productRepository.UpdateProductForEmployeeAsync(productId, ownEmployeeId.Value, updateProductDto, cancellationToken);
            if (wasDeal is null)
                return NotFound();

            await _notifications.ProductsChangedAsync(wasDeal.Value, productId);
            return NoContent();
        }

        [Authorize(Roles = "Agent")]
        [HttpDelete("mine/{productId:int:min(1)}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> DeleteMyProduct(int productId, CancellationToken cancellationToken)
        {
            if (_currentUser.UserId is not { } userId)
                return Unauthorized();
            var ownEmployeeId = await _users.GetEmployeeIdAsync(userId, cancellationToken);
            if (ownEmployeeId is null)
                return Forbid();

            var ownership = await _productRepository.GetProductOwnershipAsync(productId, cancellationToken);
            if (!ownership.Exists)
                return NotFound();
            if (ownership.EmployeeId != ownEmployeeId.Value)
                return Forbid();

            var wasDeal = await _productRepository.DeleteProductForEmployeeAsync(productId, ownEmployeeId.Value, cancellationToken);
            if (wasDeal is null)
                return NotFound();

            await _notifications.ProductsChangedAsync(wasDeal.Value, productId);
            return NoContent();
        }
    }
}
