using HCAMiniEHR.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HCAMiniEHR.Pages.Appointments
{
    public class IndexModel : PageModel
    {
        private readonly HCAMiniEHRDbContext _context;

        public IndexModel(HCAMiniEHRDbContext context)
        {
            _context = context;
        }

        public List<AppointmentVM> Appointments { get; set; } = new();

        public string? PatientName { get; set; }
        public int? PatientId { get; set; }

        public async Task OnGetAsync(int? patientId, string? type)
        {
            PatientId = patientId;

            var query = _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .AsQueryable();

            // ===============================
            // CASE 1: Patient-specific view
            // ===============================
            if (patientId.HasValue)
            {
                query = query.Where(a => a.PatientId == patientId.Value);

                PatientName = await _context.Patients
                    .Where(p => p.PatientId == patientId)
                    .Select(p => p.FullName)
                    .FirstOrDefaultAsync();

                // ⚠️ DO NOT apply past/scheduled filter here
            }
            else
            {
                // ===============================
                // CASE 2: Global appointments view
                // ===============================
                var today = DateTime.Today;

                if (type == "past")
                {
                    query = query.Where(a => a.AppointmentDate < today);
                }
                else
                {
                    // Default → Scheduled (today + future)
                    query = query.Where(a => a.AppointmentDate >= today);
                }
            }

            Appointments = await query
                .OrderBy(a => a.AppointmentDate)
                .Select(a => new AppointmentVM
                {
                    AppointmentId = a.AppointmentId,
                    AppointmentDate = a.AppointmentDate,
                    DoctorName = a.Doctor.FullName,
                    PatientName = a.Patient.FullName,
                    PatientId = a.PatientId,
                    Reason = a.Reason,
                    Status = a.Status
                })
                .ToListAsync();
        }



        public class AppointmentVM
        {
            public int AppointmentId { get; set; }
            public DateTime AppointmentDate { get; set; }
            public string DoctorName { get; set; } = "";
            public string PatientName { get; set; } = "";
            public int PatientId { get; set; }
            public string Reason { get; set; } = "";
            public string Status { get; set; } = "";
        }
    }
}
