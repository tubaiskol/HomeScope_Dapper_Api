namespace HomeScope_Dapper_Api.DTOs.StatisticsDTOs
{
    public sealed class ResultListingPriceAveragesDto
    {
        public decimal AverageProductPrice { get; set; }
        public decimal? AverageSalePrice { get; set; }
        public decimal? AverageMonthlyRent { get; set; }
    }
}
