using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NHPCComplaintSystem.Services;
using NHPCComplaintSystem.ViewModels;
using System.Threading.Tasks;
using System.Collections.Generic;
using NHPCComplaintSystem.Models;

namespace NHPCComplaintSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly IComplaintService _complaintService;
        private readonly ITechnicianService _technicianService;

        public AdminController(IComplaintService complaintService, ITechnicianService technicianService)
        {
            _complaintService = complaintService;
            _technicianService = technicianService;
        }

        public async Task<IActionResult> Dashboard(string? department = "Electrical")
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin") return RedirectToAction("Login", "Account");

            var departments = new[] { "Electrical", "Civil", "HR", "Finance" };
            ViewBag.Departments = departments;
            ViewBag.SelectedDepartment = department ?? "Electrical";

            var complaints = await _complaintService.GetByDepartment(department ?? "Electrical");
            var techs = await _technicianService.GetByDepartment(department ?? "Electrical");

            var techList = new List<SelectListItem>
            {
                new SelectListItem { Value = "", Text = "-- Select Technician --" }
            };
            if (techs != null && techs.Count > 0)
                techList.AddRange(techs.ConvertAll(t => new SelectListItem { Value = t.Id, Text = t.Name }));

            ViewBag.Technicians = techList;

            return View(complaints);
        }

        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Dashboard");

            var complaint = await _complaintService.GetById(id);
            if (complaint == null) return RedirectToAction("Dashboard");

            var technician = string.IsNullOrEmpty(complaint.AssignedTechnicianId)
                ? null
                : await _technicianService.GetById(complaint.AssignedTechnicianId);

            ViewBag.Technician = technician;
            return View(complaint);
        }

        [HttpPost]
public async Task<IActionResult> AssignTechnician(string complaintId, string technicianId, string department)
{
    if (string.IsNullOrEmpty(complaintId) || string.IsNullOrEmpty(technicianId))
    {
        TempData["Error"] = "Please select a technician before assigning.";
        return RedirectToAction("Dashboard", new { department });
    }

    // ✅ Update complaint and technician
    await _complaintService.AssignTechnician(complaintId, technicianId);
    await _technicianService.UpdateAvailability(technicianId, false);

    // ✅ Fetch updated complaint and technician
    var complaint = await _complaintService.GetById(complaintId);
    var technician = await _technicianService.GetById(technicianId);

    if (complaint != null && technician != null)
    {
        var viewModel = new PrintAssignmentViewModel
        {
            Complaint = complaint,
            Technician = technician
        };
        return View("PrintAssignment", viewModel);
    }

    TempData["Error"] = "Assignment failed.";
    return RedirectToAction("Dashboard", new { department });
}

    }
}
