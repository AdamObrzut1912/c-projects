namespace CityLeague.Core;

public class FootballLeague : League
{
    protected override bool IsValidResult(int homeScore, int awayScore) => homeScore >= 0 && awayScore >= 0;
    protected override (int HomePoints, int AwayPoints) GetPoints(int homeScore, int awayScore)
    {
        if (homeScore > awayScore)
        {
            return (3, 0);
        }
        else if (awayScore > homeScore)
        {
            return (0, 3);
        }
        else
        {
            return (1, 1);
        }

    }
}
