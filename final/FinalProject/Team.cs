public class Team
{
    // The roster limit for a team is 8 players (1 QB, 2 RB, 2 WR, 1 TE, 1 DEF, 1 K)
    private List<Player> _roster;
    private string _teamName;
    private int _wins;
    private int _losses;

    public Team(string teamName)
    {
        _roster = new List<Player>();
        _teamName = teamName;
    }

    public string GetTeamName()
    {
        return _teamName;
    }

    public int GetWins()
    {
        return _wins;
    }

    public int GetLosses()
    {
        return _losses;
    }

    public void AddWin()
    {
        _wins++;
    }

    public void AddLoss()
    {
        _losses++;
    }
    public void AddPlayer(Player player)
    {
        _roster.Add(player);
    }

    public int CalculateTeamRating()
    {
        int teamRating = 0;
        foreach (Player player in _roster)
        {
            teamRating += player.GetRating();
        }
        return teamRating;
    }

    public void DisplayTeam()
    {
        Console.WriteLine("Your Team: ");
        foreach (Player player in _roster)
        {
            Console.WriteLine(player.DisplayPlayerInfo());
        }
    }

    public bool CanAddPlayer(Player player)
    {
        Dictionary<string, int> positionLimits = new Dictionary<string, int>
        {
            {"QB", 1},
            {"RB", 2},
            {"WR", 2},
            {"TE", 1},
            {"DEF", 1},
            {"K", 1}
        };
        int currentPositionCount = 0;

        foreach (Player rosterPlayer in _roster)
        {
            if (rosterPlayer.GetPosition() == player.GetPosition())
            {
                currentPositionCount++;
            }
        }

        return currentPositionCount < positionLimits[player.GetPosition()];
    }
}