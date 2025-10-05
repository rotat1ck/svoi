using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Svoi.API.DTO.Requests.Groups;
using Svoi.API.DTO.Responses.Groups;
using Svoi.API.Services.Groups;

namespace Svoi.API.Controllers.Groups {
    [ApiController]
    [Route("api/v1/groups/[controller]")]
    [Authorize]
    public class InvitesController : Controller {
        private readonly IGroupService service;

        public InvitesController(IGroupService service) {
            this.service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<RelationResponse>>> GetInvites() {
            string userId = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            var relations = await service.GetRelationsAsync(userId);

            return Ok(relations);
        }

        [HttpPost]
        public async Task<ActionResult<RelationResponse>> CreateInvite(CreateRelationRequest request) {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            string userId = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            var relation = await service.CreateRelationAsync(request, userId);

            return Ok(relation);
        }

        [HttpPut]
        public async Task<ActionResult<RelationResponse>> UpdateInvite(UpdateRelationRequest request) {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            string userId = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            var relation = await service.UpdateRelationAsync(request, userId);

            return Ok(relation);
        }

        [HttpDelete]
        public async Task<ActionResult> RemoveInvite(RemoveRelationRequest request) {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            string userId = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            await service.RemoveRelationAsync(request, userId);

            return Ok();
        }
    }
}
