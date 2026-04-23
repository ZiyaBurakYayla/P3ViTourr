using System;

namespace P3ViTourr.Dtos.ReviewDtos
{
    public class ResultReviewByTourIdDto
    {
        public string Id { get; set; }
        public string TourId { get; set; }
        public string CustomerName { get; set; }
        public string Comment { get; set; }
        public int GuideRating { get; set; }    // Rehber
        public int ComfortRating { get; set; }  // Konfor
        public int LocationRating { get; set; } // Lokasyon
        public int ServiceRating { get; set; }  // Hizmet
        public DateTime CreatedDate { get; set; }
        public double AverageRating => (GuideRating + ComfortRating + LocationRating + ServiceRating) / 4.0;
    }
}