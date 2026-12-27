namespace HomeScope_Dapper_UI.DTOs.TestimonialDTOs
{
    public class ResultTestimonialDto
    {
        public int TestimonialID { get; set; }
        public string NameSurname { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Profession { get; set; } = string.Empty;
        public string Comment { get; set; } = string.Empty;
        public bool TestimonialStatus { get; set; }
    }
}