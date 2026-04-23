using Microsoft.AspNetCore.Mvc;

namespace P3ViTourr.Controllers
{
    public class TourController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
