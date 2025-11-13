using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
namespace NHPCComplaintSystem.Models{
    public class AdminRequest{
        [BsonId][BsonRepresentation(BsonType.ObjectId)] public string Id{get;set;} = string.Empty;
        public string UserId{get;set;} = string.Empty;
        public string RequestedDepartment{get;set;} = string.Empty;
        public bool IsApproved{get;set;} = false;
    }
}