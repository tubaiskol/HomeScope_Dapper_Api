using HomeScope_Dapper_Api.DTOs.TestimonialDTOs;

namespace HomeScope_Dapper_Api.Repositories.TestimonialRepository
{
    public interface ITestimonialRepository
    {
        Task<List<ResultTestimonialDto>> GetAllTestimonialsAsync();
    }
}
