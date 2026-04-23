namespace P3ViTourr.Dtos.DestinationDto
{
    public class GetByIdDestinationDto
    {
        public string Id { get; set; }
        public Dictionary<string, string> City { get; set; }
        public Dictionary<string, string> Country { get; set; }
        public string MapLocationImageUrl { get; set; }
    }
}
