using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace P3ViTourr.Entities
{
    public class Booking : BaseEntity
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string TourId { get; set; }
        public string SelectedDateId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }

        public int ParticipantCount { get; set; } 

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal TotalPrice { get; set; }

        public DateTime TourStartDate { get; set; }
        public DateTime BookingDate { get; set; } = DateTime.UtcNow;

        public string BookingStatus { get; set; } 
    }
}