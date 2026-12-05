public class HumanManager : Manager
{
    // The HumanManager would also the user to pick an available player, but on their number.
    public HumanManager(Team team) : base(team)
    {
        
    }

    public override Player ChoosePlayer(List<Player> availablePlayers)
    {
        for (int i = 0; i < availablePlayers.Count; i++)
        {
            Console.WriteLine($"{i}: {availablePlayers[i].DisplayPlayerInfo()}");
        }

        Console.Write("Choose a player number: ");
        int choice = int.Parse(Console.ReadLine());
        return availablePlayers[choice];
    }
}