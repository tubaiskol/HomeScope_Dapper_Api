using HomeScope_Dapper_Api.DTOs.CategoryDTOs;
using HomeScope_Dapper_Api.DTOs.ContactDTOs;
using HomeScope_Dapper_Api.DTOs.LoginDTOs;
using HomeScope_Dapper_Api.DTOs.PopularLocationDTOs;
using HomeScope_Dapper_Api.DTOs.ProductDTOs;
using HomeScope_Dapper_Api.DTOs.StatisticsDTOs;
using HomeScope_Dapper_Api.DTOs.TestimonialDTOs;
using HomeScope_Dapper_Api.Models;
using HomeScope_Dapper_Api.Repositories.CategoryRepository;
using HomeScope_Dapper_Api.Repositories.ContactRepository;
using HomeScope_Dapper_Api.Repositories.FavoriteRepository;
using HomeScope_Dapper_Api.Repositories.PopularLocationRepository;
using HomeScope_Dapper_Api.Repositories.ProductRepository;
using HomeScope_Dapper_Api.Repositories.StatisticsRepository;
using HomeScope_Dapper_Api.Repositories.TestimonialRepository;
using HomeScope_Dapper_Api.Repositories.UserRepository;

namespace HomeScope_Dapper_Api.Tests;

public sealed class InMemoryUserRepository : IUserRepository
{
    private readonly Dictionary<int, (AccountProfileDto Profile, int? EmployeeId)> _users = new()
    {
        [10] = (new AccountProfileDto { UserId = 10, UserName = "test.admin", Name = "Test Admin", Email = "admin@test.local", Role = "Admin" }, null),
        [20] = (new AccountProfileDto { UserId = 20, UserName = "agent.one", Name = "Agent One", Email = "agent1@test.local", Role = "Agent" }, 2),
        [21] = (new AccountProfileDto { UserId = 21, UserName = "agent.unlinked", Name = "Unlinked Agent", Email = "agent2@test.local", Role = "Agent" }, null),
        [30] = (new AccountProfileDto { UserId = 30, UserName = "member.one", Name = "Member One", Email = "member1@test.local", Role = "Member" }, null),
        [31] = (new AccountProfileDto { UserId = 31, UserName = "member.two", Name = "Member Two", Email = "member2@test.local", Role = "Member" }, null)
    };

    public Task<AppUser?> FindByUsernameAsync(string username, CancellationToken cancellationToken = default)
        => Task.FromResult<AppUser?>(null);

    public Task<AccountProfileDto?> GetProfileAsync(int userId, CancellationToken cancellationToken = default)
        => Task.FromResult(_users.TryGetValue(userId, out var entry) ? entry.Profile : null);

    public Task<int?> GetEmployeeIdAsync(int userId, CancellationToken cancellationToken = default)
        => Task.FromResult(_users.TryGetValue(userId, out var entry) ? entry.EmployeeId : null);

    public Task<List<HomeScope_Dapper_Api.DTOs.EmployeeDTOs.AgentAccountDto>> GetAgentAccountsAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(new List<HomeScope_Dapper_Api.DTOs.EmployeeDTOs.AgentAccountDto>());

    public Task<int?> CreateAsync(CreateRegisterDto dto, string passwordHash, CancellationToken cancellationToken = default)
        => Task.FromResult<int?>(99);

    public Task<bool> UpdatePasswordHashAsync(int userId, string currentPasswordHash, string newPasswordHash, CancellationToken cancellationToken = default)
        => Task.FromResult(true);
}

public sealed class InMemoryCategoryRepository : ICategoryRepository
{
    private readonly List<ResultCategoryDto> _categories =
    [
        new ResultCategoryDto { CategoryId = 1, CategoryName = "Villa", CategoryStatus = true },
        new ResultCategoryDto { CategoryId = 2, CategoryName = "Apartment", CategoryStatus = true }
    ];

