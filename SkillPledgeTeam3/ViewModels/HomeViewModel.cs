using SkillPledgeTeam3.Models;

namespace SkillPledgeTeam3.ViewModels
{
    public class HomeViewModel
    {
        public int OpenProjectCount { get; set; }

        public int PledgeCount { get; set; }

        public int TotalPledgedHours { get; set; }

        public int SkillsCoveredCount { get; set; }

        public List<Project> NewestOpenProjects { get; set; } = [];
    }
}
