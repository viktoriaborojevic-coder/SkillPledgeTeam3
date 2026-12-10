using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledgeTeam3.Data;
using SkillPledgeTeam3.Models;
using SkillPledgeTeam3.ViewModels;

namespace SkillPledgeTeam3.Controllers
{
    [Authorize]
    public class DashboardController(
        ApplicationDbContext context,
        UserManager<IdentityUser> userManager) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var userId = userManager.GetUserId(User)
                ?? throw new InvalidOperationException("The authenticated user has no ID.");

            var projects = await context.Projects
                .AsNoTracking()
                .Where(project => project.OwnerId == userId)
                .Include(project => project.SkillsNeeded)
                .Include(project => project.Pledges)
                .OrderByDescending(project => project.CreatedAt)
                .ToListAsync();

            var pledges = await context.Pledges
                .AsNoTracking()
                .Where(pledge => pledge.UserId == userId)
                .Include(pledge => pledge.Project)
                .Include(pledge => pledge.Skill)
                .OrderByDescending(pledge => pledge.CreatedAt)
                .ToListAsync();

            return View(new DashboardViewModel
            {
                Projects = projects,
                Pledges = pledges
            });
        }
    }
}
