using HomeScope_Dapper_Api.DTOs.CategoryDTOs;
using HomeScope_Dapper_Api.DTOs.TestimonialDTOs;

namespace HomeScope_Dapper_Api.Repositories.TestimonialRepository
{
    public interface ITestimonialRepository
    {
        Task<List<ResultTestimonialDto>> GetAllTestimonialsAsync();
        void CreateTestimonial(CreateTestimonialDto testimonialDto);

        void DeleteTestimonial(string testimonialId);
        void UpdateTestimonial(string testimonialId, UpdateTestimonialDto updateTestimonialDto);
        Task<GetTestimonialDto?> GetTestimonialByIdAsync(string testimonialId);
    }
}
