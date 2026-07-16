using System.Text;
using SafetyManagementSystem.Models;

namespace SafetyManagementSystem.Services
{
    public static class CsvExportService
    {
        public static byte[] BuildHazardReportsCsv(IEnumerable<HazardReport> reports)
        {
            var csv = new StringBuilder();
            csv.AppendLine("Registration,DateOfReport,ReporterName,ReporterContact,ReporterEmail,HelipadName,Base,Location,Severity,HazardTitle,DescriptionOfHazard,SuggestedAction,IsClosed");

            foreach (var report in reports)
            {
                csv.AppendLine($"\"{Escape(report.Registration)}\",\"{Escape(report.DateOfReport.ToString("yyyy-MM-dd"))}\",\"{Escape(report.ReporterName)}\",\"{Escape(report.ReporterContact)}\",\"{Escape(report.ReporterEmail)}\",\"{Escape(report.HelipadName)}\",\"{Escape(report.Base)}\",\"{Escape(report.Location)}\",\"{Escape(report.Severity.ToString())}\",\"{Escape(report.HazardTitle)}\",\"{Escape(report.DescriptionOfHazard)}\",\"{Escape(report.SuggestedAction)}\",\"{Escape(report.IsClosed ? "Yes" : "No")}\"");
            }

            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        private static string Escape(string? value) => value?.Replace("\"", "\"\"") ?? string.Empty;
    }
}
