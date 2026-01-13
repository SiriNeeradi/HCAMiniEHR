using HCAMiniEHR.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HCAMiniEHR.Pages.LabOrders
{
    public class EditModel : PageModel
    {
        private readonly HCAMiniEHRDbContext _context;

        public EditModel(HCAMiniEHRDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public LabOrder LabOrder { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            LabOrder = await _context.LabOrders.FindAsync(id);
            if (LabOrder == null) return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _context.Database.ExecuteSqlRawAsync(
                @"EXEC Healthcare.UpdateLabOrderStatus
                @LabOrderId = {0},
                @Status = {1}",
                LabOrder.LabOrderId,
                LabOrder.Status
            );

            return RedirectToPage("Index");
        }
    }

}
