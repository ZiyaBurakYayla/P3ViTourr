using Microsoft.AspNetCore.Mvc;
using P3ViTourr.Services.CategoryServices;
using P3ViTourr.Services.DestinationServices;
using System.Threading.Tasks;

namespace P3ViTourr.ViewComponents
{
    public class _TourWidgetSelectComponentPartial : ViewComponent
    {
        private readonly ICategoryService _categoryService;
        private readonly IDestinationService _destinationService;

        public _TourWidgetSelectComponentPartial(
            ICategoryService categoryService,
            IDestinationService destinationService)
        {
            _categoryService = categoryService;
            _destinationService = destinationService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            var destinations = await _destinationService.GetAllDestinationsAsync();

            ViewBag.Categories = categories;
            ViewBag.Destinations = destinations;

            return View();
        }
    }
}