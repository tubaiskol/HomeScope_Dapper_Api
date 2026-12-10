using HomeScope_Dapper_Api.DTOs.StatisticsDTOs;
using HomeScope_Dapper_Api.Repositories.StatisticsRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;

namespace HomeScope_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    [ApiController]
    public class StatisticsController : ControllerBase
    {
        private readonly IStatisticsRepository _statisticsRepository;
        public StatisticsController(IStatisticsRepository statisticsRepository)
        {
            _statisticsRepository = statisticsRepository;
        }

        [HttpGet("category-count")]
        public IActionResult GetCategoryCount()
        {
            return Ok(_statisticsRepository.CategoryCount());
        }

        [HttpGet("active-category-count")]
        public IActionResult GetActiveCategoryCount()
        {
            return Ok(_statisticsRepository.ActiveCategoryCount());
        }

        [HttpGet("inactive-category-count")]
        public IActionResult GetInactiveCategoryCount()
        {
            return Ok(_statisticsRepository.InactiveCategoryCount());
        }

        [HttpGet("product-count")]
        public IActionResult GetProductCount()
        {
            return Ok(_statisticsRepository.ProductCount());
        }

        [HttpGet("apartment-count")]
        public IActionResult GetApartmentCount()
        {
            return Ok(_statisticsRepository.ApartmentCount());
        }

        [HttpGet("average-product-price")]
        public IActionResult GetAverageProductPrice()
        {
            return Ok(_statisticsRepository.GetListingPriceAverages().AverageProductPrice);
        }

        [HttpGet("city-with-most-products")]
        public IActionResult GetCityWithMostProducts()
        {
            return Ok(_statisticsRepository.GetCityWithMostProducts());
        }

        [HttpGet("city-with-most-products-count")]
        public IActionResult CityWithMostProductsCount()
        {
            return Ok(_statisticsRepository.CityWithMostProductsCount());
        }

        [HttpGet("category-with-most-products")]
        public IActionResult GetCategoryWithMostProducts()
        {
            return Ok(_statisticsRepository.GetCategoryWithMostProducts());
        }

        [HttpGet("employee-with-most-products")]
        public IActionResult GetEmployeeWithMostProducts()
        {
            return Ok(_statisticsRepository.GetEmployeeWithMostProducts());
        } 

        [HttpGet("latest-products")]
        public async Task<IActionResult> GetLatestProducts()
        {
            var values = await _statisticsRepository.GetLatestProductsAsync();
            return Ok(values);
        }

        [HttpGet("product-count-by-category")]
        public async Task<IActionResult> GetProductCountByCategory()
        {
            var values = await _statisticsRepository.GetProductCountByCategoryAsync();
            return Ok(values);
        }

        [HttpGet("product-count-by-type")]
        public async Task<IActionResult> GetProductCountByType()
        {
            var values = await _statisticsRepository.GetProductCountByTypeAsync();
            return Ok(values);
        }

        [HttpGet("summary")]
        public IActionResult GetDashboardSummary()
        {
            var prices = _statisticsRepository.GetListingPriceAverages();
            var values = new ResultDashboardStatisticsDto
            {
                ProductCount = _statisticsRepository.ProductCount(),

                CategoryCount = _statisticsRepository.CategoryCount(),

                ActiveCategoryCount =
                    _statisticsRepository.ActiveCategoryCount(),

                InactiveCategoryCount =
                    _statisticsRepository.InactiveCategoryCount(),

                ApartmentCount = _statisticsRepository.ApartmentCount(),

                AverageProductPrice = prices.AverageProductPrice,
                AverageSalePrice = prices.AverageSalePrice,
                AverageMonthlyRent = prices.AverageMonthlyRent,

                EmployeeWithMostProducts =
                    _statisticsRepository.GetEmployeeWithMostProducts(),

                CityWithMostProducts =
                    _statisticsRepository.GetCityWithMostProducts(),

                CityWithMostProductsCount =
                    _statisticsRepository.CityWithMostProductsCount(),

                CategoryWithMostProducts =
                    _statisticsRepository.GetCategoryWithMostProducts()
            };

            return Ok(values);
        }
    }
}
