using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NHPCComplaintSystem.Models;
using NHPCComplaintSystem.Services;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace NHPCComplaintSystem.Controllers
{
    public class UserController : Controller
    {
        private readonly IComplaintService _complaintService;
        private readonly IFeedbackService _feedbackService;

        public UserController(IComplaintService complaintService, IFeedbackService feedbackService)
        {
            _complaintService = complaintService;
            _feedbackService = feedbackService;
        }

        // Dashboard: shows all complaints of the user, optionally filtered by department
        public async Task<IActionResult> Dashboard(string? department = "All")
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            // List of departments
            var departments = new List<string> { "Electrical", "Civil", "HR", "Finance" };
            ViewBag.Departments = departments;
            ViewBag.SelectedDepartment = department ?? "All";

            // Fetch complaints
            var allComplaints = await _complaintService.GetByUserId(userId);
            List<Complaint> complaints;
            if (string.IsNullOrEmpty(department) || department == "All")
                complaints = allComplaints;
            else
                complaints = allComplaints.Where(c => c.Department == department).ToList();

            return View(complaints);
        }

        [HttpGet]
public async Task<IActionResult> Details(string id)
{
    if (string.IsNullOrEmpty(id))
        return BadRequest("Invalid complaint ID.");

    var complaint = await _complaintService.GetById(id);
    if (complaint == null)
        return NotFound();

    // Optional: make sure only the complaint’s owner can see it
    var userId = HttpContext.Session.GetString("UserId");
    if (complaint.UserId != userId)
        return Unauthorized();

    return View(complaint);
}


        // GET: Create new complaint
        [HttpGet]
        public IActionResult CreateComplaint()
        {
            // Provide department options for dropdown
            var departments = new List<string> { "Electrical", "Civil", "HR", "Finance" };
            ViewBag.Departments = new SelectList(departments);
            return View();
        }

        // POST: Create new complaint
        [HttpPost]
        public async Task<IActionResult> CreateComplaint(string title, string description, string department)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(description) || string.IsNullOrEmpty(department))
            {
                TempData["Error"] = "All fields are required";
                return RedirectToAction("CreateComplaint");
            }

            var complaint = new Complaint
            {
                Title = title,
                Description = description,
                Department = department,
                Status = "Pending",
                UserId = userId
            };

            await _complaintService.Create(complaint);

            TempData["Success"] = "Complaint submitted successfully!";
            return RedirectToAction("Dashboard", new { department = department });
        }

        // GET: Submit feedback
        [HttpGet]
        public async Task<IActionResult> Feedback(string complaintId)
        {
            var complaint = await _complaintService.GetById(complaintId);
            if (complaint == null || complaint.UserId != HttpContext.Session.GetString("UserId") || complaint.Status != "Completed")
            {
                TempData["Error"] = "Cannot submit feedback for this complaint";
                return RedirectToAction("Dashboard");
            }

            return View(complaint);
        }

        // POST: Submit feedback
        [HttpPost]
        public async Task<IActionResult> Feedback(string complaintId, string feedbackText)
        {
            var complaint = await _complaintService.GetById(complaintId);
            if (complaint == null || complaint.UserId != HttpContext.Session.GetString("UserId") || complaint.Status != "Completed")
            {
                TempData["Error"] = "Cannot submit feedback for this complaint";
                return RedirectToAction("Dashboard");
            }

            var feedback = new Feedback
            {
                ComplaintId = complaintId,
                UserId = complaint.UserId,
                Message = feedbackText
            };

            await _feedbackService.Create(feedback);

            TempData["Success"] = "Feedback submitted successfully!";
            return RedirectToAction("Dashboard");
        }
    }
}
