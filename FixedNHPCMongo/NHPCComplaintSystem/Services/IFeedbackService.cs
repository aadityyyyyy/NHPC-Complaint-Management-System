using NHPCComplaintSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NHPCComplaintSystem.Services
{
    public interface IFeedbackService
    {
        Task<Feedback> Create(Feedback feedback);
        Task<Feedback?> GetById(string id);
        Task<List<Feedback>> GetByComplaintId(string complaintId);
        Task<List<Feedback>> GetAll();
        Task<bool> Delete(string id);
    }
}
