using HCAMiniEHR.Data;
using HCAMiniEHR.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HCAMiniEHR.Pages.Appointments
{
    public class CreateModel : PageModel
    {
        private readonly HCAMiniEHRDbContext _context;

        public CreateModel(HCAMiniEHRDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public AppointmentInputModel Input { get; set; } = new();

        public Patient? SelectedPatient { get; set; }

        public List<SelectListItem> Patients { get; set; } = new();
        public List<SelectListItem> Doctors { get; set; } = new();

        // ================= GET =================
        public async Task<IActionResult> OnGetAsync(int? patientId)
        {
            LoadDoctors();
            LoadPatients();

            Input.AppointmentDate = DateTime.Today;

            if (patientId.HasValue)
            {
                SelectedPatient = await _context.Patients.FindAsync(patientId);
                if (SelectedPatient == null) return NotFound();

                Input.PatientId = patientId.Value;
            }

            return Page();
        }

        // ================= POST =================
        public async Task<IActionResult> OnPostAsync()
        {
            LoadDoctors();
            LoadPatients();

            if (!ModelState.IsValid)
                return Page();

            Input.Reason = Input.Reason.Trim().ToLower();

            bool alreadyExists = await _context.Appointments.AnyAsync(a =>
                a.PatientId == Input.PatientId &&
                a.DoctorId == Input.DoctorId &&
                a.AppointmentDate.Date == Input.AppointmentDate.Date &&
                a.Reason.ToLower() == Input.Reason
            );

            if (alreadyExists)
            {
                ModelState.AddModelError(string.Empty,
                    "Appointment already scheduled.");
                return Page();
            }

            await _context.Database.ExecuteSqlRawAsync(
                @"EXEC Healthcare.CreateAppointment
                  @PatientId = {0},
                  @DoctorId = {1},
                  @AppointmentDate = {2},
                  @Reason = {3}",
                Input.PatientId,
                Input.DoctorId,
                Input.AppointmentDate,
                Input.Reason
            );

            TempData["Success"] = "Appointment created successfully.";

            return RedirectToPage("/Appointments/Index",
                new { patientId = Input.PatientId });
        }

        private void LoadDoctors()
        {
            Doctors = _context.Doctors
                .Where(d => d.IsActive)
                .Select(d => new SelectListItem
                {
                    Value = d.DoctorId.ToString(),
                    Text = d.FullName
                })
                .ToList();
        }

        private void LoadPatients()
        {
            Patients = _context.Patients
                .Select(p => new SelectListItem
                {
                    Value = p.PatientId.ToString(),
                    Text = p.FullName
                })
                .ToList();
        }
    }
}
