using NHPCComplaintSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace NHPCComplaintSystem.Services{
    public interface IUserService{
        Task<User?> GetByUsername(string username);
        Task<User?> GetById(string id);
        Task<User?> GetByEmail(string email);
        Task<User> Create(User user, string password);
        Task<List<User>> GetAll();
        Task<bool> Update(User user);
        Task<bool> Delete(string id);
        Task<User?> Authenticate(string email, string password);
    }
}