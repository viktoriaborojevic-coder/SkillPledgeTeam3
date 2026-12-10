using SkillPledgeTeam3.Models;

namespace SkillPledgeTeam3.ViewModels
{
    public class DashboardViewModel
    {
        public List<Project> Projects { get; set; } = [];

        public List<Pledge> Pledges { get; set; } = [];

        public int ProjectCount => Projects.Count;

        public int PledgeCount => Pledges.Count;

        public int TotalPledgedHours => Pledges
            .GroupBy(pledge => pledge.ProjectId)
            .Sum(group => group.First().Project.TotalHours(group));
    }
}
