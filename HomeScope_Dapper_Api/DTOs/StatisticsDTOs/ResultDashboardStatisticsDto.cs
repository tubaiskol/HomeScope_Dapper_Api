namespace HomeScope_Dapper_Api.DTOs.StatisticsDTOs
{
    public class ResultDashboardStatisticsDto
    {
        public int ProductCount { get; set; }
        public int CategoryCount { get; set; }
        public int ActiveCategoryCount { get; set; }
        public int InactiveCategoryCount { get; set; }
        public int ApartmentCount { get; set; }

        public decimal AverageProductPrice { get; set; }
        public decimal? AverageSalePrice { get; set; }
        public decimal? AverageMonthlyRent { get; set; }

        public string EmployeeWithMostProducts { get; set; }
        public string CityWithMostProducts { get; set; }
        public int CityWithMostProductsCount { get; set; }
        public string CategoryWithMostProducts { get; set; }
    }
}
