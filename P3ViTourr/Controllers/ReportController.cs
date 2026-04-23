using Microsoft.AspNetCore.Mvc;
using P3ViTourr.Services.TourServices;
using P3ViTourr.Services.BookingServices;
using P3ViTourr.Services.ReviewServices;
using P3ViTourr.Services.DestinationServices;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Globalization;

namespace P3ViTourr.Controllers
{
    public class ReportController : Controller
    {
        private readonly ITourService _tourService;
        private readonly IBookingService _bookingService;
        private readonly IReviewService _reviewService;
        private readonly IDestinationService _destinationService;

        public ReportController(
            ITourService tourService,
            IBookingService bookingService,
            IReviewService reviewService,
            IDestinationService destinationService)
        {
            _tourService = tourService;
            _bookingService = bookingService;
            _reviewService = reviewService;
            _destinationService = destinationService;
        }

        public async Task<IActionResult> Index()
        {
            var lang = CultureInfo.CurrentCulture.TwoLetterISOLanguageName;
            var tours = await _tourService.GetAllToursAsync();
            var bookings = await _bookingService.GetAllBookingsAsync();
            var reviews = await _reviewService.GetAllReviewsAsync();
            var dests = await _destinationService.GetAllDestinationsAsync();

            var activeTours = tours.Where(t => t.IsActive).ToList();

            ViewBag.TotalTours = activeTours.Count;
            ViewBag.TotalBookings = bookings.Count;
            ViewBag.TotalRevenue = bookings.Sum(b => b.TotalPrice);

            ViewBag.AvgRating = reviews.Any()
                ? reviews.Average(r => (r.GuideRating + r.ComfortRating + r.LocationRating + r.ServiceRating) / 4.0)
                : 0.0;

            var totalCapacity = activeTours.Sum(t => t.Capacity);
            var enrolled = bookings.Sum(b => b.ParticipantCount);
            ViewBag.OccupancyRate = totalCapacity > 0
                ? Math.Min(100.0, (enrolled / (double)totalCapacity) * 100)
                : 0.0;

            ViewBag.MonthlyBookings = bookings
                .GroupBy(b => b.BookingDate.Month)
                .Select(g => new { Month = g.Key, Count = g.Count() })
                .OrderBy(x => x.Month)
                .ToList<dynamic>();

            ViewBag.TopTours = bookings
                .GroupBy(b => b.TourId)
                .Select(g =>
                {
                    var tour = activeTours.FirstOrDefault(t => t.Id == g.Key);
                    if (tour == null) return null;

                    var destId = tour.DestinationId;
                    var dest = dests.FirstOrDefault(d => d.Id == destId);
                    var destName = dest?.City?.ContainsKey(lang) == true ? dest.City[lang] : "";
                    var title = tour.Title?.ContainsKey(lang) == true ? tour.Title[lang] : "Tur";
                    var img = tour.ImageUrls?.FirstOrDefault();

                    return new
                    {
                        Title = title,
                        Duration = tour.Duration,
                        DestinationName = destName,
                        ImageUrl = img,
                        BookingCount = g.Count()
                    };
                })
                .Where(x => x != null)
                .OrderByDescending(x => x.BookingCount)
                .Take(5)
                .ToList<dynamic>();


            ViewBag.DestinationStats = activeTours
                .GroupBy(t => t.DestinationId)
                .Select(g =>
                {
                    var dest = dests.FirstOrDefault(d => d.Id == g.Key);
                    var name = dest?.City?.ContainsKey(lang) == true ? dest.City[lang] : "Diğer";
                    return new { Name = name, TourCount = g.Count() };
                })
                .OrderByDescending(x => x.TourCount)
                .Take(5)
                .ToList<dynamic>();

            ViewBag.RecentBookings = bookings
                .OrderByDescending(b => b.BookingDate)
                .Take(8)
                .Select(b =>
                {
                    var tour = activeTours.FirstOrDefault(t => t.Id == b.TourId);
                    var tourName = tour?.Title?.ContainsKey(lang) == true ? tour.Title[lang] : "Tur";
                    return new
                    {
                        b.CustomerName,
                        TourName = tourName,
                        b.BookingDate,
                        b.ParticipantCount,
                        b.TotalPrice,
                    };
                })
                .ToList<dynamic>();

            return View();
        }
    }
}
