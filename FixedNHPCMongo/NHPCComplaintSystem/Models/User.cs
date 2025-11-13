using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace NHPCComplaintSystem.Models
{
    public enum UserRole
    {
        User,
        Admin,
        SuperAdmin
    }

    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.User;
        public bool IsApproved { get; set; } = false; // Only admins require approval
    }
}
