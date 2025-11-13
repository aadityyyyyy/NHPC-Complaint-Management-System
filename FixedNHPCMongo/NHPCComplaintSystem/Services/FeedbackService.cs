using NHPCComplaintSystem.Models;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NHPCComplaintSystem.Services
{
    public class FeedbackService : IFeedbackService
    {
        private readonly IMongoCollection<Feedback> _feedbackCollection;

        public FeedbackService(IMongoDatabase database)
        {
            _feedbackCollection = database.GetCollection<Feedback>("Feedbacks");
        }

        public async Task<Feedback> Create(Feedback feedback)
        {
            await _feedbackCollection.InsertOneAsync(feedback);
            return feedback;
        }

        public async Task<Feedback?> GetById(string id)
        {
            return await _feedbackCollection.Find(f => f.Id == id).FirstOrDefaultAsync();
        }

        public async Task<List<Feedback>> GetByComplaintId(string complaintId)
        {
            return await _feedbackCollection.Find(f => f.ComplaintId == complaintId).ToListAsync();
        }

        public async Task<List<Feedback>> GetAll()
        {
            return await _feedbackCollection.Find(_ => true).ToListAsync();
        }

        public async Task<bool> Delete(string id)
        {
            var result = await _feedbackCollection.DeleteOneAsync(f => f.Id == id);
            return result.DeletedCount > 0;
        }
    }
}
