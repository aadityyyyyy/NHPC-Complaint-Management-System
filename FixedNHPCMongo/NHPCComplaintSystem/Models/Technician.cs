using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace NHPCComplaintSystem.Models
{
    public class Technician
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;
    }
}
