using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Svoi.API.DTO.Requests.Pins;
using Svoi.API.DTO.Responses.Pins;
using Svoi.API.Repositories.Pins;
using Svoi.API.Services.Pins;

namespace Svoi.API.Controllers.Pins {
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class PinsController : Controller {
        private readonly IPinService service;

        public PinsController(IPinService service) {
            this.service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<PinResponse>>> GetPins() {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var pins = await service.GetPinsAsync(userId);
            return Ok(pins);
        }

        [HttpPost]
        public async Task<ActionResult<PinResponse>> CreatePin(CreatePinRequest request) {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var pinResponse = await service.CreatePinAsync(request, userId);
            return Ok(pinResponse);
        }

        [HttpPut]
        public async Task<ActionResult<PinResponse>> UpdatePin(UpdatePinRequest request) {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var pinResponse = await service.UpdatePinAsync(request, userId);
            return Ok(pinResponse);
        }

        [HttpDelete]
        public async Task<ActionResult<PinResponse>> RemovePin(RemovePinRequest request) {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await service.RemovePinAsync(request, userId);
            return Ok();
        }
    }
}