    public Task<List<ResultCategoryDto>> GetAllCategoriesAsync() => Task.FromResult(_categories.ToList());
    public Task CreateCategory(CreateCategoryDto categoryDto) => Task.CompletedTask;
    public Task DeleteCategory(int categoryId) => Task.CompletedTask;
    public Task UpdateCategory(int categoryId, UpdateCategoryDto updateCategoryDto) => Task.CompletedTask;
    public Task<GetCategoryDto?> GetCategoryByIdAsync(int categoryId)
    {
        var found = _categories.FirstOrDefault(c => c.CategoryId == categoryId);
        return Task.FromResult(found is null
            ? null
            : new GetCategoryDto { CategoryName = found.CategoryName, CategoryStatus = found.CategoryStatus });
    }
}

public sealed class InMemoryProductRepository : IProductRepository
{
    public sealed record StoredProduct(int ProductId, int? EmployeeId, string Title, decimal Price, string City, string District, int CategoryId, string CategoryName, string Type, bool DealOfTheDay);

    public List<StoredProduct> Items { get; } =
    [
        new(10, 1, "Other Agent Villa", 12_000_000m, "Istanbul", "Beykoz", 1, "Villa", "For Sale", true),
        new(20, 2, "Agent One Flat", 35_000m, "Izmir", "Konak", 2, "Apartment", "For Rent", false),
        new(30, null, "Unassigned Admin Villa", 15_000_000m, "Antalya", "Kemer", 1, "Villa", "For Sale", true)
    ];

    public ProductSearchQueryDto? LastNormalizedSearch { get; private set; }
    public bool LastCreatedDealFlag { get; private set; }
    private int _nextId = 100;

    public Task<List<ResultProductListItemDto>> GetAllProductsAsync()
        => Task.FromResult(Items.Select(p => new ResultProductListItemDto { ProductID = p.ProductId, Title = p.Title, Price = p.Price, City = p.City, District = p.District, Type = p.Type, DealOfTheDay = p.DealOfTheDay }).ToList());

    public Task<List<ResultProductWithCategoryDto?>> GetAllProductsWithCategoryAsync()
        => Task.FromResult(Items.Select(ToWithCategory).Cast<ResultProductWithCategoryDto?>().ToList());

    public Task<List<ResultProductWithCategoryDto>> GetDealsAsync(CancellationToken cancellationToken)
        => Task.FromResult(Items.Where(p => p.DealOfTheDay).Select(ToWithCategory).ToList());

    public Task<PagedProductSearchResultDto> SearchProductsAsync(ProductSearchQueryDto query, CancellationToken cancellationToken)
    {
        var normalized = query.Normalize();
        LastNormalizedSearch = normalized;

        IEnumerable<StoredProduct> filtered = Items;
        if (normalized.Q is not null)
            filtered = filtered.Where(p => p.Title.Contains(normalized.Q, StringComparison.OrdinalIgnoreCase)
                || p.City.Contains(normalized.Q, StringComparison.OrdinalIgnoreCase));
        if (normalized.Category is not null)
            filtered = filtered.Where(p => string.Equals(p.CategoryName, normalized.Category, StringComparison.OrdinalIgnoreCase));
        if (normalized.City is not null)
            filtered = filtered.Where(p => string.Equals(p.City, normalized.City, StringComparison.OrdinalIgnoreCase));
        if (normalized.Type is not null)
            filtered = filtered.Where(p => string.Equals(p.Type, normalized.Type, StringComparison.OrdinalIgnoreCase));
        if (normalized.DealsOnly)
            filtered = filtered.Where(p => p.DealOfTheDay);

        var list = filtered.Select(ToWithCategory).ToList();
        var totalPages = list.Count == 0 ? 1 : (int)Math.Ceiling(list.Count / (double)normalized.PageSize);
        var safePage = Math.Clamp(normalized.Page, 1, totalPages);

        return Task.FromResult(new PagedProductSearchResultDto
        {
            Items = list.Skip((safePage - 1) * normalized.PageSize).Take(normalized.PageSize).ToList(),
            AvailableCategories = Items.Select(p => p.CategoryName).Distinct().OrderBy(x => x).ToList(),
            AvailableCities = Items.Select(p => p.City).Distinct().OrderBy(x => x).ToList(),
            CurrentPage = safePage,
            PageSize = normalized.PageSize,
            TotalCount = list.Count,
            TotalPages = totalPages
        });
    }

    public Task<ResultProductDto?> GetProductByIdAsync(int productId)
        => Task.FromResult(Items.FirstOrDefault(p => p.ProductId == productId) is { } p ? ToDto(p) : null);

