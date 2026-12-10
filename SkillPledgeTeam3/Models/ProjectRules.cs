namespace SkillPledgeTeam3.Models
{
    public static class ProjectRules
    {
        // Checks whether the project deadline is before today.
        public static bool IsDeadlinePassed(this Project project)
        {
            return project.Deadline.Date < DateTime.Today;
        }

        // Returns the number of calendar days until the deadline.
        public static int DaysLeft(this Project project)
        {
            return (project.Deadline.Date - DateTime.Today).Days;
        }

        // Checks whether pledges are accepted based on project status and deadline.
        public static bool AcceptsPledges(this Project project)
        {
            return project.Status == ProjectStatus.Open && !project.IsDeadlinePassed();
        }

        // Checks whether a pledge covers the specified skill.
        public static bool IsSkillCovered(this Project project, int skillId)
        {
            return project.Pledges.Any(pledge => pledge.SkillId == skillId);
        }

        // Counts distinct required skills covered by pledges.
        public static int SkillsCoveredCount(this Project project)
        {
            return project.SkillsNeeded
                .Where(skill => project.IsSkillCovered(skill.Id))
                .Select(skill => skill.Id)
                .Distinct()
                .Count();
        }

        // Returns the rounded percentage of required skills covered.
        public static int SkillsCoveredPercent(this Project project)
        {
            var neededSkillCount = project.SkillsNeeded.Select(skill => skill.Id).Distinct().Count();
            return neededSkillCount == 0
                ? 0
                : (int)Math.Round(project.SkillsCoveredCount() * 100.0 / neededSkillCount);
        }

        // Sums the hours pledged to the project or the supplied pledge set.
        public static int TotalHours(this Project project, IEnumerable<Pledge>? pledges = null)
        {
            return (pledges ?? project.Pledges).Sum(pledge => pledge.Hours);
        }
    }
}
