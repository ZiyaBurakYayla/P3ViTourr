using Microsoft.AspNetCore.Mvc;
using P3ViTourr.Services.TourServices;

namespace P3ViTourr.ViewComponents.TourViewComponents
{
    public class _AllTourListComponentPartial : ViewComponent
    {
        private readonly ITourService _tourService;

        public _AllTourListComponentPartial(ITourService tourService)
        {
            _tourService = tourService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _tourService.GetAllToursAsync();
            return View(values);
        } 
    }
}
