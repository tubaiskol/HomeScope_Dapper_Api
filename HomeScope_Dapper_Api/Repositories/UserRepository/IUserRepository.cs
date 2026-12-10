using HomeScope_Dapper_Api.DTOs.LoginDTOs;
using HomeScope_Dapper_Api.Models;

namespace HomeScope_Dapper_Api.Repositories.UserRepository
{
    public interface IUserRepository
    {
        Task<AppUser?> FindByUsernameAsync(string username, CancellationToken cancellationToken);
        Task<int?> CreateAsync(CreateRegisterDto dto, string passwordHash, CancellationToken cancellationToken);
        Task<bool> UpdatePasswordHashAsync(int userId, string oldHash, string newHash, CancellationToken cancellationToken);
    }
}
