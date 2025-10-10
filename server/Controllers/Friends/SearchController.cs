using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Svoi.API.DTO.Requests.Friends;
using Svoi.API.DTO.Responses.Friends;
using Svoi.API.Services.Friends;

namespace Svoi.API.Controllers.Friends {
    [ApiController]
    [Route("api/v1/friends/[controller]")]
    [Authorize]
    public class SearchController : Controller {
        private readonly IFriendService service;

        public SearchController(IFriendService service) {
            this.service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<SearchResponse>>> Search(SearchRequest request) {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var response = await service.SearchUsersByUsernameAsync(request.username, userId);
            return Ok(response);
        }
    }
}
