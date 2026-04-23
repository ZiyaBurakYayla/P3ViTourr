using Microsoft.AspNetCore.Mvc;

namespace P3ViTourr.ViewComponents.AdminLayoutcomponents
{
    public class _AdminTopbarComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
