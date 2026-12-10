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

        public List<HomeSkillRankingViewModel> MostWantedSkills { get; set; } = [];

        public List<HomeContributorRankingViewModel> TopContributors { get; set; } = [];
    }

    public class HomeSkillRankingViewModel
    {
        public string Name { get; set; } = string.Empty;

        public int OpenProjectCount { get; set; }
    }

    public class HomeContributorRankingViewModel
    {
        public string Name { get; set; } = string.Empty;

        public int TotalPledgedHours { get; set; }
    }
}
