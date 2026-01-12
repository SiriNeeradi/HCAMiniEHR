using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using HCAMiniEHR.Services;

namespace HCAMiniEHR.Pages.Appointments
{
    public class CreateModel : PageModel
    {
        private readonly AppointmentService _appointmentService;

        public CreateModel(AppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [BindProperty]
        public int PatientId { get; set; }

        [BindProperty]
        public int DoctorId { get; set; }

        [BindProperty]
        public DateTime AppointmentDate { get; set; }

        [BindProperty]
        public string Reason { get; set; } = string.Empty;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            await _appointmentService.CreateAppointmentAsync(
                PatientId,
                DoctorId,
                AppointmentDate,
                Reason
            );

            return RedirectToPage("Index");
        }
    }
}
