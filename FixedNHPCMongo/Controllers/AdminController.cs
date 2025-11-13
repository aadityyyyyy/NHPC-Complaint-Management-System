using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NHPCComplaintSystem.Services;
namespace NHPCComplaintSystem.Controllers{
    public class AdminController : Controller{
        private readonly IComplaintService _complaintService;
        private readonly ITechnicianService _technicianService;
        public AdminController(IComplaintService c, ITechnicianService t){ _complaintService=c; _technicianService=t;}
        public async Task<IActionResult> Dashboard(string? department=null){
            var role = HttpContext.Session.GetString("Role");
            if(role!= "Admin") return RedirectToAction("Login","Account");
            var complaints = string.IsNullOrEmpty(department)? new System.Collections.Generic.List<NHPCComplaintSystem.Models.Complaint>() : await _complaintService.GetByDepartment(department);
            var techs = await _technicianService.GetByDepartment(department ?? "Electrical");
            ViewBag.Technicians = new SelectList(techs,"Id","Name");
            ViewBag.Department = department;
            return View(complaints);
        }
        [HttpPost] public async Task<IActionResult> AssignTechnician(string complaintId,string technicianId){
            await _complaintService.UpdateStatus(complaintId,"Assigned",technicianId);
            await _technicianService.UpdateAvailability(technicianId,false);
            TempData["Success"]="Assigned";
            return RedirectToAction("Dashboard", new { department = Request.Form["department"] });
        }
        [HttpPost] public async Task<IActionResult> UpdateStatus(string complaintId,string status){
            await _complaintService.UpdateStatus(complaintId,status);
            TempData["Success"]="Updated";
            return RedirectToAction("Dashboard", new { department = Request.Form["department"] });
        }
    }
}