using Dapper;
using HomeScope_Dapper_Api.DTOs.CategoryDTOs;
using HomeScope_Dapper_Api.DTOs.TestimonialDTOs;
using HomeScope_Dapper_Api.Models.DapperContext;

namespace HomeScope_Dapper_Api.Repositories.TestimonialRepository
{
    public class TestimonialRepository : ITestimonialRepository
    {
        private readonly Context _context;
        public TestimonialRepository(Context context)
        {
            _context = context;
        }
        public void CreateTestimonial(CreateTestimonialDto testimonialDto)
        {
            throw new NotImplementedException();
        }

        public void DeleteTestimonial(string testimonialId)
        {
            throw new NotImplementedException();
        }

        public async Task<List<ResultTestimonialDto>> GetAllTestimonialsAsync()
        {
            string query = "SELECT * FROM Testimonial";
            using (var connection = _context.CreateConnection())
            {
                var testimonials = await connection.QueryAsync<ResultTestimonialDto>(query);
                return testimonials.ToList();
            }
        }

        public Task<GetTestimonialDto?> GetTestimonialByIdAsync(string testimonialId)
        {
            throw new NotImplementedException();
        }

        public void UpdateTestimonial(string testimonialId, UpdateTestimonialDto updateTestimonialDto)
        {
            throw new NotImplementedException();
        }
    }
}
