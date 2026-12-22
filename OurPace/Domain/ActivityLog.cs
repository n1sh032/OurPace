namespace OurPace.Domain
{
    public class ActivityLog
    {
        public int ActivityLogId { get; set; }
        public string? UserId { get; set; }
        public int? GroupId { get; set; }
        public string? ActivityType { get; set; }
        public DateTime StartTime { get; set; }
        public int Minutes { get; set; }
        public decimal DistanceKm { get; set; }
        public string? ProofPath { get; set; }
        public string? ProofHash { get; set; }
        public string? Status { get; set; }
        public string? FlagReason { get; set; }
        public string? CoachNote { get; set; }
    }
}