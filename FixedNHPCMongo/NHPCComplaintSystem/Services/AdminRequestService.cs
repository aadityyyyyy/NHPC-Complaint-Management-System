using MongoDB.Driver;
using NHPCComplaintSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace NHPCComplaintSystem.Services{
    public class AdminRequestService : IAdminRequestService{
        private readonly IMongoCollection<AdminRequest> _requests;
        private readonly IUserService _userService;
        public AdminRequestService(IMongoDatabase db, IUserService userService){
            _requests = db.GetCollection<AdminRequest>("AdminRequests");
            _userService = userService;
        }
        public async Task<AdminRequest> Create(AdminRequest req){ await _requests.InsertOneAsync(req); return req;}
        public async Task<List<AdminRequest>> GetPending() => await _requests.Find(r=>!r.IsApproved).ToListAsync();
        public async Task<bool> Approve(string requestId, string userId){
            var req = await _requests.Find(r=>r.Id==requestId).FirstOrDefaultAsync();
            if(req==null) return false;
            await _requests.UpdateOneAsync(r=>r.Id==requestId, Builders<AdminRequest>.Update.Set(r=>r.IsApproved, true));
            var user = await _userService.GetById(userId);
            if(user!=null){ user.Role = Models.UserRole.Admin; await _userService.Update(user); }
            return true;
        }
        public async Task<bool> Delete(string id){ var res= await _requests.DeleteOneAsync(r=>r.Id==id); return res.DeletedCount>0;}
    }
}