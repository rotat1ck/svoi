using Microsoft.AspNetCore.Mvc;
using Svoi.API.DTO.Requests;
using Svoi.API.DTO.Responses;
using Svoi.API.Services;

namespace Svoi.API.Controllers.Core.Auth {
    [ApiController]
    [Route("api/v1/auth/[controller]")]
    public class RegisterController : Controller {
        private readonly IUserService _service;

        public RegisterController(IUserService service) {
            _service = service;
        }

        [HttpPost]
        public async Task<ActionResult<UserResponse>> Register(CreateUserRequest request) {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userResponse = await _service.CreateAsync(request);
            return Ok(userResponse);
        }
    }
}
