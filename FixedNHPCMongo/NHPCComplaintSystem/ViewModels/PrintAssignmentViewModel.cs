namespace NHPCComplaintSystem.ViewModels
{
    public class PrintAssignmentViewModel
    {
        public NHPCComplaintSystem.Models.Complaint Complaint { get; set; } = new();
        public NHPCComplaintSystem.Models.Technician Technician { get; set; } = new();
    }
}
