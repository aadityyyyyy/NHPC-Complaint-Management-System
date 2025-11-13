using MongoDB.Driver;
using NHPCComplaintSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NHPCComplaintSystem.Services
{
    public class ComplaintService : IComplaintService
    {
        private readonly IMongoCollection<Complaint> _complaints;

        public ComplaintService(IMongoDatabase database)
        {
            _complaints = database.GetCollection<Complaint>("Complaints");
        }

        public async Task<Complaint> Create(Complaint complaint)
        {
            await _complaints.InsertOneAsync(complaint);
            return complaint;
        }

        public async Task<Complaint?> GetById(string id)
        {
            return await _complaints.Find(c => c.Id == id).FirstOrDefaultAsync();
        }

        public async Task<List<Complaint>> GetByUserId(string userId)
        {
            return await _complaints.Find(c => c.UserId == userId).ToListAsync();
        }

        public async Task<List<Complaint>> GetByDepartment(string department)
        {
            return await _complaints.Find(c => c.Department == department).ToListAsync();
        }

        public async Task<bool> UpdateStatus(string complaintId, string status)
        {
            var filter = Builders<Complaint>.Filter.Eq(c => c.Id, complaintId);
            var update = Builders<Complaint>.Update.Set(c => c.Status, status);
            var result = await _complaints.UpdateOneAsync(filter, update);
            return result.ModifiedCount > 0;
        }

        public async Task<bool> UpdateStatus(string complaintId, string status, string updatedBy)
        {
            var filter = Builders<Complaint>.Filter.Eq(c => c.Id, complaintId);
            var update = Builders<Complaint>.Update.Set(c => c.Status, status);
            var result = await _complaints.UpdateOneAsync(filter, update);
            return result.ModifiedCount > 0;
        }

        public async Task<bool> Update(Complaint complaint)
        {
            var result = await _complaints.ReplaceOneAsync(c => c.Id == complaint.Id, complaint);
            return result.ModifiedCount > 0;
        }

        public async Task<bool> Delete(string id)
        {
            var result = await _complaints.DeleteOneAsync(c => c.Id == id);
            return result.DeletedCount > 0;
        }

        public async Task<List<Complaint>> GetAll()
        {
            return await _complaints.Find(_ => true).ToListAsync();
        }

        // ✅ Assign technician
        public async Task<bool> AssignTechnician(string complaintId, string technicianId)
        {
            var filter = Builders<Complaint>.Filter.Eq(c => c.Id, complaintId);
            var update = Builders<Complaint>.Update
                .Set(c => c.Status, "In Progress")
                .Set(c => c.AssignedTechnicianId, technicianId);

            var result = await _complaints.UpdateOneAsync(filter, update);
            return result.ModifiedCount > 0;
        }
    }
}
