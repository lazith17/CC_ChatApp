using CC_ChatApp.Models;

namespace CC_ChatApp.Services
{
    public class ShiftService
    {
        private readonly Dictionary<Guid, DateTime> _shiftEndTimes = new();

        public void StartShift(Agent agent, int shiftDurationHours = 8)
        {
            _shiftEndTimes[agent.Id] = DateTime.UtcNow.AddHours(shiftDurationHours);
        }

        public bool IsAgentOnActiveShift(Agent agent)
        {
            if (!_shiftEndTimes.TryGetValue(agent.Id, out var endTime))
                return false;

            return DateTime.UtcNow < endTime;
        }

        public void ProcessShiftChanges()
        {
            var agentsToRemove = _shiftEndTimes
                .Where(kvp => DateTime.UtcNow >= kvp.Value)
                .Select(kvp => kvp.Key)
                .ToList();

            foreach (var agentId in agentsToRemove)
            {
                _shiftEndTimes.Remove(agentId);
            }
        }
    }
}
