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
    public class ProjectsController(ApplicationDbContext context, UserManager<IdentityUser> userManager) : Controller
    {
        public async Task<IActionResult> Index(string? search, int? skillId, string? sort, ProjectStatus? status)
        {
            search = search?.Trim();
            sort = sort?.Trim().ToLowerInvariant();
            if (sort is not ("newest" or "deadline" or "popular"))
            {
                sort = "newest";
            }

            if (status.HasValue && !Enum.IsDefined(status.Value))
            {
                status = null;
            }

            IQueryable<Project> query = context.Projects
                .AsNoTracking()
                .Include(project => project.Owner)
                .Include(project => project.SkillsNeeded)
                .Include(project => project.Pledges);

            if (status.HasValue)
            {
                query = query.Where(project => project.Status == status.Value);
            }

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(project =>
                    project.Title.Contains(search) || project.Description.Contains(search));
            }

            if (skillId.HasValue)
            {
                query = query.Where(project =>
                    project.SkillsNeeded.Any(skill => skill.Id == skillId.Value));
            }

            ViewData["Search"] = search;
            ViewData["StatusOptions"] = new[]
            {
                new SelectListItem("Open", nameof(ProjectStatus.Open), status == ProjectStatus.Open),
                new SelectListItem("In progress", nameof(ProjectStatus.InProgress), status == ProjectStatus.InProgress),
                new SelectListItem("Completed", nameof(ProjectStatus.Completed), status == ProjectStatus.Completed)
            };
            ViewData["SortOptions"] = new[]
            {
                new SelectListItem("Newest", "newest", sort == "newest"),
                new SelectListItem("Deadline soon", "deadline", sort == "deadline"),
                new SelectListItem("Most pledges", "popular", sort == "popular")
            };
            ViewData["AvailableSkills"] = await context.Skills
                .AsNoTracking()
                .OrderBy(skill => skill.Name)
                .Select(skill => new SelectListItem
                {
                    Value = skill.Id.ToString(),
                    Text = skill.Name,
                    Selected = skill.Id == skillId
                })
                .ToListAsync();

            query = sort switch
            {
                "deadline" => query.OrderBy(project => project.Deadline),
                "popular" => query.OrderByDescending(project => project.Pledges.Count),
                _ => query.OrderByDescending(project => project.CreatedAt)
            };

            var projects = await query.ToListAsync();

            return View(projects);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var project = await context.Projects
                .AsNoTracking()
                .Include(item => item.Owner)
                .Include(item => item.SkillsNeeded)
                .Include(item => item.Pledges)
                    .ThenInclude(pledge => pledge.User)
                .Include(item => item.Pledges)
                    .ThenInclude(pledge => pledge.Skill)
                .FirstOrDefaultAsync(item => item.Id == id);

            ViewData["CurrentUserId"] = userManager.GetUserId(User);

            return project is null ? NotFound() : View(project);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var project = await context.Projects
                .AsNoTracking()
                .Include(item => item.Pledges)
                .FirstOrDefaultAsync(item => item.Id == id);

            if (project is null)
            {
                return NotFound();
            }

            if (!IsOwner(project))
            {
                return Forbid();
            }

            return View(project);
        }

        [HttpPost]
        [ActionName("Delete")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var project = await context.Projects
                .FirstOrDefaultAsync(item => item.Id == id);

            if (project is null)
            {
                return NotFound();
            }

            if (!IsOwner(project))
            {
                return Forbid();
            }

            context.Projects.Remove(project);
            await context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Create()
        {
            var model = new ProjectFormViewModel();
            await PopulateAvailableSkillsAsync(model);
            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProjectFormViewModel model)
        {
            model.SelectedSkillIds ??= [];

            if (model.SelectedSkillIds.Count == 0)
            {
                ModelState.AddModelError(nameof(model.SelectedSkillIds), "Choose at least one skill");
            }

            if (model.Deadline.HasValue && model.Deadline.Value.Date <= DateTime.Today)
            {
                ModelState.AddModelError(nameof(model.Deadline), "The deadline must be in the future");
            }

            List<Skill> selectedSkills = [];
            if (model.SelectedSkillIds.Count > 0)
            {
                selectedSkills = await context.Skills
                    .Where(skill => model.SelectedSkillIds.Contains(skill.Id))
                    .ToListAsync();
            }

            if (selectedSkills.Count == 0 && model.SelectedSkillIds.Count > 0)
            {
                ModelState.AddModelError(nameof(model.SelectedSkillIds), "Choose at least one skill");
            }

            if (!ModelState.IsValid)
            {
                await PopulateAvailableSkillsAsync(model);
                return View(model);
            }

            var project = new Project
            {
                Title = model.Title,
                Description = model.Description,
                Deadline = model.Deadline!.Value.Date,
                Status = ProjectStatus.Open,
                OwnerId = userManager.GetUserId(User) ?? throw new InvalidOperationException("The authenticated user has no ID."),
                SkillsNeeded = selectedSkills
            };

            context.Projects.Add(project);
            await context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = project.Id });
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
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

            if (!IsOwner(project))
            {
                return Forbid();
            }

            var model = new ProjectFormViewModel
            {
                Id = project.Id,
                Title = project.Title,
                Description = project.Description,
                Deadline = project.Deadline,
                Status = project.Status,
                SelectedSkillIds = project.SkillsNeeded.Select(skill => skill.Id).ToList()
            };

            await PopulateAvailableSkillsAsync(model);
            ViewData["ShowStatus"] = true;
            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProjectFormViewModel model)
        {
            var project = await context.Projects
                .Include(item => item.SkillsNeeded)
                .FirstOrDefaultAsync(item => item.Id == id);

            if (project is null)
            {
                return NotFound();
            }

            if (!IsOwner(project))
            {
                return Forbid();
            }

            model.SelectedSkillIds ??= [];

            if (model.SelectedSkillIds.Count == 0)
            {
                ModelState.AddModelError(nameof(model.SelectedSkillIds), "Choose at least one skill");
            }

            if (model.Deadline.HasValue
                && model.Deadline.Value.Date != project.Deadline.Date
                && model.Deadline.Value.Date <= DateTime.Today)
            {
                ModelState.AddModelError(nameof(model.Deadline), "The deadline must be in the future");
            }

            if (!Enum.IsDefined(model.Status))
            {
                ModelState.AddModelError(nameof(model.Status), "Choose a valid status");
            }

            var selectedSkills = await context.Skills
                .Where(skill => model.SelectedSkillIds.Contains(skill.Id))
                .ToListAsync();

            if (selectedSkills.Count != model.SelectedSkillIds.Distinct().Count())
            {
                ModelState.AddModelError(nameof(model.SelectedSkillIds), "Choose valid skills");
            }

            if (!ModelState.IsValid)
            {
                await PopulateAvailableSkillsAsync(model);
                ViewData["ShowStatus"] = true;
                return View(model);
            }

            project.Title = model.Title;
            project.Description = model.Description;
            project.Deadline = model.Deadline!.Value.Date;
            project.Status = model.Status;
            project.SkillsNeeded.Clear();
            project.SkillsNeeded.AddRange(selectedSkills);

            await context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = project.Id });
        }

        private bool IsOwner(Project project)
        {
            return project.OwnerId == userManager.GetUserId(User);
        }

        private async Task PopulateAvailableSkillsAsync(ProjectFormViewModel model)
        {
            model.AvailableSkills = await context.Skills
                .AsNoTracking()
                .OrderBy(skill => skill.Name)
                .Select(skill => new SelectListItem
                {
                    Value = skill.Id.ToString(),
                    Text = skill.Name
                })
                .ToListAsync();
        }
    }
}
