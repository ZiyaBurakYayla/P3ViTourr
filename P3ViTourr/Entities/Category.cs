using System.Collections.Generic;

namespace P3ViTourr.Entities
{
    public class Category : BaseEntity
    {
        public Dictionary<string, string> CategoryName { get; set; }
        public Category()
        {
            CategoryName = new Dictionary<string, string>();
        }
    }
}