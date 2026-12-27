using HomeScope_Dapper_UI.DTOs.CategoryDTOs;
using HomeScope_Dapper_UI.DTOs.PopularLocationDTOs;
using HomeScope_Dapper_UI.DTOs.ProductDTOs;

namespace HomeScope_Dapper_UI.Services
{
    /// <summary>
    /// Request-scoped memoization so multiple public views/ViewComponents rendered in the
    /// same HTTP request share one API call per endpoint without cross-request staleness.
    /// </summary>
    public sealed class PublicCatalogRequestCache(AdminApiClient apiClient, ICurrentUserService currentUser)
    {
        private Task<List<ResultProductDto>?>? _productsTask;
        private Task<List<ResultCategoryDto>?>? _categoriesTask;
        private Task<List<ResultPopularLocationDto>?>? _locationsTask;
        private Task<HashSet<int>>? _favoriteIdsTask;

        public Task<List<ResultProductDto>?> GetProductsWithCategoryAsync(CancellationToken cancellationToken)
            => _productsTask ??= apiClient.GetAsync<List<ResultProductDto>>("Products/with-category", cancellationToken);

        public Task<List<ResultCategoryDto>?> GetCategoriesAsync(CancellationToken cancellationToken)
            => _categoriesTask ??= apiClient.GetAsync<List<ResultCategoryDto>>("Categories", cancellationToken);

        public Task<List<ResultPopularLocationDto>?> GetPopularLocationsAsync(CancellationToken cancellationToken)
            => _locationsTask ??= apiClient.GetAsync<List<ResultPopularLocationDto>>("PopularLocation", cancellationToken);

        public Task<HashSet<int>> GetCurrentUserFavoriteIdsAsync(CancellationToken cancellationToken)
        {
            if (currentUser.UserId is null)
            {
                return Task.FromResult(new HashSet<int>());
            }

            return _favoriteIdsTask ??= LoadFavoriteIdsAsync(cancellationToken);
        }

        private async Task<HashSet<int>> LoadFavoriteIdsAsync(CancellationToken cancellationToken)
        {
            var ids = await apiClient.GetAsync<List<int>>("Favorites/mine/ids", cancellationToken);
            return ids is { Count: > 0 } ? [.. ids] : [];
        }
    }
}
