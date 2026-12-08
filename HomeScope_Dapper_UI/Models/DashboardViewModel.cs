using HomeScope_Dapper_UI.DTOs.ContactDTOs;
using HomeScope_Dapper_UI.DTOs.ProductDTOs;
using HomeScope_Dapper_UI.DTOs.StatisticsDTOs;
using HomeScope_Dapper_UI.DTOs.TestimonialDTOs;
using HomeScope_Dapper_UI.DTOs.ToDoListDTOs;

namespace HomeScope_Dapper_UI.Models
{
    public sealed record DashboardViewModel(
        ResultDashboardStatisticsDto? Summary,
        IReadOnlyList<ResultProductWithCategoryDto>? LatestProducts,
        IReadOnlyList<ResultContactDto>? LatestMessages,
        IReadOnlyList<ResultTestimonialDto>? Testimonials,
        IReadOnlyList<ResultToDoListDto>? Tasks);
}
