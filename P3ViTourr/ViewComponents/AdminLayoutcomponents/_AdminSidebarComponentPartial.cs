using Microsoft.AspNetCore.Mvc;

namespace P3ViTourr.ViewComponents.AdminLayoutcomponents
{
    public class _AdminSidebarComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
