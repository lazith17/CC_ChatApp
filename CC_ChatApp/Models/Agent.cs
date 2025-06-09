using CC_ChatApp.Models.Enums;

namespace CC_ChatApp.Models;

public class Agent
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; set; }
    public Seniority Seniority { get; set; }
    public int CurrentChats { get; set; }
    public bool IsAvailable => CurrentChats < MaxConcurrentChats;
    public int MaxConcurrentChats => (int)(10 * EfficiencyMultiplier);

    private double EfficiencyMultiplier => Seniority switch
    {
        Seniority.Junior => 0.4,
        Seniority.MidLevel => 0.6,
        Seniority.Senior => 0.8,
        Seniority.TeamLead => 0.5,
        _ => 0.4
    };
}
