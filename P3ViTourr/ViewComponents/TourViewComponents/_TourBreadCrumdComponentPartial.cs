using Microsoft.AspNetCore.Mvc;

namespace P3ViTourr.ViewComponents.TourViewComponents
{
    public class _TourBreadCrumdComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
