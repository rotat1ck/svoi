using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Svoi.API.DTO.Requests.Pins;
using Svoi.API.DTO.Responses.Pins;
using Svoi.API.Services.Pins;

namespace Svoi.API.Controllers.Pins {
    [ApiController]
    [Route("api/v1/pins/[controller]")]
    [Authorize]
    public class SharedController : Controller {
        private readonly IPinService service;

        public SharedController(IPinService service) {
            this.service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<SharedPinResponse>>> GetSharingPins() {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var shared = await service.GetSharingPinsAsync(userId);
            return Ok(shared);
        }

        [HttpPost]
        public async Task<ActionResult<SharedPinResponse>> CreateSharedPin(CreateSharedPinRequest request) {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var shared = await service.CreateSharedPinAsync(request, userId);
            return Ok(shared);
        }

        [HttpDelete]
        public async Task<ActionResult> RemoveSharedPin(RemoveSharedPinRequest request) {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await service.RemoveSharedPinAsync(request, userId);
            return Ok();
        }
    }
}
