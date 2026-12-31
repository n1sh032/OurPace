using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using OurPace.Data;

namespace OurPace.Domain
{
    public class ActivityLog
    {
        [Key]
        public int ActivityLogId { get; set; }
        [Required]
        [StringLength(450)]
        public string UserId { get; set; } = "";
        public ApplicationUser? User { get; set; }
        public int? GroupId { get; set; }
        [Required]
        [StringLength(20)]
        [Display(Name = "Activity Type")]
        public string ActivityType { get; set; } = "";
        [Display(Name = "Start Time")]
        public DateTime StartTime { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "time must be at least 1 min.")]
        public int Minutes { get; set; }
        [Precision(9, 2)]
        [Range(typeof(decimal), "0.01", "9999999.99", ErrorMessage = "Distance must be greater than 0.")]
        [Display(Name = "Distance in KM")]
        public decimal DistanceKm { get; set; }
        [StringLength(260)]
        public string? ProofPath { get; set; }
        [StringLength(64)]
        public string? ProofHash { get; set; }
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "";
        [StringLength(250)]
        public string? FlagReason { get; set; }
        [StringLength(500)]
        public string? CoachNote { get; set; }
        public bool Overlaps(ActivityLog other)
        {
            DateTime endTime = StartTime.AddMinutes(Minutes);
            DateTime otherEndTime = other.StartTime.AddMinutes(other.Minutes);
            return StartTime < otherEndTime && endTime > other.StartTime;
        }
    }
}