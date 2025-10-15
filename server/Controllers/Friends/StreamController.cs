using System.Security.Claims;
using System.Threading;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Svoi.API.Services.Friends.SSE;

namespace Svoi.API.Controllers.Friends {
    [ApiController]
    [Route("api/v1/friends/geopos/[controller]")]
    [Authorize]
    public class StreamController : Controller {
        private readonly IFriendSseService service;

        public StreamController(IFriendSseService service) {
            this.service = service;
        }

        [HttpGet]
        public async Task StreamGeoPos(CancellationToken cancellationToken) {
            var requesterId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            Response.ContentType = "text/event-stream";
            Response.Headers["Cache-Control"] = "no-cache";
            Response.Headers["Connection"] = "keep-alive";

            using var writer = new StreamWriter(Response.Body);
            await service.SubscribeAsync(requesterId, writer, cancellationToken);
            await Task.Delay(Timeout.Infinite, cancellationToken);
        }
    }
}
