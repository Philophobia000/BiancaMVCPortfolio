using Microsoft.AspNetCore.Mvc;

namespace BiancaMVCPortfolio.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult About() => View();
        public IActionResult Projects() => View();
        public IActionResult Contact() => View();

        // Fake form submission (front-end demo only)
        [HttpPost]
        public IActionResult SubmitContact()
        {
            ViewBag.Message = "✅ Thank you! Your message has been received (front-end demo).";
            return View("Contact");
        }
    }
}