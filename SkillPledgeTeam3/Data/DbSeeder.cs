using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SkillPledgeTeam3.Models;

namespace SkillPledgeTeam3.Data
{
    public static class DbSeeder
    {
        private const string DemoPassword = "Demo!2026";

        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

            await context.Database.MigrateAsync();

            var domainDataExists = await context.Projects.AnyAsync()
                || await context.Skills.AnyAsync()
                || await context.Pledges.AnyAsync();
            var amina = await EnsureDemoUserAsync(userManager, "amina@skillpledge.local", !domainDataExists);
            var leo = await EnsureDemoUserAsync(userManager, "leo@skillpledge.local", !domainDataExists);
            if (domainDataExists)
            {
                return;
            }

            if (amina is null || leo is null)
            {
                throw new InvalidOperationException("Demo users could not be created for the empty database.");
            }

            var skills = new[]
            {
                "Marketing",
                "Business plan",
                "Graphic design",
                "UX design",
                "Web development",
                "Mobile development",
                "Data analysis",
                "Financial planning",
                "Legal advice",
                "Social media",
                "Photography & video",
                "Copywriting"
            }.Select(name => new Skill { Name = name }).ToList();
            context.Skills.AddRange(skills);

            var skillsByName = skills.ToDictionary(skill => skill.Name);
            var now = DateTime.UtcNow;
            var projects = new[]
            {
                new Project
                {
                    Title = "Community Garden Watering Plan",
                    Description = "Environmental science students are building a low-cost watering plan for the campus garden. We need help mapping water use, creating clear signs, and sharing the plan with student groups.",
                    Deadline = now.AddDays(45).Date,
                    Status = ProjectStatus.Open,
                    CreatedAt = now.AddDays(-1),
                    OwnerId = amina.Id,
                    SkillsNeeded = [skillsByName["Data analysis"], skillsByName["Graphic design"], skillsByName["Social media"]]
                },
                new Project
                {
                    Title = "Accessible Campus Navigation",
                    Description = "A team from computer science and inclusive design is prototyping a mobile-friendly map of accessible routes, entrances, and quiet study spaces across campus.",
                    Deadline = now.AddDays(60).Date,
                    Status = ProjectStatus.InProgress,
                    CreatedAt = now.AddDays(-3),
                    OwnerId = leo.Id,
                    SkillsNeeded = [skillsByName["UX design"], skillsByName["Web development"], skillsByName["Mobile development"]]
                },
                new Project
                {
                    Title = "Student Food Exchange",
                    Description = "Business and nutrition students are organizing a student-led food exchange to reduce waste and make surplus meals easier to find. We are preparing the pilot and a sustainable operating plan.",
                    Deadline = now.AddDays(30).Date,
                    Status = ProjectStatus.Open,
                    CreatedAt = now.AddDays(-5),
                    OwnerId = amina.Id,
                    SkillsNeeded = [skillsByName["Business plan"], skillsByName["Financial planning"], skillsByName["Copywriting"]]
                },
                new Project
                {
                    Title = "Local Heritage Story Walk",
                    Description = "History and media students have designed a short self-guided walk celebrating neighborhood stories. The team is polishing its visual identity and a set of short audio and photo stops.",
                    Deadline = now.AddDays(14).Date,
                    Status = ProjectStatus.Completed,
                    CreatedAt = now.AddDays(-8),
                    OwnerId = leo.Id,
                    SkillsNeeded = [skillsByName["Photography & video"], skillsByName["Marketing"], skillsByName["Legal advice"]]
                }
            };
            context.Projects.AddRange(projects);
            context.Pledges.AddRange(
                new Pledge
                {
                    Project = projects[1],
                    UserId = amina.Id,
                    Skill = skillsByName["UX design"],
                    Hours = 8,
                    Message = "I can review the route flow and help test it with students.",
                    CreatedAt = now.AddDays(-2)
                },
                new Pledge
                {
                    Project = projects[0],
                    UserId = leo.Id,
                    Skill = skillsByName["Data analysis"],
                    Hours = 5,
                    Message = "Happy to help estimate the garden's water needs.",
                    CreatedAt = now.AddDays(-1)
                });

            await context.SaveChangesAsync();
        }

        private static async Task<IdentityUser?> EnsureDemoUserAsync(
            UserManager<IdentityUser> userManager,
            string email,
            bool createIfMissing)
        {
            var user = await userManager.FindByNameAsync(email);
            if (user is null)
            {
                if (!createIfMissing)
                {
                    return null;
                }

                user = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };
                var createResult = await userManager.CreateAsync(user, DemoPassword);
                EnsureSucceeded(createResult, $"creating demo user '{email}'");
            }
            else if (!await userManager.HasPasswordAsync(user))
            {
                var passwordResult = await userManager.AddPasswordAsync(user, DemoPassword);
                EnsureSucceeded(passwordResult, $"adding a password to demo user '{email}'");
            }

            return user;
        }

        private static void EnsureSucceeded(IdentityResult result, string operation)
        {
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(error => $"{error.Code}: {error.Description}"));
                throw new InvalidOperationException($"Identity failed while {operation}: {errors}");
            }
        }
    }
}
