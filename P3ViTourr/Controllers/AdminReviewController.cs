using Microsoft.AspNetCore.Mvc;
using P3ViTourr.Dtos.ReviewDtos;
using P3ViTourr.Services.ReviewServices;
using P3ViTourr.Services.TourServices;
using System.Threading.Tasks;

namespace P3ViTourr.Controllers
{
    public class AdminReviewController : Controller
    {
        private readonly IReviewService _reviewService;
        private readonly ITourService _tourService;

        public AdminReviewController(IReviewService reviewService, ITourService tourService)
        {
            _reviewService = reviewService;
            _tourService = tourService;
        }

        public async Task<IActionResult> Index()
        {
            var values = await _reviewService.GetAllReviewsAsync();

            var tours = await _tourService.GetAllToursAsync();
            ViewBag.Tours = tours;

            return View(values);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateReview(string id)
        {
            var value = await _reviewService.GetReviewByIdAsync(id);
            if (value == null) return RedirectToAction("Index");

            var tour = await _tourService.GetByIdTourAsync(value.TourId);
            ViewBag.TourName = tour != null && tour.Title.ContainsKey("tr") ? tour.Title["tr"] : "Bilinmeyen Tur";

            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateReview(UpdateReviewDto updateReviewDto)
        {
            await _reviewService.UpdateReviewAsync(updateReviewDto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteReview(string id)
        {
            await _reviewService.DeleteReviewAsync(id);
            return RedirectToAction("Index");
        }
    }
}