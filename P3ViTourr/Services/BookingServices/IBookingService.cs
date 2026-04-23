using P3ViTourr.Dtos.BookingDtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace P3ViTourr.Services.BookingServices
{
    public interface IBookingService
    {
        Task<List<ResultBookingDto>> GetAllBookingsAsync();
        Task<GetByIdBookingDto> GetByIdBookingAsync(string id);
        Task<List<ResultBookingDto>> GetBookingsByTourIdAsync(string tourId);
        Task CreateBookingAsync(CreateBookingDto createBookingDto);
        Task UpdateBookingAsync(UpdateBookingDto updateBookingDto);
        Task DeleteBookingAsync(string id);
        Task<bool> ApproveBookingAsync(string bookingId);
        Task<bool> CancelBookingAsync(string id);
    }
}