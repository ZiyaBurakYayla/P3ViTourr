namespace P3ViTourr.Dtos.DestinationDto
{
    public class CreateDestinationDto
    {
        public Dictionary<string, string> City { get; set; }
        public Dictionary<string, string> Country { get; set; }
        public string MapLocationImageUrl { get; set; }
    }
}
