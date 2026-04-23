using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using P3ViTourr.Dtos.BookingDtos;
using P3ViTourr.Services.BookingServices;
using P3ViTourr.Services.TourServices;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace P3ViTourr.Controllers
{
    public class AdminBookingController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly ITourService _tourService;

        public AdminBookingController(IBookingService bookingService, ITourService tourService)
        {
            _bookingService = bookingService;
            _tourService = tourService;
        }

        public async Task<IActionResult> Index()
        {
            var values = await _bookingService.GetAllBookingsAsync();
            ViewBag.Tours = await _tourService.GetAllToursAsync();
            return View(values);
        }

        [HttpGet]
        public async Task<IActionResult> BookingDetail(string id)
        {
            var booking = await _bookingService.GetByIdBookingAsync(id);
            if (booking == null) return RedirectToAction("Index");

            var tour = await _tourService.GetByIdTourAsync(booking.TourId);

            ViewBag.TourName = tour?.Title != null && tour.Title.ContainsKey("tr")
                ? tour.Title["tr"]
                : "Bilinmeyen Tur";

            if (tour?.AvailableDates != null && !string.IsNullOrEmpty(booking.SelectedDateId))
            {
                var matchedDate = tour.AvailableDates
                    .FirstOrDefault(d => d.Id == booking.SelectedDateId);

                if (matchedDate != null)
                {
                    booking.TourStartDate = matchedDate.StartDate;
                }
            }

            if (booking.TourStartDate == default)
            {
                var nextDate = tour?.AvailableDates?
                    .Where(d => d.StartDate > DateTime.MinValue)
                    .OrderBy(d => d.StartDate)
                    .FirstOrDefault();

                if (nextDate != null)
                    booking.TourStartDate = nextDate.StartDate;
            }

            ViewBag.Tour = tour;
            return View(booking);
        }

        public async Task<IActionResult> ExportToExcel()
        {
            var bookings = await _bookingService.GetAllBookingsAsync();
            var tours = await _tourService.GetAllToursAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Rezervasyonlar");

            worksheet.Cell(1, 1).Value = "Müşteri";
            worksheet.Cell(1, 2).Value = "İletişim";
            worksheet.Cell(1, 3).Value = "Tur";
            worksheet.Cell(1, 4).Value = "Kişi Sayısı";
            worksheet.Cell(1, 5).Value = "Toplam Tutar";
            worksheet.Cell(1, 6).Value = "Tur Başlangıç";
            worksheet.Cell(1, 7).Value = "İşlem Tarihi";
            worksheet.Cell(1, 8).Value = "Durum";

            worksheet.Row(1).Style.Font.Bold = true;

            int row = 2;
            foreach (var item in bookings)
            {
                var tour = tours.Find(x => x.Id == item.TourId);

                DateTime startDate = item.TourStartDate;
                if (startDate == default && tour?.AvailableDates != null && !string.IsNullOrEmpty(item.SelectedDateId))
                {
                    var d = tour.AvailableDates.FirstOrDefault(x => x.Id == item.SelectedDateId);
                    if (d != null) startDate = d.StartDate;
                }

                worksheet.Cell(row, 1).Value = item.CustomerName;
                worksheet.Cell(row, 2).Value = $"{item.CustomerEmail} - {item.CustomerPhone}";
                worksheet.Cell(row, 3).Value = tour?.Title?.ContainsKey("tr") == true ? tour.Title["tr"] : "";
                worksheet.Cell(row, 4).Value = item.ParticipantCount;
                worksheet.Cell(row, 5).Value = item.TotalPrice;
                worksheet.Cell(row, 6).Value = startDate != default ? startDate.ToShortDateString() : "—";
                worksheet.Cell(row, 7).Value = item.BookingDate.ToShortDateString();
                worksheet.Cell(row, 8).Value = item.BookingStatus;
                row++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Tum_Rezervasyonlar.xlsx"
            );
        }

        public async Task<IActionResult> DeleteBooking(string id)
        {
            await _bookingService.DeleteBookingAsync(id);
            return RedirectToAction("Index");
        }

        [HttpGet("[controller]/[action]/{id}")]
        public async Task<IActionResult> ApproveBooking(string id)
        {
            await _bookingService.ApproveBookingAsync(id);
            var referer = Request.Headers["Referer"].ToString();
            return string.IsNullOrEmpty(referer) ? RedirectToAction("Index") : Redirect(referer);
        }

        [HttpGet("[controller]/[action]/{id}")]
        public async Task<IActionResult> CancelBooking(string id)
        {
            await _bookingService.CancelBookingAsync(id);
            var referer = Request.Headers["Referer"].ToString();
            return string.IsNullOrEmpty(referer) ? RedirectToAction("Index") : Redirect(referer);
        }
    }
}