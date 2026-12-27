using HomeScope_Dapper_Api.DTOs.ProductDTOs;

namespace HomeScope_Dapper_Api.Repositories.FavoriteRepository
{
    public interface IFavoriteRepository
    {
        Task<List<ResultProductWithCategoryDto>> GetFavoritesByUserIdAsync(int userId, CancellationToken cancellationToken);
        Task<List<int>> GetFavoriteProductIdsByUserIdAsync(int userId, CancellationToken cancellationToken);
        Task<bool> AddFavoriteAsync(int userId, int productId, CancellationToken cancellationToken);
        Task RemoveFavoriteAsync(int userId, int productId, CancellationToken cancellationToken);
    }
}
