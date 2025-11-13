using NHPCComplaintSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace NHPCComplaintSystem.Services{
    public interface IAdminRequestService{
        Task<AdminRequest> Create(AdminRequest req);
        Task<List<AdminRequest>> GetPending();
        Task<bool> Approve(string requestId, string userId);
        Task<bool> Delete(string id);
    }
}