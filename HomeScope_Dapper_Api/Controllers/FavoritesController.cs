using HomeScope_Dapper_Api.DTOs.ProductDTOs;
using HomeScope_Dapper_Api.Repositories.FavoriteRepository;
using HomeScope_Dapper_Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = "Member,Agent,Admin")]
    [ApiController]
    public class FavoritesController(IFavoriteRepository favorites, ICurrentUserService currentUser) : ControllerBase
    {
        [HttpGet("mine")]
        public async Task<ActionResult<List<ResultProductWithCategoryDto>>> GetMine(CancellationToken cancellationToken)
        {
            if (currentUser.UserId is not { } userId)
            {
                return Unauthorized();
            }

            return Ok(await favorites.GetFavoritesByUserIdAsync(userId, cancellationToken));
        }

        [HttpGet("mine/ids")]
        public async Task<ActionResult<List<int>>> GetMyFavoriteIds(CancellationToken cancellationToken)
        {
            if (currentUser.UserId is not { } userId)
            {
                return Unauthorized();
            }

            return Ok(await favorites.GetFavoriteProductIdsByUserIdAsync(userId, cancellationToken));
        }

        [HttpPost("{productId:int:min(1)}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Add(int productId, CancellationToken cancellationToken)
        {
            if (currentUser.UserId is not { } userId)
            {
                return Unauthorized();
            }

            var added = await favorites.AddFavoriteAsync(userId, productId, cancellationToken);
            return added ? NoContent() : NotFound();
        }

        [HttpDelete("{productId:int:min(1)}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Remove(int productId, CancellationToken cancellationToken)
        {
            if (currentUser.UserId is not { } userId)
            {
                return Unauthorized();
            }

            await favorites.RemoveFavoriteAsync(userId, productId, cancellationToken);
            return NoContent();
        }
    }
}
