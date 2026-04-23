using P3ViTourr.Entities;
using System;
using System.Collections.Generic;

namespace P3ViTourr.Dtos.TourDtos
{
    public class UpdateTourDto
    {
        public string Id { get; set; }
        public Dictionary<string, string> Title { get; set; }
        public Dictionary<string, string> Description { get; set; }
        public int Duration { get; set; }
        public int Capacity { get; set; }
        public decimal Price { get; set; }
        public string? Badge { get; set; }
        public bool IsActive { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public TourStatus Status { get; set; }
        public List<string> ImageUrls { get; set; }
        public List<TourPlanDto> TourPlans { get; set; }
        public string CategoryId { get; set; }
        public string DestinationId { get; set; }
        public decimal? PriceUSD { get; set; }
        public decimal? PriceEUR { get; set; }
        public decimal? PriceTRY { get; set; }
        public List<UpdateTourDateDto> AvailableDates { get; set; }
    }
    public class UpdateTourDateDto
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Capacity { get; set; }
        public bool IsActive { get; set; } = true;
        public int EnrolledCount { get; set; }
    }
}