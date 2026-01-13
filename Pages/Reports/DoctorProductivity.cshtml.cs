using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using HCAMiniEHR.Data;
using HCAMiniEHR.DTOs;

namespace HCAMiniEHR.Pages.Reports
{
    public class DoctorProductivityModel : PageModel
    {
        private readonly HCAMiniEHRDbContext _context;

        public DoctorProductivityModel(HCAMiniEHRDbContext context)
        {
            _context = context;
        }

        public List<DoctorProductivityDTO> Report { get; set; } = new();

        public async Task OnGetAsync()
        {
            Report = await _context.Doctors
                .GroupJoin(
                    _context.Appointments,
                    d => d.DoctorId,
                    a => a.DoctorId,
                    (d, appointments) => new DoctorProductivityDTO
                    {
                        DoctorName = d.FullName,
                        TotalAppointments = appointments.Count()
                    }
                )
                .OrderByDescending(d => d.TotalAppointments)
                .ToListAsync();
        }

    }
}
