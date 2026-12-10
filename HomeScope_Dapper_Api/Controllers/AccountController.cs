using HomeScope_Dapper_Api.Services;
using HomeScope_Dapper_Api.DTOs.LoginDTOs;
using HomeScope_Dapper_Api.Repositories.UserRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Agent,Member")]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public class AccountController(IUserRepository users, ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet("me")]
    [HttpGet("{userId:int:min(1)}")]
    public async Task<ActionResult<AccountProfileDto>> GetProfile([FromRoute] int? userId,
        [FromQuery(Name = "userId")] int? queryUserId, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } currentUserId)
            return Unauthorized();
        if ((userId.HasValue && userId.Value != currentUserId)
            || (queryUserId.HasValue && queryUserId.Value != currentUserId))
            return Forbid();

        var profile = await users.GetProfileAsync(currentUserId, cancellationToken);
        return profile is null ? Unauthorized() : Ok(profile);
    }
}
