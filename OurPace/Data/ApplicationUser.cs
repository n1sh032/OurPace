using Microsoft.AspNetCore.Identity;

namespace OurPace.Data;

public class ApplicationUser : IdentityUser
{
    [PersonalData]
    public string? FirstName { get; set; }

    [PersonalData]
    public string? LastName { get; set; }
}

