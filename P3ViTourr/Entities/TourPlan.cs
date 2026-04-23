using System.Collections.Generic;

namespace P3ViTourr.Entities
{
    public class TourPlan
    {
        public int DayNumber { get; set; } 

        public Dictionary<string, string> Title { get; set; }
        public Dictionary<string, string> Description { get; set; }

        public TourPlan()
        {
            Title = new Dictionary<string, string>();
            Description = new Dictionary<string, string>();
        }
    }
}