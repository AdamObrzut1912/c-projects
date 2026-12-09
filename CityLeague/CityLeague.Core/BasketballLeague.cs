namespace CityLeague.Core;

public class BasketballLeague : League
{

    protected override bool IsValidResult(int homeScore, int awayScore) => homeScore >= 0 && awayScore >= 0 && homeScore != awayScore;

    protected override (int HomePoints, int AwayPoints) GetPoints(int homeScore, int awayScore)
    {
        if(homeScore > awayScore)
        {
            return (2, 1);
        }
        else
        {
            return (1, 2);
        }
    }

}
