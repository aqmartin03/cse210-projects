using System.ComponentModel;

public class Schedule
{
    private List<Game> _games;
    private List<Team> _rotation;
    
    public Schedule()
    {
        _games = new List<Game>();
        _rotation = new List<Team>();
    }
    public void GenerateWeek(int weekNumber)
    {
        Console.WriteLine($"--- Week {weekNumber} ---");
        for (int i = 0; i < _rotation.Count / 2; i++)
        {
            Team awayTeam = _rotation[i];
            Team homeTeam = _rotation[_rotation.Count - 1 - i];

            Game game = new Game(awayTeam, homeTeam);
            _games.Add(game);

            game.DisplayMatchup();
        }

        Team lastTeam = _rotation[_rotation.Count - 1];
        _rotation.RemoveAt(_rotation.Count - 1);
        _rotation.Insert(1, lastTeam);
    }

    public void GenerateSeason(List<Team> teams)
    {
        _rotation = new List<Team>(teams);

        for (int week = 0; week <= teams.Count / 2; week++)
        {
            GenerateWeek(week);
        }
    }

    public void SimulateGames()
    {
        foreach (Game game in _games)
        {
            game.Simulate();
        }
    }
}