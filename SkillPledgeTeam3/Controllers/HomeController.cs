using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using SkillPledgeTeam3.Data;
using SkillPledgeTeam3.Models;
using SkillPledgeTeam3.ViewModels;
using System.Diagnostics;

namespace SkillPledgeTeam3.Controllers
{
    public class HomeController(ApplicationDbContext context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var model = new HomeViewModel
            {
                OpenProjectCount = await context.Projects
                    .AsNoTracking()
                    .CountAsync(project => project.Status == ProjectStatus.Open),
                PledgeCount = await context.Pledges
                    .AsNoTracking()
                    .CountAsync(),
                TotalPledgedHours = (await context.Pledges
                    .AsNoTracking()
                    .SumAsync(pledge => (int?)pledge.Hours)) ?? 0,
                SkillsCoveredCount = await context.Projects
                    .AsNoTracking()
                    .SelectMany(project => project.SkillsNeeded
                        .Where(skill => project.Pledges.Any(pledge => pledge.SkillId == skill.Id)))
                    .CountAsync(),
                NewestOpenProjects = await context.Projects
                    .AsNoTracking()
                    .Where(project => project.Status == ProjectStatus.Open)
                    .Include(project => project.SkillsNeeded)
                    .Include(project => project.Pledges)
                    .OrderByDescending(project => project.CreatedAt)
                    .Take(3)
                    .ToListAsync()
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
