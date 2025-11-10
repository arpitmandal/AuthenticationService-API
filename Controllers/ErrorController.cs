using Microsoft.AspNetCore.Mvc;

namespace AuthenticationAPI.Controllers
{
    public class ErrorController : Controller
    {
        [HttpGet]
        [Route("Error/AccessDenied")]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}