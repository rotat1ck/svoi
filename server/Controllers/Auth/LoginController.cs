using Microsoft.AspNetCore.Mvc;
using Svoi.API.DTO.Requests.Auth;
using Svoi.API.DTO.Responses.Auth;
using Svoi.API.Exceptions;
using Svoi.API.Services.Auth;

namespace Svoi.API.Controllers.Auth {
    [ApiController]
    [Route("api/v1/auth/[controller]")]
    public class LoginController : Controller {
        private readonly IUserService service;

        public LoginController(IUserService service) {
            this.service = service;
        }

        [HttpPost("phone")]
        public async Task<ActionResult<LoginResponse>> PhoneLogin(PhoneLoginRequest request) {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userResponse = await service.PhoneLoginAsync(request);
            return Ok(userResponse);
        }

        [HttpPost("username")]
        public async Task<ActionResult<LoginResponse>> UsernameLogin(UsernameLoginRequest request) {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userResponse = await service.UsernameLoginAsync(request);
            return Ok(userResponse);
        }
    }
}