    public Task<ResultProductWithCategoryDto?> GetProductWithCategoryByIdAsync(int productId, CancellationToken cancellationToken)
        => Task.FromResult(Items.FirstOrDefault(p => p.ProductId == productId) is { } p ? ToWithCategory(p) : null);

    public Task CreateProductAsync(CreateProductDto createProductDto) => Task.CompletedTask;
    public Task<bool?> UpdateProductAsync(int productId, UpdateProductDto updateProductDto) => Task.FromResult<bool?>(false);
    public Task<bool?> DeleteProductAsync(int productId) => Task.FromResult<bool?>(false);

    public Task<List<ResultProductAdvertByEmployeeDto>> GetProductsByUserIdAsync(int userId, CancellationToken cancellationToken)
    {
        var employeeId = userId == 20 ? 2 : -1;
        return Task.FromResult(Items
            .Where(p => p.EmployeeId == employeeId)
            .Select(p => new ResultProductAdvertByEmployeeDto
            {
                ProductID = p.ProductId,
                EmployeeId = p.EmployeeId!.Value,
                Title = p.Title,
                Price = p.Price,
                City = p.City,
                District = p.District,
                CategoryName = p.CategoryName,
                Type = p.Type,
                DealOfTheDay = p.DealOfTheDay
            })
            .ToList());
    }

    public Task<(bool Exists, int? EmployeeId)> GetProductOwnershipAsync(int productId, CancellationToken cancellationToken)
    {
        var found = Items.FirstOrDefault(p => p.ProductId == productId);
        return Task.FromResult(found is null ? (false, (int?)null) : (true, found.EmployeeId));
    }

    public Task<ResultProductDto?> GetProductByIdForEmployeeAsync(int productId, int employeeId, CancellationToken cancellationToken)
        => Task.FromResult(Items.FirstOrDefault(p => p.ProductId == productId && p.EmployeeId == employeeId) is { } p ? ToDto(p) : null);

    public Task<int> CreateProductForEmployeeAsync(int employeeId, CreateProductDto dto, CancellationToken cancellationToken)
    {
        var id = ++_nextId;
        LastCreatedDealFlag = dto.DealOfTheDay;
        Items.Add(new(id, employeeId, dto.Title, dto.Price, dto.City, dto.District, dto.CategoryId, "Villa", dto.Type, false));
        return Task.FromResult(id);
    }

    public Task<bool?> UpdateProductForEmployeeAsync(int productId, int employeeId, UpdateProductDto dto, CancellationToken cancellationToken)
    {
        var idx = Items.FindIndex(p => p.ProductId == productId && p.EmployeeId == employeeId);
        if (idx < 0) return Task.FromResult<bool?>(null);
        var current = Items[idx];
        Items[idx] = current with { Title = dto.Title, Price = dto.Price, City = dto.City, District = dto.District, Type = dto.Type };
        return Task.FromResult<bool?>(current.DealOfTheDay);
    }

    public Task<bool?> DeleteProductForEmployeeAsync(int productId, int employeeId, CancellationToken cancellationToken)
    {
        var idx = Items.FindIndex(p => p.ProductId == productId && p.EmployeeId == employeeId);
        if (idx < 0) return Task.FromResult<bool?>(null);
        var wasDeal = Items[idx].DealOfTheDay;
        Items.RemoveAt(idx);
        return Task.FromResult<bool?>(wasDeal);
    }

    private static ResultProductWithCategoryDto ToWithCategory(StoredProduct p) => new()
    {
        ProductID = p.ProductId,
        Title = p.Title,
        Price = p.Price,
        City = p.City,
        District = p.District,
        CategoryName = p.CategoryName,
        Type = p.Type,
        DealOfTheDay = p.DealOfTheDay
    };

    private static ResultProductDto ToDto(StoredProduct p) => new()
    {
        ProductID = p.ProductId,
        CategoryId = p.CategoryId,
        Title = p.Title,
        Price = p.Price,
        City = p.City,
        District = p.District,
        Type = p.Type,
        DealOfTheDay = p.DealOfTheDay
    };
}

public sealed class InMemoryFavoriteRepository(InMemoryProductRepository products) : IFavoriteRepository
{
    private readonly HashSet<(int UserId, int ProductId)> _favorites = [];

