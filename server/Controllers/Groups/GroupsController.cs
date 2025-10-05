using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Svoi.API.DTO.Requests.Groups;
using Svoi.API.DTO.Responses.Groups;
using Svoi.API.Services.Groups;

namespace Svoi.API.Controllers.Groups {
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class GroupsController : Controller {
        private readonly IGroupService service;

        public GroupsController(IGroupService service) {
            this.service = service;
        }

        [HttpPost]
        public async Task<ActionResult<GroupResponse>> Create(CreateGroupRequest request) {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            string userId = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            var response = await service.CreateGroupAsync(request, userId);
            return Ok(response);
        }

        [HttpGet]
        public async Task<ActionResult<List<GroupResponse>>> GetGroups() {
            string userId = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            var response = await service.GetGroupsAsync(userId);
            return Ok(response);
        }
    }
}
