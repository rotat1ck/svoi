using Microsoft.AspNetCore.Mvc;
using Svoi.API.DTO.Requests.Auth;
using Svoi.API.Services.Auth.Verify;

namespace Svoi.API.Controllers.Auth.Verify {
    [ApiController]
    [Route("api/v1/auth/[controller]")]
    public class VerifyController : Controller {
        private readonly IVerifyService service;

        public VerifyController(IVerifyService service) {
            this.service = service;
        }

        [HttpGet]
        public async Task VerifyPhone(PhoneVerificationRequest request, CancellationToken cancellationToken) {
            Response.ContentType = "text/event-stream";
            Response.Headers["Cache-Control"] = "no-cache";
            Response.Headers["Connection"] = "keep-alive";

            using var writer = new StreamWriter(Response.Body);
            await service.SubscribeAsync(request, writer, cancellationToken);
            await Task.Delay(TimeSpan.FromMinutes(5), cancellationToken);
        }
    }
}
