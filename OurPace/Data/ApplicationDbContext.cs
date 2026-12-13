using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace OurPace.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<OurPace.Domain.GroupMembership> GroupMembership { get; set; } = default!;
    public DbSet<OurPace.Domain.TrainingGroup> TrainingGroup { get; set; } = default!;
}
