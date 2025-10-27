using Microsoft.AspNetCore.Mvc;
using Svoi.API.Services.Auth.Verify;

namespace Svoi.API.Controllers.Auth.Verify {
    [ApiController]
    [Route("api/v1/auth/verify/[controller]")]
    public class ResultController : Controller {
        private readonly IVerifyService service;

        public ResultController(IVerifyService service) {
            this.service = service;
        }

        [HttpPost]
        public async Task VerifyResult() {
            var form = await HttpContext.Request.ReadFormAsync();

            form.TryGetValue("data[0]", out var dataValue);
            var parts = dataValue.ToString().Split('\n', StringSplitOptions.RemoveEmptyEntries);

            if (parts[0] == "callcheck_status" && parts[2] == "401") {
                await service.PublishAsync(parts[1]);
            }

            await HttpContext.Response.WriteAsync("100");
        }
    }
}
