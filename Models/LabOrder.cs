using System;
using System.ComponentModel.DataAnnotations;

namespace HCAMiniEHR.Models
{
    public class LabOrder
    {
        [Key]
        public int LabOrderId { get; set; }

        [Required]
        public int AppointmentId { get; set; }

        [Required]
        [StringLength(100)]
        public string TestName { get; set; } = string.Empty;

        [StringLength(50)]
        public string Status { get; set; } = "Pending";

        public DateTime OrderedAt { get; set; } = DateTime.Now;

        // Navigation Property
        public Appointment Appointment { get; set; } = null!;
    }
}
