using MongoDB.Driver;
using NHPCComplaintSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using MongoDB.Bson;
namespace NHPCComplaintSystem.Services{
    public class TechnicianService : ITechnicianService{
        private readonly IMongoCollection<Technician> _techs;
        public TechnicianService(IMongoDatabase db){
            _techs = db.GetCollection<Technician>("Technicians");
        }
        public async Task<Technician> Create(Technician tech){ await _techs.InsertOneAsync(tech); return tech;}
        public async Task<Technician?> GetById(string id){ return await _techs.Find(t=>t.Id==id).FirstOrDefaultAsync();}
       public async Task<List<Technician>> GetByDepartment(string department)
{
    // Makes the search case-insensitive (matches "Electrical" and "electrical")
    var filter = Builders<Technician>.Filter.Regex("Department", new BsonRegularExpression($"^{department}$", "i"));
    return await _techs.Find(filter).ToListAsync();
}
        public async Task<bool> UpdateAvailability(string id, bool available){ var res= await _techs.UpdateOneAsync(t=>t.Id==id, Builders<Technician>.Update.Set(t=>t.IsAvailable, available)); return res.ModifiedCount>0;}
        public async Task<bool> Delete(string id){ var res= await _techs.DeleteOneAsync(t=>t.Id==id); return res.DeletedCount>0;}
    }
}