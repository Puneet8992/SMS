using System.ComponentModel.DataAnnotations;

namespace SafetyManagementSystem.Models
{
    public enum SeverityLevel { Low, Medium, High }

    public class HazardReport
    {
        public int Id { get; set; }

        [Display(Name = "Date of report")]
        public DateTime DateOfReport { get; set; }

        [Display(Name = "Time (IST)")]
        public string? Time { get; set; }

        public string? HelipadName { get; set; }
        public string? Location { get; set; }
        public string? LocationOther { get; set; }
        public string? TypeOfReport { get; set; }
        public string? Base { get; set; }
        public string? AircraftType { get; set; }
        public string? AircraftTypeOther { get; set; }
        public string? PhaseOfFlight { get; set; }
        public string? PhaseOfFlightOther { get; set; }
        public string? Registration { get; set; }

        [Display(Name = "Reporter Name")]
        public string? ReporterName { get; set; }
        [Phone]
        public string? ReporterContact { get; set; }
        [EmailAddress]
        public string? ReporterEmail { get; set; }

        public string? HazardTitle { get; set; }
        [DataType(DataType.MultilineText)]
        public string? DescriptionOfHazard { get; set; }
        [DataType(DataType.MultilineText)]
        public string? SuggestedAction { get; set; }

        public SeverityLevel Severity { get; set; }
        public string? HazardType { get; set; }
        public string? HazardTypeOther { get; set; }

        public string? AttachmentPath { get; set; }

        [DataType(DataType.MultilineText)]
        public string? ActionTakenBySAG { get; set; }

        [DataType(DataType.MultilineText)]
        public string? RemarksBySafetyManager { get; set; }

        public bool IsClosed { get; set; }

        [DataType(DataType.MultilineText)]
        public string? ClosureFeedback { get; set; }
    }
}
