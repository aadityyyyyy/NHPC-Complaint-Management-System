using NHPCComplaintSystem.Models;
using NHPCComplaintSystem.Services;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;


namespace NHPCComplaintSystem.Controllers
{
    public class SuperAdminController : Controller
    {
        private readonly IUserService _userService;
        private readonly IComplaintService _complaintService;

        public SuperAdminController(IUserService userService, IComplaintService complaintService)
        {
            _userService = userService;
            _complaintService = complaintService;
        }

        // ✅ GET: Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var users = await _userService.GetAll();
            var complaints = await _complaintService.GetAll();

            ViewBag.TotalUsers = users.Count(u => u.Role == UserRole.User);
            ViewBag.TotalAdmins = users.Count(u => u.Role == UserRole.Admin);
            ViewBag.TotalComplaints = complaints.Count;
            ViewBag.PendingAdmins = users.Where(u => u.Role == UserRole.Admin && !u.IsApproved).ToList();

            return View();
        }

        // ✅ POST: Approve Admin
        [HttpPost]
        public async Task<IActionResult> ApproveAdmin(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                TempData["Error"] = "Invalid admin ID.";
                return RedirectToAction("Dashboard");
            }

            var admin = await _userService.GetById(id);
            if (admin == null)
            {
                TempData["Error"] = "Admin not found.";
                return RedirectToAction("Dashboard");
            }

            // ✅ Approve and update the admin
            admin.IsApproved = true;
            bool result = await _userService.Update(admin);

            if (result)
                TempData["Success"] = $"✅ {admin.Username} has been approved successfully!";
            else
                TempData["Error"] = "❌ Error approving admin.";

            return RedirectToAction("Dashboard");
        }
    }
}
