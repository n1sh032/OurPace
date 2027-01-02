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
        [Required(ErrorMessage = "Please select an activity type.")]
        [StringLength(20)]
        [Display(Name = "Activity Type")]
        public string ActivityType { get; set; } = "";
        [Display(Name = "Start Time")]
        public DateTime StartTime { get; set; }
        [Range(1, 1440, ErrorMessage = "Duration must be between 1 and 1440 minutes.")]
        public int Minutes { get; set; }
        [Precision(9, 2)]
        [Range(typeof(decimal), "0.01", "500", ErrorMessage = "Distance must be between 0.01 and 500 km.")]
        [Display(Name = "Distance (km)")]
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

        public bool HasSameProof(ActivityLog other)
        {
            if (string.IsNullOrEmpty(ProofHash))
            {
                return false;
            }
            return ProofHash == other.ProofHash;
        }

        public string GetFlagReason(ActivityLog other)
        {

            if (ActivityLogId > 0 && ActivityLogId == other.ActivityLogId)
            {
                return string.Empty;
            }

            bool duplicate = HasSameProof(other);
            bool overlap = UserId == other.UserId && Overlaps(other);
            if (duplicate && overlap)
            {
                return "Duplicate proof and overlapping workout time.";
            }
            if (duplicate)
            {
                return "Duplicate workout proof.";
            }
            if (overlap)
            {
                return "Workout time overlaps with another workout.";
            }
            return string.Empty;
        }
        public string GetSubmissionError()
        {
            if (ActivityType != "Run" && ActivityType != "Cycle")
            {
                return "Please select Run or Cycle.";
            }
            if (GroupId != null && (string.IsNullOrEmpty(ProofPath) || string.IsNullOrEmpty(ProofHash)))
            {
                return "Please upload proof before sharing your workout.";
            }
            return string.Empty;
        }

        public string PrepareSubmission(List<ActivityLog> otherLogs)
        {
            string error = GetSubmissionError();
            if (!string.IsNullOrEmpty(error))
            {
                return error;
            }
            FlagReason = null;
            CoachNote = null;
            if (GroupId == null)
            {
                Status = "Private";
                return string.Empty;
            }
            foreach (var other in otherLogs)
            {
                string reason = GetFlagReason(other);
                if (!string.IsNullOrEmpty(reason))
                {
                    FlagReason = reason;
                    Status = "Pending";
                    return string.Empty;
                }
            }
            Status = "Approved";
            return string.Empty;
        }

        public bool IsPendingReview()
        {
            return GroupId != null && Status == "Pending";
        }
        public bool IsValidReviewDecision(string decision)
        {
            return decision == "Approved" || decision == "Returned";
        }
        public bool IsValidCoachNote(string decision, string? coachNote)
        {
            if (decision == "Returned" && string.IsNullOrWhiteSpace(coachNote))
            {
                return false;
            }

            if (coachNote != null && coachNote.Length > 500)
            {
                return false;
            }
            return true;
        }

        public bool ReviewWorkout(string decision, string? coachNote)
        {
            if (!IsPendingReview() || !IsValidReviewDecision(decision) || !IsValidCoachNote(decision, coachNote))
            {
                return false;
            }
            Status = decision;
            CoachNote = coachNote;
            return true;
        }
    }
}