using HCAMiniEHR.Data;
using HCAMiniEHR.Models.InputModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HCAMiniEHR.Pages.LabOrders
{
    public class CreateModel : PageModel
    {
        private readonly HCAMiniEHRDbContext _context;

        public CreateModel(HCAMiniEHRDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public LabOrderInputModel Input { get; set; } = new();

        public SelectList AppointmentList { get; set; } = null!;

        // ================= GET =================
        public async Task<IActionResult> OnGetAsync()
        {
            await LoadAppointmentsAsync();
            return Page();
        }

        // ================= POST =================
        public async Task<IActionResult> OnPostAsync()
        {
            await LoadAppointmentsAsync();

            if (!ModelState.IsValid)
                return Page();

            try
            {
                await _context.Database.ExecuteSqlRawAsync(
                    @"EXEC Healthcare.CreateLabOrder 
                        @AppointmentId = {0},
                        @TestName = {1}",
                    Input.AppointmentId,
                    Input.TestName.ToLower()
                );

                TempData["Success"] = "Lab order created successfully.";
                return RedirectToPage("Index");
            }
            catch (DbUpdateException ex)
            {
                ModelState.AddModelError(string.Empty, ex.InnerException?.Message ?? ex.Message);
                return Page();
            }


        }

        private async Task LoadAppointmentsAsync()
        {
            var appointments = await _context.Appointments
                .Include(a => a.Patient)
                .Select(a => new
                {
                    a.AppointmentId,
                    Display = $"#{a.AppointmentId} - {a.Patient.FullName}"
                })
                .ToListAsync();

            AppointmentList = new SelectList(appointments, "AppointmentId", "Display");
        }
    }
}
