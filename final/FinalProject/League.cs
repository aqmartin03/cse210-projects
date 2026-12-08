public class League
{
    private string _leagueName;
    private List<Team> _teams;

    public League(string leagueName)
    {
        _leagueName = leagueName;
        _teams = new List<Team>();
    }

    public void AddTeam(Team team)
    {
        _teams.Add(team);
    }

    public void GetLeagueStandings()
    {
        // Sort the list of teams in order from most wins to least wins, and return the league standings.
        List<Team> standings = new List<Team>(_teams);

        for (int i = 0; i < standings.Count - 1; i++)
        {
            for (int j = i + 1; j < standings.Count; j++)
            {
                if (standings[j].GetWins() > standings[i].GetWins())
                {
                    Team temporaryTeam = standings[i];
                    standings[i] = standings[j];
                    standings[j] = temporaryTeam;
                }
            }
        }

        Console.WriteLine("\n--- League Standings ---");
        for (int i = 0; i < standings.Count; i++)
        {
            Team team = standings[i];
            Console.WriteLine($"{i + 1}. {team.GetTeamName()} - {team.GetWins()} wins, {team.GetLosses()} losses");
        }
    }
}