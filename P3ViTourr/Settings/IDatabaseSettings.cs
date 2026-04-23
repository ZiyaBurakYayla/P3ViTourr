namespace P3ViTourr.Settings
{
    public interface IDatabaseSettings
    {
        string ConnectionString { get; set; }
        string DatabaseName { get; set; }
        string TourCollectionName { get; set; }
        string CategoryCollectionName { get; set; }
        string ReviewCollectionName { get; set; }
        string BookingCollectionName { get; set; }
        string DestinationCollectionName { get; set; }
    }
}