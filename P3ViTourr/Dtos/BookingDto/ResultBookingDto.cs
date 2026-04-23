using System;

namespace P3ViTourr.Dtos.BookingDtos
{
    public class ResultBookingDto
    {
        public string Id { get; set; }
        public string TourId { get; set; }
        public string SelectedDateId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }
        public int ParticipantCount { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime TourStartDate { get; set; }
        public DateTime BookingDate { get; set; }
        public string BookingStatus { get; set; } // "Pending", "Confirmed", "Cancelled"
    }
}