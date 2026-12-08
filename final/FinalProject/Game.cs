public class Game
{
    private Team _awayTeam;
    private Team _homeTeam;

    public Game(Team awayTeam, Team homeTeam)
    {
        _awayTeam = awayTeam;
        _homeTeam = homeTeam;
    }
    public void Simulate()
    {
        int awayRating = _awayTeam.CalculateTeamRating();
        int homeRating = _homeTeam.CalculateTeamRating();

        Console.WriteLine();
        if (awayRating > homeRating)
        {
            _awayTeam.AddWin();
            _homeTeam.AddLoss();

            Console.WriteLine($"{_awayTeam.GetTeamName()} won!");
        }
        else if (homeRating > awayRating)
        {
            _awayTeam.AddLoss();
            _homeTeam.AddWin();

            Console.WriteLine($"{_homeTeam.GetTeamName()} won!");
        }
        else
        {
            Console.WriteLine("This matchup ended in a tie.");
        }

    }

    public void DisplayMatchup()
    {
        Console.WriteLine($"{_awayTeam.GetTeamName()} vs. {_homeTeam.GetTeamName()}");
    }
}