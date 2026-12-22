using System.ComponentModel.DataAnnotations;

namespace OurPace.Domain
{
    public class ActivityLog
    {
        public int ActivityLogId { get; set; }
        [Required]
        public string UserId { get; set; } = "";
        public int? GroupId { get; set; }
        [Required]
        [Display(Name = "Activity Type")]
        public string ActivityType { get; set; } = "";
        [Display(Name = "Start Time")]
        public DateTime StartTime { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "time must be at least 1 min.")]
        public int Minutes { get; set; }
        [Range(typeof(decimal), "0.01", "9999999.99", ErrorMessage = "Distance must be greater than 0.")]
        [Display(Name = "Distance in KM")]
        public decimal DistanceKm { get; set; }
        public string? ProofPath { get; set; }
        public string? ProofHash { get; set; }
        [Required]
        public string Status { get; set; } = "";
        public string? FlagReason { get; set; }
        public string? CoachNote { get; set; }
    }
}