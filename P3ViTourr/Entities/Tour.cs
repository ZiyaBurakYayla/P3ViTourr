using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace P3ViTourr.Entities
{
    public enum TourStatus
    {
        Active = 1,     // Satışa açık, tarihi gelmemiş
        Completed = 2,  // Tarihi geçmiş, tamamlanmış (Geçmiş Turlar)
        Cancelled = 3   // İptal edilmiş
    }

    public class Tour : BaseEntity
    {
        public Dictionary<string, string> Title { get; set; }
        public Dictionary<string, string> Description { get; set; }

        public int Duration { get; set; }
        public int Capacity { get; set; }

        [BsonRepresentation(MongoDB.Bson.BsonType.Decimal128)]
        public decimal Price { get; set; }

        public string Badge { get; set; }
        public bool IsActive { get; set; }

        public DateTime StartDate { get; set; } 
        public DateTime EndDate { get; set; }   
        public TourStatus Status { get; set; } = TourStatus.Active; 

        public List<string> ImageUrls { get; set; }
        public List<TourPlan> TourPlans { get; set; }

        public Tour()
        {
            Title = new Dictionary<string, string>();
            Description = new Dictionary<string, string>();
            ImageUrls = new List<string>();
            TourPlans = new List<TourPlan>();
        }

        public string CategoryId { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string DestinationId { get; set; }

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal? PriceUSD { get; set; }

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal? PriceEUR { get; set; }

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal? PriceTRY { get; set; }
        public List<TourDate> AvailableDates { get; set; } = new List<TourDate>();
    }
    [BsonIgnoreExtraElements]
    public class TourDate
    {
        [BsonElement("Id")] 
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Capacity { get; set; }
        public int EnrolledCount { get; set; }
        public bool IsActive { get; set; } = true;
    }
}