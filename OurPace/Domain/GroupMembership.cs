using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using OurPace.Data;

namespace OurPace.Domain;

[Index(nameof(GroupId), nameof(UserId), IsUnique = true)]
public class GroupMembership
{
    [Key]
    public int MembershipId { get; set; }

    [Required]
    [Display(Name = "Group")]
    public int GroupId { get; set; }

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public TrainingGroup? Group { get; set; }

    [Required]
    [StringLength(450)]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser? User { get; set; }

    [Required]
    [StringLength(10)]
    [Display(Name = "Role")]
    public string Role { get; set; } = "Member";

    [Display(Name = "Joined on")]
    public DateTime JoinedOn { get; set; }
}