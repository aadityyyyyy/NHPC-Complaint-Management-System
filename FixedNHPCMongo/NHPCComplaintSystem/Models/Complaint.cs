using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
namespace NHPCComplaintSystem.Models{
    public class Complaint{
        [BsonId][BsonRepresentation(BsonType.ObjectId)] public string Id{get;set;} = string.Empty;
        public string Title{get;set;} = string.Empty;
        public string Description{get;set;} = string.Empty;
        public string Status{get;set;} = "Pending";
        public string UserId{get;set;} = string.Empty;
        public string Department{get;set;} = string.Empty;
        public string? AssignedTechnicianId{get;set;}
        public DateTime CreatedAt{get;set;} = DateTime.UtcNow;
        public DateTime? UpdatedAt{get;set;}
    }
}