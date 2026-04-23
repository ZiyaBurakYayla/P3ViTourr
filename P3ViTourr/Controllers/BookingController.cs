using Microsoft.AspNetCore.Mvc;
using P3ViTourr.Dtos.BookingDtos;
using P3ViTourr.Services.BookingServices;
using System.Threading.Tasks;

namespace P3ViTourr.Controllers
{
    public class BookingController : Controller
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateBooking(CreateBookingDto createBookingDto)
        {
            createBookingDto.BookingStatus = "Beklemede";
            await _bookingService.CreateBookingAsync(createBookingDto);

            return RedirectToAction("BookingSuccess");
        }

        public IActionResult BookingSuccess()
        {
            return View();
        }
    }
}