using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Svoi.API.DTO.Requests.Pins;
using Svoi.API.DTO.Responses.Pins;
using Svoi.API.Services.Pins;

namespace Svoi.API.Controllers.Pins {
    [ApiController]
    [Route("api/v1/pins/[controller]")]
    [Authorize]
    public class SharedController {
        private readonly IPinService service;

        public SharedController(IPinService service) {
            this.service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<PinResponse>> GetSharedPins() {

        }

        [HttpPost]
        public async Task<ActionResult<PinResponse>> CreateSharedPin(CreateSharedPinRequest request) {

        }

        [HttpDelete]
        public async Task<ActionResult> RemoveSharedPin(RemoveSharedPinRequest request) {

        }
    }
}
