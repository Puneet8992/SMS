using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SafetyManagementSystem.Data;
using SafetyManagementSystem.Models;

namespace SafetyManagementSystem.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public IndexModel(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        [BindProperty]
        public HazardReport Report { get; set; } = new HazardReport();

        public SelectList? SeverityOptions { get; set; }
        public SelectList? HelipadOptions { get; set; }
        public SelectList? ReportTypeOptions { get; set; }
        public string? StatusMessage { get; private set; }
        public SelectList? LocationOptions { get; set; }
        public SelectList? BaseOptions { get; set; }
        public SelectList? AircraftTypeOptions { get; set; }
        public SelectList? RegistrationOptions { get; set; }
        public SelectList? HazardTypeOptions { get; set; }
        public SelectList? HazardTitleOptions { get; set; }
        public SelectList? PhaseOfFlightOptions { get; set; }
        public SelectList? StatusOptions { get; set; }

        public void OnGet()
        {
            PopulateSelectLists();
            GenerateRegistration();
            if (Report.DateOfReport == default)
            {
                Report.DateOfReport = DateTime.Today;
            }
        }

        private void GenerateRegistration()
        {
            Report.Registration = GenerateNextRegistrationNumber();
        }

        private string GenerateNextRegistrationNumber()
        {
            var lastReport = _db.HazardReports.OrderByDescending(r => r.Id).FirstOrDefault();
            int nextNumber = 1;

            if (lastReport != null && !string.IsNullOrEmpty(lastReport.Registration))
            {
                if (lastReport.Registration.StartsWith("REG-"))
                {
                    string numberPart = lastReport.Registration.Substring(4);
                    if (int.TryParse(numberPart, out int lastNumber))
                    {
                        nextNumber = lastNumber + 1;
                    }
                }
            }

            return $"REG-{nextNumber:D3}";
        }

        public async Task<IActionResult> OnPostAsync(IFormFile? Attachment)
        {
            if (!ModelState.IsValid)
            {
                PopulateSelectLists();
                GenerateRegistration();
                return Page();
            }

            if (Attachment != null && Attachment.Length > 0)
            {
                var uploads = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploads);
                var filePath = Path.Combine(uploads, Path.GetFileName(Attachment.FileName));
                using var stream = System.IO.File.Create(filePath);
                await Attachment.CopyToAsync(stream);
                Report.AttachmentPath = Path.GetRelativePath(_env.WebRootPath, filePath).Replace("\\", "/");
            }

            _db.HazardReports.Add(Report);
            await _db.SaveChangesAsync();

            StatusMessage = "Your hazard report has been saved successfully to the configured database.";
            Report = new HazardReport
            {
                DateOfReport = DateTime.Today,
                Registration = GenerateNextRegistrationNumber()
            };
            PopulateSelectLists();
            return Page();
        }

        private void PopulateSelectLists()
        {
            SeverityOptions = new SelectList(Enum.GetValues(typeof(SeverityLevel)));
            HelipadOptions = new SelectList(new[] { "Helipad A", "Helipad B", "Helipad C", "Helipad D" });
            ReportTypeOptions = new SelectList(new[] { "Voluntary", "Confidential", "Anonymous (for anonymous fill up hardcopy form)" });
            LocationOptions = new SelectList(new[] { "Helideck", "Taxiway", "Onshore", "Offshore", "Hangar", "On-board", "Remote site", "Other" });
            BaseOptions = new SelectList(new[] {
                "Jammu",
                "Shimla",
                "Varanasi",
                "Raipur",
                "Dehradun",
                "Guwahati",
                "Agartala",
                "Shillong",
                "Aizawl",
                "Gangtok",
                "Port Blair",
                "Kavaratti (Lakshadweep)",
                "Rajahmundry",
                "Phata",
                "Kedarnath",
                "Badrinath (Uttarakhand pilgrimage routes)"
            });
            AircraftTypeOptions = new SelectList(new[] { "Mi-172", "Dauphin N", "Dauphin N3", "Bell", "S-76D", "ALH - Dhruv", "ALH -Dhruv NG", "Other" });
            RegistrationOptions = new SelectList(new[] { "REG-001", "REG-002", "REG-003", "REG-004" });
            HazardTitleOptions = new SelectList(new[] { "Fuel Leak", "Bird Strike", "Runway Incursion", "Equipment Failure" });
            HazardTypeOptions = new SelectList(new[] { "Facility", "Infrastructure", "Health", "Organizational", "Technical", "Human", "Environmental", "Other" });
            PhaseOfFlightOptions = new SelectList(new[] { "Engine start", "Take off", "Taxi", "Climb", "Hover", "Cruise", "Descent", "Approach", "Landing", "Engine off", "Parked", "Other" });
            StatusOptions = new SelectList(new[] {
                new { Value = false, Text = "✔ Open" },
                new { Value = true, Text = "✔ Closed" }
            }, "Value", "Text", Report.IsClosed);
        }
    }
}
