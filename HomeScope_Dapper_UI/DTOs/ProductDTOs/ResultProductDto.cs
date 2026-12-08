namespace HomeScope_Dapper_UI.DTOs.ProductDTOs
{
    public class ResultProductDto
    {
        public int productID { get; set; }
        public int categoryId { get; set; }
        public string title { get; set; }
        public decimal price { get; set; }
        public string city { get; set; }
        public string district { get; set; }
        public string categoryName { get; set; }
        public string coverImage { get; set; }
        public string address { get; set; }
        public string type { get; set; }
        public bool dealOfTheDay { get; set; }
        public DateTime? advertDate { get; set; }
    }
}
