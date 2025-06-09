using CC_ChatApp.Models;
using CC_ChatApp.Utilities;

namespace CC_ChatApp.Services
{
    public class ChatQueueService
    {
        private readonly Queue<ChatSession> _chatQueue = new();
        private readonly List<Team> _teams;
        private readonly Team _overflowTeam;
        private readonly object _lock = new();

        public ChatQueueService(List<Team> teams, Team overflowTeam)
        {
            _teams = teams;
            _overflowTeam = overflowTeam;
        }

        public bool TryCreateSession(out ChatSession session)
        {
            session = new ChatSession();

            lock (_lock)
            {
                var availableTeam = GetAvailableTeam();
                if (availableTeam == null) return false;

                if (_chatQueue.Count >= availableTeam.MaxQueueLength)
                {
                    if (OfficeHoursHelper.IsDuringOfficeHours() && !availableTeam.IsOverflowTeam)
                    {
                        if (_chatQueue.Count >= _overflowTeam.MaxQueueLength)
                        {
                            return false;
                        }
                    }
                    else
                    {
                        return false;
                    }
                }

                _chatQueue.Enqueue(session);
                return true;
            }
        }

        private Team GetAvailableTeam()
        {
            if (OfficeHoursHelper.IsDuringOfficeHours() && _teams.Any(t => t.Capacity > 0))
            {
                return _teams.FirstOrDefault(t => t.Capacity > 0);
            }

            return _overflowTeam.Capacity > 0 ? _overflowTeam : null;
        }

        public void ProcessQueue(AgentService agentService)
        {
            lock (_lock)
            {
                while (_chatQueue.Count > 0)
                {
                    var session = _chatQueue.Peek();
                    if (agentService.TryAssignAgent(session))
                    {
                        _chatQueue.Dequeue();
                    }
                    else
                    {
                        break;
                    }
                }
            }
        }

        public void CheckInactiveSessions()
        {
            lock (_lock)
            {
                foreach (var session in _chatQueue.Where(s => s.IsActive))
                {
                    if ((DateTime.UtcNow - session.LastPollTime).TotalSeconds > 3)
                    {
                        session.IsActive = false;
                    }
                }
            }
        }
    }
}