    public Task<List<ResultProductWithCategoryDto>> GetFavoritesByUserIdAsync(int userId, CancellationToken cancellationToken)
    {
        var ids = _favorites.Where(f => f.UserId == userId).Select(f => f.ProductId).ToHashSet();
        var list = products.Items
            .Where(p => ids.Contains(p.ProductId))
            .Select(p => new ResultProductWithCategoryDto { ProductID = p.ProductId, Title = p.Title, Price = p.Price, City = p.City, District = p.District, CategoryName = p.CategoryName, Type = p.Type })
            .ToList();
        return Task.FromResult(list);
    }

    public Task<List<int>> GetFavoriteProductIdsByUserIdAsync(int userId, CancellationToken cancellationToken)
        => Task.FromResult(_favorites.Where(f => f.UserId == userId).Select(f => f.ProductId).ToList());

    public Task<bool> AddFavoriteAsync(int userId, int productId, CancellationToken cancellationToken)
    {
        if (products.Items.All(p => p.ProductId != productId))
            return Task.FromResult(false);
        _favorites.Add((userId, productId));
        return Task.FromResult(true);
    }

    public Task RemoveFavoriteAsync(int userId, int productId, CancellationToken cancellationToken)
    {
        _favorites.Remove((userId, productId));
        return Task.CompletedTask;
    }
}

public sealed class InMemoryContactRepository : IContactRepository
{
    public List<CreateContactDto> Created { get; } = [];

    public Task<int> CreateContactAsync(CreateContactDto contactDto)
    {
        Created.Add(contactDto);
        return Task.FromResult(Created.Count);
    }

    public Task<bool> DeleteContactAsync(int contactId) => Task.FromResult(true);
    public Task<List<ResultContactDto>> GetAllContactsAsync() => Task.FromResult(new List<ResultContactDto>());
    public Task<GetContactDto?> GetContactByIdAsync(int contactId) => Task.FromResult<GetContactDto?>(null);
    public Task<List<ResultContactDto>> GetLatestContactsAsync() => Task.FromResult(new List<ResultContactDto>());
}

public sealed class InMemoryStatisticsRepository : IStatisticsRepository
{
    public int CategoryCount() => 2;
    public int ActiveCategoryCount() => 2;
    public int InactiveCategoryCount() => 0;
    public int ProductCount() => 3;
    public int ApartmentCount() => 1;
    public ResultListingPriceAveragesDto GetListingPriceAverages() => new();
    public string GetCityWithMostProducts() => "Istanbul";
    public int CityWithMostProductsCount() => 1;
    public string GetCategoryWithMostProducts() => "Villa";
    public string GetEmployeeWithMostProducts() => "Agent One";
    public Task<List<ResultProductWithCategoryDto>> GetLatestProductsAsync() => Task.FromResult(new List<ResultProductWithCategoryDto>());
    public Task<List<ResultCategoryStatisticsDto>> GetProductCountByCategoryAsync() => Task.FromResult(new List<ResultCategoryStatisticsDto>());
    public Task<List<ResultListingTypeStatisticsDto>> GetProductCountByTypeAsync() => Task.FromResult(new List<ResultListingTypeStatisticsDto>());
}

public sealed class InMemoryTestimonialRepository : ITestimonialRepository
{
    public Task<List<ResultTestimonialDto>> GetAllTestimonialsAsync() => Task.FromResult(new List<ResultTestimonialDto>());
}

public sealed class InMemoryPopularLocationRepository : IPopularLocationRepository
{
    public Task<List<ResultPopularLocationDto>> GetAllPopularLocationsAsync() => Task.FromResult(new List<ResultPopularLocationDto>());
    public Task CreatePopularLocation(CreatePopularLocationDto popularLocationDto) => Task.CompletedTask;
    public Task DeletePopularLocation(int locationId) => Task.CompletedTask;
    public Task UpdatePopularLocation(int locationId, UpdatePopularLocationDto updatePopularLocationDto) => Task.CompletedTask;
    public Task<GetPopularLocationDto?> GetPopularLocationByIdAsync(int locationId) => Task.FromResult<GetPopularLocationDto?>(null);
}
