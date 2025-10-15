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
    public class GeoPosController : Controller {
        private readonly IFriendService service;

        public GeoPosController(IFriendService service) {
            this.service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<GeoPosResponse>>> GetAll() {
            string requesterId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var response = await service.GetFriendsGeoPosAsync(requesterId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<GeoPosResponse>> UpdateGeoPos(GeoPosRequest request) {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            string requesterId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var response = await service.UpdateGeoPosAsync(request, requesterId);
            return Ok(response);
        }
    }
}
