
namespace CityLeague.Core;

public abstract class League
{
    private sealed class TeamState(string name)
    {
        public string Name { get; } = name;
        public int Matches { get; set; }

        public int Points { get; set; }
    }

    private readonly List<TeamState> _order = [];
    private readonly Dictionary<string, TeamState> _teams = [];

    protected League() { }

    public bool RegisterTeam(string name)
    {
        string trimmed = name.Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            throw new ArgumentException($"{name} cannot be null or only white spaces", nameof(name));
        }

        if (_teams.ContainsKey(trimmed))
        {
            return false;
        }

        TeamState team = new(trimmed);
        _order.Add(team);
        _teams[trimmed] = team;
        return true;
    }

    protected abstract bool IsValidResult(int homeScore, int awayScore);
    protected abstract (int HomePoints, int AwayPoints) GetPoints(int homeScore, int awayScore);
}