using NHPCComplaintSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NHPCComplaintSystem.Services
{
    public interface IComplaintService
    {
        Task<Complaint> Create(Complaint complaint);
        Task<Complaint?> GetById(string id);
        Task<List<Complaint>> GetByUserId(string userId);
        Task<List<Complaint>> GetByDepartment(string department);
        Task<List<Complaint>> GetAll();
        Task<bool> UpdateStatus(string complaintId, string status);
        Task<bool> UpdateStatus(string complaintId, string status, string updatedBy);
        Task<bool> Update(Complaint complaint);
        Task<bool> Delete(string id);

        // ✅ Add AssignTechnician
        Task<bool> AssignTechnician(string complaintId, string technicianId);
    }
}
