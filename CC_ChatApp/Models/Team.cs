namespace CC_ChatApp.Models
{
    public class Team
    {
        public string Name { get; set; }
        public List<Agent> Agents { get; set; } = new();
        public bool IsOverflowTeam { get; set; }

        public int Capacity => Agents.Sum(agent => agent.MaxConcurrentChats);
        public int MaxQueueLength => (int)(Capacity * 1.5);
    }
}
