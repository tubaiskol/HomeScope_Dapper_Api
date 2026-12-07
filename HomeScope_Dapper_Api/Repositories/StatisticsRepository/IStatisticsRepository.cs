using HomeScope_Dapper_Api.DTOs.ProductDTOs;
using HomeScope_Dapper_Api.DTOs.StatisticsDTOs;
namespace HomeScope_Dapper_Api.Repositories.StatisticsRepository

{
    public interface IStatisticsRepository
    {
        // 8 carts
        int ProductCount();
        int CategoryCount();
        int ActiveCategoryCount();
        int InactiveCategoryCount();
        int ApartmentCount();
        string GetEmployeeWithMostProducts();
        ResultListingPriceAveragesDto GetListingPriceAverages();
        string GetCityWithMostProducts();
        int CityWithMostProductsCount();
        string GetCategoryWithMostProducts();

        // 2 graphs
        Task<List<ResultCategoryStatisticsDto>>GetProductCountByCategoryAsync();
        Task<List<ResultListingTypeStatisticsDto>>GetProductCountByTypeAsync();

        // Latest listings table
        Task<List<ResultProductWithCategoryDto>>GetLatestProductsAsync();


    }
}
