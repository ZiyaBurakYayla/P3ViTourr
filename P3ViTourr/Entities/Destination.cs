using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Collections.Generic;

namespace P3ViTourr.Entities
{
    public class Destination
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public Dictionary<string, string> City { get; set; }
        public Dictionary<string, string> Country { get; set; }
        public string MapLocationImageUrl { get; set; }
    }
}