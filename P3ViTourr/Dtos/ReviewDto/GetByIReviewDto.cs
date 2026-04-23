using System;

namespace P3ViTourr.Dtos.ReviewDtos
{
    public class GetByIdReviewDto
    {
        public string Id { get; set; }
        public string TourId { get; set; }
        public string CustomerName { get; set; }
        public string Comment { get; set; }
        public int GuideRating { get; set; }
        public int ComfortRating { get; set; }
        public int LocationRating { get; set; }
        public int ServiceRating { get; set; }
        public bool IsApproved { get; set; }
        public bool IsToxic { get; set; }
        public DateTime CreatedDate { get; set; }
        public double AverageRating => (GuideRating + ComfortRating + LocationRating + ServiceRating) / 4.0;
    }
}