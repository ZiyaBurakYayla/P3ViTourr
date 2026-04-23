using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using Microsoft.AspNetCore.Http;
using P3ViTourr.Services.CategoryServices;
using P3ViTourr.Services.DestinationServices;
using P3ViTourr.Services.ReviewServices;
using P3ViTourr.Services.TourServices;
using System.Linq;
using System;
using System.Threading.Tasks;

namespace P3ViTourr.Controllers
{
    public class DefaultController : Controller
    {
        private readonly ITourService _tourService;
        private readonly IReviewService _reviewService;
        private readonly ICategoryService _categoryService;
        private readonly IDestinationService _destinationService;

        public DefaultController(
            ITourService tourService,
            IReviewService reviewService,
            ICategoryService categoryService,
            IDestinationService destinationService)
        {
            _tourService = tourService;
            _reviewService = reviewService;
            _categoryService = categoryService;
            _destinationService = destinationService;
        }

        public async Task<IActionResult> Index(
    string searchQuery,
    string category,
    string destinationId,
    string duration,
    int? guestCount,
    decimal? maxPrice,
    string filter,
    int page = 1)
        {
            var currentLang = CultureInfo.CurrentCulture.TwoLetterISOLanguageName;

            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Destinations = await _destinationService.GetAllDestinationsAsync();

            var tours = await _tourService.GetAllToursAsync();
            var activeTours = tours.Where(x => x.IsActive).ToList();
            

            if (!string.IsNullOrWhiteSpace(destinationId))
                activeTours = activeTours.Where(x => x.DestinationId == destinationId).ToList();

            if (!string.IsNullOrWhiteSpace(category))
            {
                var cat = category.ToLower().Trim();
                activeTours = activeTours.Where(x =>
                    x.CategoryName != null &&
                    x.CategoryName.ContainsKey(currentLang) &&
                    x.CategoryName[currentLang].ToLower().Trim() == cat
                ).ToList();
            }

            if (maxPrice.HasValue && maxPrice.Value > 0)
                activeTours = activeTours.Where(x => x.Price <= maxPrice.Value).ToList();

            if (!string.IsNullOrEmpty(filter) && filter == "affordable" && activeTours.Any())
            {
                var avg = activeTours.Average(x => x.Price);
                activeTours = activeTours.Where(x => x.Price <= avg).ToList();
            }

            if (!string.IsNullOrWhiteSpace(duration))
            {
                var parts = duration.Split('-');
                if (parts.Length == 2 &&
                    int.TryParse(parts[0], out int minD) &&
                    int.TryParse(parts[1], out int maxD))
                {
                    activeTours = activeTours
                        .Where(x => x.Duration >= minD && x.Duration <= maxD)
                        .ToList();
                }
            }

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                var q = searchQuery.ToLower().Trim();
                activeTours = activeTours.Where(x =>
                    (x.Title != null && x.Title.ContainsKey(currentLang) &&
                     x.Title[currentLang].ToLower().Contains(q)) ||
                    (x.Description != null && x.Description.ContainsKey(currentLang) &&
                     x.Description[currentLang].ToLower().Contains(q))
                ).ToList();
            }

            const int pageSize = 6;
            int totalCount = activeTours.Count;
            int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            if (page < 1) page = 1;
            if (totalPages > 0 && page > totalPages) page = totalPages;

            var pagedTours = activeTours
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalCount = totalCount;
            ViewBag.SearchQuery = searchQuery;
            ViewBag.Category = category;
            ViewBag.DestinationId = destinationId;
            ViewBag.Duration = duration;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.Filter = filter;

            var footerImages = tours
    .Where(x => x.IsActive && x.ImageUrls != null && x.ImageUrls.Any())
    .SelectMany(x => x.ImageUrls)
    .OrderBy(_ => Guid.NewGuid())
    .Take(8)
    .ToList();
            ViewBag.FooterGalleryImages = footerImages;

            return View(pagedTours);
        }

        public async Task<IActionResult> TourDetails(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Index");

            var tour = await _tourService.GetByIdTourAsync(id);
            if (tour == null) return RedirectToAction("Index");

            if (!string.IsNullOrEmpty(tour.DestinationId))
            {
                var destination = await _destinationService.GetByIdDestinationAsync(tour.DestinationId);
                ViewBag.Destination = destination;
            }

            var reviews = await _reviewService.GetReviewsByTourIdAsync(id);
            ViewBag.Reviews = reviews;

            return View(tour);
        }

        [HttpPost]
        public async Task<IActionResult> AddReview(P3ViTourr.Dtos.ReviewDtos.CreateReviewDto createReviewDto)
        {
            createReviewDto.CreatedDate = DateTime.Now;
            await _reviewService.CreateReviewAsync(createReviewDto);
            return RedirectToAction("TourDetails", new { id = createReviewDto.TourId });
        }

        [HttpPost]
        public IActionResult ChangeLanguage(string culture, string returnUrl)
        {
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) }
            );
            return LocalRedirect(returnUrl ?? "/");
        }

        [HttpPost]
        public IActionResult ChangeCurrency(string currency, string returnUrl)
        {
            Response.Cookies.Append(
                "SelectedCurrency",
                currency,
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) }
            );

            return LocalRedirect(returnUrl ?? "/");
        }
    }
}