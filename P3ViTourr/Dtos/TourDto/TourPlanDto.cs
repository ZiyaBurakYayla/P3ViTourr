using System.Collections.Generic;

namespace P3ViTourr.Dtos.TourDtos
{
    public class TourPlanDto
    {
        public int DayNumber { get; set; }
        public Dictionary<string, string> Title { get; set; }
        public Dictionary<string, string> Description { get; set; }
    }
}