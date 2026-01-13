using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace HCAMiniEHR.Models
{
    public class AppointmentInputModel
    {
        [Required(ErrorMessage = "Patient is required")]
        public int PatientId { get; set; }

        [Required(ErrorMessage = "Doctor is required")]
        public int DoctorId { get; set; }

        [Required(ErrorMessage = "Date is required")]
        [DataType(DataType.Date)]
        public DateTime AppointmentDate { get; set; }

        [Required(ErrorMessage = "Reason is required")]
        [RegularExpression(@"^[a-zA-Z\s]+$",
            ErrorMessage = "Reason must contain letters only")]
        [MinLength(3, ErrorMessage = "Reason must be at least 3 characters")]
        public string Reason { get; set; } = string.Empty;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var today = DateTime.Today;
            var maxDate = today.AddMonths(5);

            if (AppointmentDate.Date < today)
            {
                yield return new ValidationResult(
                    "Appointment date cannot be in the past",
                    new[] { nameof(AppointmentDate) });
            }

            if (AppointmentDate.Date > maxDate)
            {
                yield return new ValidationResult(
                    "Appointment date cannot be more than 5 months from today",
                    new[] { nameof(AppointmentDate) });
            }
        }
    }
}
