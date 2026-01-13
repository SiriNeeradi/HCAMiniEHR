using HCAMiniEHR.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

public class LabOrder
{
    public int LabOrderId { get; set; }
    
    [Required]
    public int AppointmentId { get; set; }
    
    public string TestName { get; set; } = string.Empty;

    
    public string Status { get; set; } = "Pending";

    public DateTime OrderedAt { get; set; } = DateTime.Now;

    public Appointment Appointment { get; set; } = null!;
}
