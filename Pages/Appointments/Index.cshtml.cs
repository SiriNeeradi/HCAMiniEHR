using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using HCAMiniEHR.Data;
using HCAMiniEHR.Models;

namespace HCAMiniEHR.Pages.Appointments
{
    public class IndexModel : PageModel
    {
        private readonly HCAMiniEHRDbContext _context;

        public IndexModel(HCAMiniEHRDbContext context)
        {
            _context = context;
        }

        public Patient? Patient { get; set; }
        public IList<Appointment> Appointments { get; set; } = new List<Appointment>();

        public async Task<IActionResult> OnGetAsync(int patientId)
        {
            Patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.PatientId == patientId);

            if (Patient == null)
                return NotFound();

            Appointments = await _context.Appointments
                .Where(a => a.PatientId == patientId)
                .Include(a => a.Doctor)
                .OrderBy(a => a.AppointmentDate)
                .ToListAsync();

            return Page();
        }
    }
}
