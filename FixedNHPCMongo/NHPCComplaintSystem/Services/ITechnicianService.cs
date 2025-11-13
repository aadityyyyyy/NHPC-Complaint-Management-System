using NHPCComplaintSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace NHPCComplaintSystem.Services{
    public interface ITechnicianService{
        Task<Technician> Create(Technician tech);
        Task<Technician?> GetById(string id);
        Task<List<Technician>> GetByDepartment(string department);
        Task<bool> UpdateAvailability(string id, bool available);
        Task<bool> Delete(string id);
    }
}