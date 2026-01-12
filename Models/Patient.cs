using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace HCAMiniEHR.Models
{
    public class Patient
    {
        public int PatientId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Gender { get; set; }

        
        public DateOnly? DateOfBirth { get; set; }

        public string? Phone {  get; set; }

        public string? Email { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<Appointment> Appointments {  get; set; } = new List<Appointment>();

    }
}
