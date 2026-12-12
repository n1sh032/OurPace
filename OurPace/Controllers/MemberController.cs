using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OurPace.Data;

namespace OurPace.Controllers
{
    [Authorize(Roles = "User,Administrator")]
    public class MemberController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public MemberController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var member = await _userManager.GetUserAsync(User);
            if (member == null)
            {
                return Challenge();
            }

            return View(member);
        }
    }
}
