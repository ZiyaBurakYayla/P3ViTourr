using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using P3ViTourr.Dtos.TourDtos;
using P3ViTourr.Services.TourServices;
using P3ViTourr.Services.BookingServices;
using P3ViTourr.Services.CategoryServices;
using P3ViTourr.Services.DestinationServices;
using P3ViTourr.Services.ReviewServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace P3ViTourr.Controllers
{
    public class AdminTourController : Controller
    {
        private readonly ITourService _tourService;
        private readonly IBookingService _bookingService;
        private readonly ICategoryService _categoryService;
        private readonly IDestinationService _destinationService;
        private readonly IReviewService _reviewService;

        public AdminTourController(ITourService tourService, IBookingService bookingService, ICategoryService categoryService, IDestinationService destinationService, IReviewService reviewService)
        {
            _tourService = tourService;
            _bookingService = bookingService;
            _categoryService = categoryService;
            _destinationService = destinationService;
            _reviewService = reviewService;
        }

        private async Task LoadDropdownData()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Categories = categories.Select(x => new SelectListItem
            {
                Text = x.CategoryName != null && x.CategoryName.ContainsKey("tr") ? x.CategoryName["tr"] : "Bilinmeyen Kategori",
                Value = x.Id
            }).ToList();

            var destinations = await _destinationService.GetAllDestinationsAsync();
            ViewBag.Destinations = destinations.Select(x => new SelectListItem
            {
                Text = (x.City != null && x.City.ContainsKey("tr") ? x.City["tr"] : "") + " - " + (x.Country != null && x.Country.ContainsKey("tr") ? x.Country["tr"] : ""),
                Value = x.Id
            }).ToList();
        }

        public async Task<IActionResult> Index()
        {
            var values = await _tourService.GetAllToursAsync();
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Destinations = await _destinationService.GetAllDestinationsAsync();
            return View(values);
        }

        [HttpGet]
        public async Task<IActionResult> CreateTour()
        {
            await LoadDropdownData();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateTour(CreateTourDto createTourDto)
        {
            ModelState.Remove("StartDate");
            ModelState.Remove("EndDate");
            ModelState.Remove("Status");
            ModelState.Remove("Badge");
            ModelState.Remove("TourPlans");
            ModelState.Remove("AvailableDates");

            if (!ModelState.IsValid)
            {
                await LoadDropdownData();
                return View(createTourDto);
            }

            createTourDto.StartDate = DateTime.Now;
            createTourDto.EndDate = DateTime.Now.AddDays(createTourDto.Duration);

            await _tourService.CreateTourAsync(createTourDto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteTour(string id)
        {
            await _tourService.DeleteTourAsync(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateTour(string id)
        {
            await LoadDropdownData();
            var value = await _tourService.GetByIdTourAsync(id);

            if (value == null) return RedirectToAction("Index");

            var now = DateTime.Now;

            var updateDto = new UpdateTourDto
            {
                Id = value.Id,
                Title = value.Title,
                Description = value.Description,
                Duration = value.Duration,
                Capacity = value.Capacity,
                Price = value.Price,
                Badge = value.Badge,
                IsActive = value.IsActive,
                StartDate = value.StartDate,
                EndDate = value.EndDate,
                Status = value.Status,
                ImageUrls = value.ImageUrls,
                CategoryId = value.CategoryId,
                DestinationId = value.DestinationId,
                PriceUSD = value.PriceUSD,
                PriceEUR = value.PriceEUR,
                PriceTRY = value.PriceTRY,
                TourPlans = value.TourPlans?.Select(x => new TourPlanDto
                {
                    DayNumber = x.DayNumber,
                    Title = x.Title,
                    Description = x.Description
                }).ToList(),
                AvailableDates = value.AvailableDates?
                    .OrderByDescending(x => x.StartDate >= now)
                    .ThenBy(x => x.StartDate)
                    .Select(x => new UpdateTourDateDto
                    {
                        Id = x.Id,
                        StartDate = x.StartDate,
                        EndDate = x.EndDate,
                        Capacity = x.Capacity,
                        EnrolledCount = x.EnrolledCount,
                        IsActive = x.IsActive
                    }).ToList()
            };

            return View(updateDto);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateTour(UpdateTourDto updateTourDto)
        {
            ModelState.Remove("Title");
            ModelState.Remove("Description");
            ModelState.Remove("StartDate");
            ModelState.Remove("EndDate");
            ModelState.Remove("Status");
            ModelState.Remove("TourPlans");
            ModelState.Remove("Badge");
            ModelState.Remove("AvailableDates");
            ModelState.Remove("Price");

            if (!ModelState.IsValid)
            {
                await LoadDropdownData();
                return View(updateTourDto);
            }

            await _tourService.UpdateTourAsync(updateTourDto);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> TourBookings(string id)
        {
            var tour = await _tourService.GetByIdTourAsync(id);
            if (tour != null)
            {
                ViewBag.TourName = tour.Title.ContainsKey("tr") ? tour.Title["tr"] : "Tur";
                ViewBag.TourDates = tour.AvailableDates?.Select(x => x.StartDate.Date).OrderBy(x => x).ToList() ?? new List<DateTime>();
                ViewBag.Tour = tour; 
            }
            else
            {
                ViewBag.TourDates = new List<DateTime>();
            }

            var values = await _bookingService.GetBookingsByTourIdAsync(id);
            return View(values);
        }

        public async Task<IActionResult> TourReviews(string id)
        {
            var tour = await _tourService.GetByIdTourAsync(id);
            ViewBag.TourName = tour?.Title.ContainsKey("tr") == true ? tour.Title["tr"] : "Tur";

            var values = await _reviewService.GetReviewsByTourIdAsync(id);
            return View(values);
        }

        [HttpGet]
        public async Task<IActionResult> TourDates(string id)
        {
            var tour = await _tourService.GetByIdTourAsync(id);
            if (tour == null) return RedirectToAction("Index");
            return View(tour);
        }

        [HttpGet]
        public async Task<IActionResult> TourDateDetails(string tourId, string dateId)
        {
            var tour = await _tourService.GetByIdTourAsync(tourId);
            if (tour == null) return RedirectToAction("Index");

            var tourDate = tour.AvailableDates?.FirstOrDefault(x => x.Id == dateId);
            if (tourDate == null) return RedirectToAction("TourDates", new { id = tourId });

            var allBookings = await _bookingService.GetBookingsByTourIdAsync(tourId);

            var dateBookings = allBookings.Where(x => x.SelectedDateId == dateId || x.TourStartDate.Date == tourDate.StartDate.Date).ToList();

            decimal totalRevenueTRY = 0;
            decimal totalRevenueUSD = 0;
            decimal totalRevenueEUR = 0;
            int totalParticipants = 0;

            foreach (var b in dateBookings)
            {
                if (b.BookingStatus == "Confirmed" || b.BookingStatus == "Onaylandı")
                {
                    totalParticipants += b.ParticipantCount;
                    decimal unitPrice = b.ParticipantCount > 0 ? b.TotalPrice / b.ParticipantCount : b.TotalPrice;

                    if (tour.PriceUSD != null && unitPrice == tour.PriceUSD)
                    {
                        totalRevenueUSD += b.TotalPrice;
                    }
                    else if (tour.PriceEUR != null && unitPrice == tour.PriceEUR)
                    {
                        totalRevenueEUR += b.TotalPrice;
                    }
                    else
                    {
                        totalRevenueTRY += b.TotalPrice;
                    }
                }
            }

            ViewBag.Tour = tour;
            ViewBag.TourName = tour.Title != null && tour.Title.ContainsKey("tr") ? tour.Title["tr"] : "Tur";
            ViewBag.DateRange = $"{tourDate.StartDate:dd MMMM yyyy} - {tourDate.EndDate:dd MMMM yyyy}";
            ViewBag.TotalRevenueTRY = totalRevenueTRY;
            ViewBag.TotalRevenueUSD = totalRevenueUSD;
            ViewBag.TotalRevenueEUR = totalRevenueEUR;
            ViewBag.TotalParticipants = totalParticipants;
            ViewBag.TourId = tourId;

            return View(dateBookings);
        }

        [HttpGet]
        public async Task<IActionResult> ExportExcel(string tourId, string dateId, string status)
        {
            var tour = await _tourService.GetByIdTourAsync(tourId);
            if (tour == null) return RedirectToAction("Index");

            var tourDate = tour.AvailableDates?.FirstOrDefault(x => x.Id == dateId);
            if (tourDate == null) return RedirectToAction("TourDates", new { id = tourId });

            var allBookings = await _bookingService.GetBookingsByTourIdAsync(tourId);
            var dateBookings = allBookings.Where(x => x.SelectedDateId == dateId || x.TourStartDate.Date == tourDate.StartDate.Date).ToList();

            if (status == "confirmed")
            {
                dateBookings = dateBookings.Where(x => x.BookingStatus == "Confirmed" || x.BookingStatus == "Onaylandı").ToList();
            }

            var sb = new System.Text.StringBuilder();

            sb.AppendLine("Müşteri Adı;Telefon;Email;Kişi Sayısı;Tutar;Durum;Kayıt Tarihi");

            foreach (var item in dateBookings)
            {
                string durum = item.BookingStatus switch
                {
                    "Confirmed" => "Onaylandı",
                    "Pending" => "Bekliyor",
                    "Cancelled" => "İptal Edildi",
                    _ => item.BookingStatus 
                };

                string musteriAdi = !string.IsNullOrEmpty(item.CustomerName) ? item.CustomerName.Replace("\"", "").Trim() : "Belirtilmemiş";
                string telefon = !string.IsNullOrEmpty(item.CustomerPhone) ? item.CustomerPhone.Trim() : "";
                string email = !string.IsNullOrEmpty(item.CustomerEmail) ? item.CustomerEmail.Trim() : "";

               
                sb.AppendLine($"\"{musteriAdi}\";\"{telefon}\";\"{email}\";{item.ParticipantCount};{item.TotalPrice};\"{durum}\";\"{item.BookingDate:dd.MM.yyyy HH:mm}\"");
            }

            var preamble = System.Text.Encoding.UTF8.GetPreamble();
            var data = System.Text.Encoding.UTF8.GetBytes(sb.ToString());
            var fileBytes = new byte[preamble.Length + data.Length];
            System.Buffer.BlockCopy(preamble, 0, fileBytes, 0, preamble.Length);
            System.Buffer.BlockCopy(data, 0, fileBytes, preamble.Length, data.Length);

            string fileName = $"Rezervasyon_Raporu_{DateTime.Now:yyyyMMdd_HHmm}.csv";

            return File(fileBytes, "text/csv", fileName);
        }

        [HttpGet]
        public async Task<IActionResult> Search(string q)
        {
            if (string.IsNullOrWhiteSpace(q) || q.Length < 2)
                return Json(new List<object>());

            var currentLang = System.Globalization.CultureInfo.CurrentCulture.TwoLetterISOLanguageName;
            var query = q.ToLower().Trim();

            var tours = await _tourService.GetAllToursAsync();

            var results = tours
                .Where(t => t.IsActive &&
                    (
                        (t.Title != null && t.Title.Values.Any(v => v != null && v.ToLower().Contains(query))) ||
                        (t.Description != null && t.Description.Values.Any(v => v != null && v.ToLower().Contains(query)))
                    ))
                .Take(10)
                .Select(t => new
                {
                    t.Id,
                    t.Title,
                    t.Duration,
                    t.Capacity,
                    t.PriceUSD,
                    t.PriceTRY,
                    t.PriceEUR,
                    ImageUrls = t.ImageUrls != null && t.ImageUrls.Any()
                        ? t.ImageUrls.Take(1).ToList()
                        : new List<string>()
                })
                .ToList();

            return Json(results);
        }
    }
}