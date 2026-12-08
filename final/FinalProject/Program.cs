using System;

class Program
{
    static void Main(string[] args)
    {
        List<Team> teams = new List<Team>();
        List<Manager> managers = new List<Manager>();
        Team userTeam = new Team("My Team");
        teams.Add(userTeam);
        managers.Add(new HumanManager(userTeam));

        for (int i = 0; i < 5; i++)
        {
            int AIteamNumber = i + 1;
            Team aiTeam = new Team($"AI Team {AIteamNumber}");
            teams.Add(aiTeam);
            managers.Add(new AIManager(aiTeam));
        }

        Console.Write("What would you like for your league to be called? ");
        string leagueName = Console.ReadLine();
        League league1 = new League(leagueName);
        Console.WriteLine($"Welcome to the {leagueName} Fantasy College Football League!");
        Console.WriteLine("Let's get started with the draft!");
        
        RecruitGenerator recruitGenerator = new RecruitGenerator();
        List<Player> availablePlayers = recruitGenerator.GeneratePlayers();

        Draft draft = new Draft();
        draft.RunDraft(managers, teams, availablePlayers);
        
        Console.WriteLine();
        userTeam.DisplayTeam();
        Console.WriteLine($"Your team rating: {userTeam.CalculateTeamRating()}");

        foreach (Team team in teams)
        {
            league1.AddTeam(team);
        }

        Schedule schedule = new Schedule();
        schedule.GenerateSeason(teams);

        schedule.SimulateGames();
        league1.GetLeagueStandings();
    }
}