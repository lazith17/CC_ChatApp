using CC_ChatApp.Models;
using CC_ChatApp.Utilities;

namespace CC_ChatApp.Services
{
    public class AgentService
    {
        private readonly List<Team> _teams;
        private readonly Team _overflowTeam;
        private readonly ShiftService _shiftService;

        public AgentService(List<Team> teams, Team overflowTeam, ShiftService shiftService)
        {
            _teams = teams;
            _overflowTeam = overflowTeam;
            _shiftService = shiftService;
        }

        public bool TryAssignAgent(ChatSession session)
        {
            var availableTeams = _teams.Where(t => t.Capacity > 0).ToList();
            if (OfficeHoursHelper.IsDuringOfficeHours() && _overflowTeam.Capacity > 0)
            {
                availableTeams.Add(_overflowTeam);
            }

            foreach (var team in availableTeams)
            {
                var agent = FindAvailableAgent(team);
                if (agent != null)
                {
                    agent.CurrentChats++;
                    session.AssignedAgent = agent;
                    return true;
                }
            }

            return false;
        }

        private Agent FindAvailableAgent(Team team)
        {
            // Round-robin assignment with junior preference
            var agentsBySeniority = team.Agents
                .Where(a => a.IsAvailable && _shiftService.IsAgentOnActiveShift(a))
                .OrderBy(a => a.Seniority)
                .ToList();

            return agentsBySeniority.FirstOrDefault();
        }

        public void ReleaseAgent(Agent agent)
        {
            if (agent.CurrentChats > 0)
            {
                agent.CurrentChats--;
            }
        }
    }
}
