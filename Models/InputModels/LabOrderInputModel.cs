using System.ComponentModel.DataAnnotations;

namespace HCAMiniEHR.Models.InputModels
{
    public class LabOrderInputModel
    {
        [Required(ErrorMessage = "Appointment is required")]
        public int AppointmentId { get; set; }

        [Required(ErrorMessage = "Test name is required")]
        [RegularExpression(@"^[a-zA-Z\s\-]+$",
            ErrorMessage = "Test name must contain letters only")]
        [MinLength(3, ErrorMessage = "Test name must be at least 3 characters")]
        public string TestName { get; set; } = string.Empty;
    }
}
