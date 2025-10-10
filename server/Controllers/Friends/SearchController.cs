using Microsoft.AspNetCore.Mvc;

namespace Svoi.API.Controllers.Friends {
    [ApiController]
    [Route("api/v1/friends/[controller]")]
    public class SearchController : Controller {
        [HttpGet]
        public IActionResult Index() {
            return View();
        }
    }
}
