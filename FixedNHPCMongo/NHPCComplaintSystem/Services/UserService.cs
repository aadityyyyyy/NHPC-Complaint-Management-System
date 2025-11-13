using MongoDB.Driver;
using NHPCComplaintSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using BCrypt.Net;

namespace NHPCComplaintSystem.Services
{
    public class UserService : IUserService
    {
        private readonly IMongoCollection<User> _users;

        public UserService(IMongoDatabase db)
        {
            _users = db.GetCollection<User>("Users");
        }

        public async Task<User> Create(User user, string password)
        {
            user.Password = BCrypt.Net.BCrypt.HashPassword(password);
            await _users.InsertOneAsync(user);
            return user;
        }

        public async Task<User?> GetByUsername(string username)
        {
            return await _users.Find(u => u.Username == username).FirstOrDefaultAsync();
        }

        public async Task<User?> GetById(string id)
        {
            return await _users.Find(u => u.Id == id).FirstOrDefaultAsync();
        }

        public async Task<User?> GetByEmail(string email)
        {
            return await _users.Find(u => u.Email == email).FirstOrDefaultAsync();
        }

        public async Task<List<User>> GetAll() => await _users.Find(_ => true).ToListAsync();

       public async Task<bool> Update(User user)
{
    if (string.IsNullOrEmpty(user.Id)) return false;

    var filter = Builders<User>.Filter.Eq(u => u.Id, user.Id); // Match by string ID
    var update = Builders<User>.Update
        .Set(u => u.IsApproved, user.IsApproved); // Only update approval

    var result = await _users.UpdateOneAsync(filter, update);
    return result.ModifiedCount > 0;
}


        public async Task<bool> Delete(string id)
        {
            var res = await _users.DeleteOneAsync(u => u.Id == id);
            return res.DeletedCount > 0;
        }

        public async Task<User?> Authenticate(string email, string password)
        {
            var user = await GetByEmail(email);
            if (user == null) return null;
            return BCrypt.Net.BCrypt.Verify(password, user.Password) ? user : null;
        }
    }
}
