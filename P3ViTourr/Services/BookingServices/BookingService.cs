using AutoMapper;
using MongoDB.Driver;
using P3ViTourr.Dtos.BookingDtos;
using P3ViTourr.Entities;
using P3ViTourr.Services.EmailServices;
using P3ViTourr.Settings;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace P3ViTourr.Services.BookingServices
{
    public class BookingService : IBookingService
    {
        private readonly IMongoCollection<Booking> _bookingCollection;
        private readonly IMapper _mapper;
        private readonly IMongoCollection<Tour> _tourCollection;
        private readonly IEmailService _emailService;

        public BookingService(IMapper mapper, IDatabaseSettings databaseSettings, IEmailService emailService)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);

            _bookingCollection = database.GetCollection<Booking>(databaseSettings.BookingCollectionName);
            _tourCollection = database.GetCollection<Tour>(databaseSettings.TourCollectionName);

            _mapper = mapper;
            _emailService = emailService;
        }

        public async Task<List<ResultBookingDto>> GetAllBookingsAsync()
        {
            var values = await _bookingCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultBookingDto>>(values);
        }

        public async Task<GetByIdBookingDto> GetByIdBookingAsync(string id)
        {
            var value = await _bookingCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdBookingDto>(value);
        }

        public async Task<List<ResultBookingDto>> GetBookingsByTourIdAsync(string tourId)
        {
            var values = await _bookingCollection.Find(x => x.TourId == tourId).ToListAsync();
            return _mapper.Map<List<ResultBookingDto>>(values);
        }

        public async Task CreateBookingAsync(CreateBookingDto createBookingDto)
        {
            var value = _mapper.Map<Booking>(createBookingDto);
            await _bookingCollection.InsertOneAsync(value);
        }

        public async Task UpdateBookingAsync(UpdateBookingDto updateBookingDto)
        {
            var value = _mapper.Map<Booking>(updateBookingDto);
            await _bookingCollection.ReplaceOneAsync(x => x.Id == updateBookingDto.Id, value);
        }

        public async Task DeleteBookingAsync(string id)
        {
            await _bookingCollection.DeleteOneAsync(x => x.Id == id);
        }

        public async Task<bool> ApproveBookingAsync(string bookingId)
        {
            var booking = await _bookingCollection.Find(x => x.Id == bookingId).FirstOrDefaultAsync();
            if (booking == null || booking.BookingStatus == "Confirmed") return false;

            var tour = await _tourCollection.Find(x => x.Id == booking.TourId).FirstOrDefaultAsync();
            if (tour == null) return false;

            DateTime startDate = booking.TourStartDate;

            if (tour.AvailableDates != null && !string.IsNullOrEmpty(booking.SelectedDateId))
            {
                var tourDate = tour.AvailableDates.FirstOrDefault(x => x.Id == booking.SelectedDateId);
                if (tourDate != null)
                {
                    startDate = tourDate.StartDate;

                    if (tourDate.EnrolledCount + booking.ParticipantCount <= tourDate.Capacity)
                    {
                        tourDate.EnrolledCount += booking.ParticipantCount;
                        await _tourCollection.ReplaceOneAsync(x => x.Id == tour.Id, tour);
                    }
                }
            }

            booking.BookingStatus = "Confirmed";
            await _bookingCollection.ReplaceOneAsync(x => x.Id == bookingId, booking);

            string currencySymbol = "₺";
            decimal unitPrice = booking.ParticipantCount > 0 ? booking.TotalPrice / booking.ParticipantCount : booking.TotalPrice;

            if (tour.PriceUSD == unitPrice) currencySymbol = "$";
            else if (tour.PriceEUR == unitPrice) currencySymbol = "€";

            try
            {
                string tourName = tour.Title != null && tour.Title.ContainsKey("tr") ? tour.Title["tr"] : "Tur";
                string mailSubject = "Rezervasyonunuz Onaylandı! - ViTour";
                string mailMessage = $@"
        <div style='font-family: Arial, sans-serif; padding: 20px; border: 1px solid #eee;'>
            <h2 style='color: #1a6b4a;'>Sayın {booking.CustomerName},</h2>
            <p><strong>{tourName}</strong> turu için yapmış olduğunuz rezervasyonunuz başarıyla onaylanmıştır.</p>
            <hr>
            <p><strong>Tur Başlangıç:</strong> {startDate:dd.MM.yyyy}</p>
            <p><strong>Kişi Sayısı:</strong> {booking.ParticipantCount}</p>
            <p><strong>Toplam Tutar:</strong> {currencySymbol}{booking.TotalPrice:N2}</p>
            <hr>
            <p>Bizi tercih ettiğiniz için teşekkür ederiz. Keyifli turlar dileriz!</p>
        </div>";

                await _emailService.SendEmailAsync(booking.CustomerEmail, mailSubject, mailMessage);
            }
            catch
            {
            }

            return true;
        }

        public async Task<bool> CancelBookingAsync(string id)
        {
            var booking = await _bookingCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
            if (booking == null || booking.BookingStatus == "Cancelled") return false;

            var tour = await _tourCollection.Find(x => x.Id == booking.TourId).FirstOrDefaultAsync();

            if (booking.BookingStatus == "Confirmed")
            {
                if (tour != null && tour.AvailableDates != null && !string.IsNullOrEmpty(booking.SelectedDateId))
                {
                    var tourDate = tour.AvailableDates.FirstOrDefault(x => x.Id == booking.SelectedDateId);
                    if (tourDate != null)
                    {
                        tourDate.EnrolledCount -= booking.ParticipantCount;
                        if (tourDate.EnrolledCount < 0) tourDate.EnrolledCount = 0;

                        await _tourCollection.ReplaceOneAsync(x => x.Id == tour.Id, tour);
                    }
                }
            }

            booking.BookingStatus = "Cancelled";
            await _bookingCollection.ReplaceOneAsync(x => x.Id == id, booking);

            if (tour != null)
            {
                DateTime startDate = booking.TourStartDate;
                if (tour.AvailableDates != null && !string.IsNullOrEmpty(booking.SelectedDateId))
                {
                    var td = tour.AvailableDates.FirstOrDefault(x => x.Id == booking.SelectedDateId);
                    if (td != null) startDate = td.StartDate;
                }

                try
                {
                    string tourName = tour.Title != null && tour.Title.ContainsKey("tr") ? tour.Title["tr"] : "Tur";
                    string mailSubject = "Rezervasyonunuz İptal Edildi - ViTour";
                    string mailMessage = $@"
                    <div style='font-family: Arial, sans-serif; padding: 20px; border: 1px solid #eee;'>
                        <h2 style='color: #d9534f;'>Sayın {booking.CustomerName},</h2>
                        <p><strong>{tourName}</strong> turu için yapmış olduğunuz rezervasyonunuz iptal edilmiştir.</p>
                        <hr>
                        <p><strong>Tur Başlangıç:</strong> {startDate:dd.MM.yyyy}</p>
                        <p><strong>Kişi Sayısı:</strong> {booking.ParticipantCount}</p>
                        <hr>
                        <p>Herhangi bir sorunuz varsa bizimle iletişime geçebilirsiniz. İyi günler dileriz.</p>
                    </div>";

                    await _emailService.SendEmailAsync(booking.CustomerEmail, mailSubject, mailMessage);
                }
                catch
                {
                }
            }

            return true;
        }
    }
}