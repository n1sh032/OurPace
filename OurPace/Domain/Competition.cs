using System.ComponentModel.DataAnnotations;

namespace OurPace.Domain
{
    public class Competition
    {
        [Key]
        public int CompetitionId { get; set; }
        public int GroupId { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Event Name")]
        public string EventName { get; set; } = "";
    }

}