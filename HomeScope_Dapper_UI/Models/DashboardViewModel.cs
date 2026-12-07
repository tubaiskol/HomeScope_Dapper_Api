using HomeScope_Dapper_UI.DTOs.ProductDTOs;
using HomeScope_Dapper_UI.DTOs.StatisticsDTOs;

namespace HomeScope_Dapper_UI.Models
{
    public sealed record DashboardViewModel(
        ResultDashboardStatisticsDto? Summary,
        IReadOnlyList<ResultProductWithCategoryDto>? LatestProducts);
}
