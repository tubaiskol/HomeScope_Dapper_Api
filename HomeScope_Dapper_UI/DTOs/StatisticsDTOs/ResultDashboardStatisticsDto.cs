namespace HomeScope_Dapper_UI.DTOs.StatisticsDTOs
{
    public class ResultDashboardStatisticsDto
    {
        public int ProductCount { get; set; }
        public int CategoryCount { get; set; }
        public int ActiveCategoryCount { get; set; }
        public int InactiveCategoryCount { get; set; }
        public int ApartmentCount { get; set; }
        public decimal? AverageSalePrice { get; set; }
        public decimal? AverageMonthlyRent { get; set; }
        public string EmployeeWithMostProducts { get; set; } = string.Empty;
        public string CityWithMostProducts { get; set; } = string.Empty;
        public int CityWithMostProductsCount { get; set; }
        public string CategoryWithMostProducts { get; set; } = string.Empty;
        public List<ResultCategoryStatisticsDto> CategoryStatistics { get; set; } = new();
        public List<ResultListingTypeStatisticsDto> ListingTypeStatistics { get; set; } = new();
    }

}

