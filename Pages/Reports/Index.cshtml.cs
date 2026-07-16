using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SafetyManagementSystem.Data;
using SafetyManagementSystem.Models;
using SafetyManagementSystem.Services;

namespace SafetyManagementSystem.Pages.Reports
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;

        public IndexModel(AppDbContext db)
        {
            _db = db;
        }

        public IList<HazardReport> Reports { get; private set; } = new List<HazardReport>();
        public string? StatusMessage { get; private set; }

        public async Task OnGetAsync()
        {
            Reports = await _db.HazardReports.OrderByDescending(r => r.DateOfReport).ThenByDescending(r => r.Id).ToListAsync();
        }

        public async Task<IActionResult> OnGetExportAsync()
        {
            var reports = await _db.HazardReports.OrderByDescending(r => r.DateOfReport).ThenByDescending(r => r.Id).ToListAsync();
            var bytes = CsvExportService.BuildHazardReportsCsv(reports);
            return File(bytes, "text/csv", "pawan-hans-reports.csv");
        }
    }
}
