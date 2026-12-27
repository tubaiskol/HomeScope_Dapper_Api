namespace HomeScope_Dapper_Api.DTOs.ProductDTOs
{
    public sealed class ProductSearchQueryDto
    {
        public const int DefaultPageSize = 9;
        public const int MaxPageSize = 48;

        public string? Q { get; set; }
        public string? Category { get; set; }
        public string? City { get; set; }
        public string? Type { get; set; }
        public bool DealsOnly { get; set; }
        public string? Sort { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = DefaultPageSize;

        public ProductSearchQueryDto Normalize() => new()
        {
            Q = NormalizeText(Q, 150),
            Category = NormalizeText(Category, 100),
            City = NormalizeText(City, 100),
            Type = NormalizeType(Type),
            DealsOnly = DealsOnly,
            Sort = NormalizeSort(Sort),
            Page = Page < 1 ? 1 : Page,
            PageSize = PageSize < 1 ? DefaultPageSize : Math.Min(PageSize, MaxPageSize)
        };

        public static string NormalizeSort(string? sort) => sort?.Trim().ToLowerInvariant() switch
        {
            "price_asc" => "price_asc",
            "price_desc" => "price_desc",
            _ => "newest"
        };

        private static string? NormalizeType(string? type)
        {
            var trimmed = type?.Trim();
            if (string.Equals(trimmed, "For Sale", StringComparison.OrdinalIgnoreCase))
            {
                return "For Sale";
            }

            if (string.Equals(trimmed, "For Rent", StringComparison.OrdinalIgnoreCase))
            {
                return "For Rent";
            }

            return null;
        }

        private static string? NormalizeText(string? value, int maxLength)
        {
            var trimmed = value?.Trim();
            if (string.IsNullOrEmpty(trimmed))
            {
                return null;
            }

            return trimmed.Length > maxLength ? trimmed[..maxLength] : trimmed;
        }
    }
}
