using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace P3ViTourr.Entities
{
    public class Review
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string TourId { get; set; } 

        public string CustomerName { get; set; }
        public string Comment { get; set; }

        public int GuideRating { get; set; }    // Rehber
        public int ComfortRating { get; set; }  // Konfor
        public int LocationRating { get; set; } // Lokasyon
        public int ServiceRating { get; set; }  // Hizmet/Fiyat Oranı

        public bool IsApproved { get; set; }

        public bool IsToxic { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}