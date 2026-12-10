using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SkillPledgeTeam3.Data;
using SkillPledgeTeam3.Models;
using SkillPledgeTeam3.ViewModels;

namespace SkillPledgeTeam3.Controllers
{
    [Authorize]
    public class PledgesController(ApplicationDbContext context, UserManager<IdentityUser> userManager) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Create(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var project = await context.Projects
                .AsNoTracking()
                .Include(item => item.SkillsNeeded)
                .FirstOrDefaultAsync(item => item.Id == id);

            if (project is null)
            {
                return NotFound();
            }

            var model = new PledgeFormViewModel
            {
                ProjectId = project.Id,
                ProjectTitle = project.Title,
                SkillOptions = CreateSkillOptions(project)
            };

            var userId = GetCurrentUserId();
            var error = await GetPledgeErrorAsync(project, userId, model.SkillId, model.Hours);
            if (error is not null)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            ViewData["CanCreatePledge"] = error is null;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PledgeFormViewModel model)
        {
            var project = await context.Projects
                .Include(item => item.SkillsNeeded)
                .FirstOrDefaultAsync(item => item.Id == model.ProjectId);

            if (project is null)
            {
                return NotFound();
            }

            var userId = GetCurrentUserId();
            var error = await GetPledgeErrorAsync(project, userId, model.SkillId, model.Hours);
            if (error is not null && !ModelState.Values
                .SelectMany(entry => entry.Errors)
                .Any(validationError => validationError.ErrorMessage == error))
            {
                ModelState.AddModelError(string.Empty, error);
            }

            model.ProjectId = project.Id;
            model.ProjectTitle = project.Title;
            model.SkillOptions = CreateSkillOptions(project);
            ViewData["CanCreatePledge"] = error is null;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            context.Pledges.Add(new Pledge
            {
                ProjectId = project.Id,
                UserId = userId,
                SkillId = model.SkillId!.Value,
                Hours = model.Hours,
                Message = model.Message
            });

            await context.SaveChangesAsync();
            return RedirectToAction("Details", "Projects", new { id = project.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Withdraw(int id, string? returnUrl)
        {
            var pledge = await context.Pledges
                .FirstOrDefaultAsync(item => item.Id == id);

            if (pledge is null)
            {
                return NotFound();
            }

            if (pledge.UserId != GetCurrentUserId())
            {
                return Forbid();
            }

            context.Pledges.Remove(pledge);
            await context.SaveChangesAsync();
            if (Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction("Details", "Projects", new { id = pledge.ProjectId });
        }

        private string GetCurrentUserId()
        {
            return userManager.GetUserId(User)
                ?? throw new InvalidOperationException("The authenticated user has no ID.");
        }

        private async Task<string?> GetPledgeErrorAsync(Project project, string userId, int? skillId, int hours)
        {
            if (project.OwnerId == userId)
            {
                return "You cannot pledge to your own project";
            }

            if (!project.AcceptsPledges())
            {
                return project.Status != ProjectStatus.Open
                    ? "This project is not open for pledges"
                    : "The deadline has passed";
            }

            if (hours < 1 || hours > 200)
            {
                return "Offer between 1 and 200 hours";
            }

            if (skillId.HasValue && !project.SkillsNeeded.Any(skill => skill.Id == skillId.Value))
            {
                return "This project does not need that skill";
            }

            if (skillId.HasValue && await context.Pledges.AnyAsync(pledge =>
                pledge.ProjectId == project.Id
                && pledge.UserId == userId
                && pledge.SkillId == skillId.Value))
            {
                return "You already offer this skill to this project";
            }

            return null;
        }

        private static List<SelectListItem> CreateSkillOptions(Project project)
        {
            return project.SkillsNeeded
                .OrderBy(skill => skill.Name)
                .Select(skill => new SelectListItem
                {
                    Value = skill.Id.ToString(),
                    Text = skill.Name
                })
                .ToList();
        }
    }
}
