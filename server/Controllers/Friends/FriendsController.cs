using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Svoi.API.DTO.Requests.Freinds;
using Svoi.API.DTO.Responses.Friends;
using Svoi.API.Services.Friends;

namespace Svoi.API.Controllers.Friends {
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class FriendsController : Controller {
        private readonly IFriendService service;

        public FriendsController(IFriendService service) {
            this.service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<FriendResponse>>> GetFriends() {
            string requesterId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var friends = await service.GetFriendsAsync(requesterId);
            return Ok(friends);
        }

        [HttpPost]
        public async Task<ActionResult<FriendResponse>> CreateFriend(CreateFriendRequest request) {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            string requesterId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var newFriend = await service.CreateFriendAsync(request, requesterId);
            return Ok(newFriend);
        }

        [HttpPut]
        public async Task<ActionResult<FriendResponse>> UpdateFriend(UpdateFriendRequest request) {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            string requesterId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var newFriend = await service.UpdateFriendAsync(request, requesterId);
            return Ok(newFriend);
        }

        [HttpDelete]
        public async Task<ActionResult> RemoveFriend(RemoveFriendRequest request) {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            string requesterId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await service.RemoveFriendAsync(request, requesterId);
            return Ok();
        }
    }
}
