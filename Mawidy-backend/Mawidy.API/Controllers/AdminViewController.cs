using Microsoft.AspNetCore.Mvc;

namespace Mawidy.API.Controllers
{
    [Route("Admin")]
    public class AdminViewController : Controller
    {
        [HttpGet("Dashboard")]
        public IActionResult Dashboard()
        {
            return View();
        }

        [HttpGet("Appointments")]
        public IActionResult Appointments()
        {
            return View();
        }

        [HttpGet("Branches")]
        public IActionResult Branches()
        {
            return View();
        }

        [HttpGet("Complaints")]
        public IActionResult Complaints()
        {
            return View();
        }

        [HttpGet("Services")]
        public IActionResult Services()
        {
            return View();
        }

        [HttpGet("Users")]
        public IActionResult Users()
        {
            return View();
        }
    }
}

