namespace CityLeague.Core;

public abstract class League
{
    protected League() { }

    protected abstract bool IsValidResult(int homeScore, int awayScore);
    protected abstract (int HomePoints, int AwayPoints) GetPoints(int homeScore, int awayScore);
}