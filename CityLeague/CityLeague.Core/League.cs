using System.Collections.ObjectModel;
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

    private readonly record struct MatchKey(string Home, string Away);
    private readonly HashSet<MatchKey> _matches = [];

    protected League() { }

    public bool RegisterTeam(string name)
    {

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be null or only white spaces", nameof(name));
        }

        string trimmed = name.Trim();
       
        if (_teams.ContainsKey(trimmed))
        {
            return false;
        }

        TeamState team = new(trimmed);
        _order.Add(team);
        _teams[trimmed] = team;
        return true;
    }

    public bool RecordMatch(string homeTeam, string awayTeam, int homeScore, int awayScore)
    {
        string home = (homeTeam ?? "").Trim();
        string away = (awayTeam ?? "").Trim();

        if(!_teams.TryGetValue(home, out TeamState? homeState))
        {
            throw new ArgumentException("This home team is not recorded in the league", nameof(homeTeam));
        }

        if(!_teams.TryGetValue(away, out TeamState? awayState))
        {
            throw new ArgumentException("This away team is not recorded in the league", nameof(awayTeam));
        }

        if(home == away)
        {
            throw new ArgumentException("The teams cannot play against itself", nameof(awayTeam));
        }

        if(!IsValidResult(homeScore, awayScore))
        {
            throw new ArgumentOutOfRangeException(nameof(homeScore), "This score is not valid");
        }

        MatchKey key = new MatchKey(home, away);

        if (!_matches.Add(key)){
            return false;
        }

        var (homePoints, awayPoints) = GetPoints(homeScore, awayScore);
        homeState.Matches++;
        awayState.Matches++;

        homeState.Points += homePoints;
        awayState.Points += awayPoints;

        return true;


    }

    public ReadOnlyCollection<TableRow> GetTable()
    {
        List<TableRow> rows = [];

        foreach(TeamState team in _order)
        {
            rows.Add(new TableRow(team.Name, team.Matches, team.Points));

        }

        return rows.AsReadOnly();
    }
        

    protected abstract bool IsValidResult(int homeScore, int awayScore);
    protected abstract (int HomePoints, int AwayPoints) GetPoints(int homeScore, int awayScore);
}