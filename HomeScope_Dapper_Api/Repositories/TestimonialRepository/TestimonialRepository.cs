using Dapper;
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

        public async Task<List<ResultTestimonialDto>> GetAllTestimonialsAsync()
        {
            const string query = "SELECT * FROM Testimonial";
            using var connection = _context.CreateConnection();
            var testimonials = await connection.QueryAsync<ResultTestimonialDto>(query);
            return testimonials.ToList();
        }
    }
}
