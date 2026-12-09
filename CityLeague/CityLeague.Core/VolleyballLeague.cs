namespace CityLeague.Core;

public class VolleyballLeague : League
{
    protected override bool IsValidResult(int homeScore, int awayScore) => Math.Max(homeScore, awayScore) == 3 && (Math.Min(homeScore, awayScore) is >= 0 and <= 2);

    protected override (int HomePoints, int AwayPoints) GetPoints(int homeScore, int awayScore)
    {
        if (homeScore > awayScore)
        {
            if(awayScore == 2)
            {
                return (2, 1);
            }
            else
            {
                return (3, 0);
            }
        }
        else
        {
            if(homeScore == 2)
            {
                return (1, 2);
            }
            else 
            {
                return (0, 3);
            }
        }
    }
}
