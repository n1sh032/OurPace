using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace OurPace.Domain;

[Index(nameof(InviteCode), IsUnique = true)]
public class TrainingGroup
{
    [Key]
    public int GroupId { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Group name")]
    public string GroupName { get; set; } = string.Empty;

    [Required]
    [StringLength(12)]
    [Display(Name = "Invite code")]
    public string InviteCode { get; set; } = string.Empty;

    [Precision(9, 2)]
    [Range(typeof(decimal), "0.01", "9999999.99", ErrorMessage = "Weekly goal must be more than 0 km.")]
    [Display(Name = "Weekly goal (km)")]
    public decimal WeeklyGoalKm { get; set; }
}