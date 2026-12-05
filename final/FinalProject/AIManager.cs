public class AIManager : Manager
{
    // The AIManager would assign the highest available player to each of their teams.
    public AIManager(Team team) : base(team)
    {
        
    }

    public override Player ChoosePlayer(List<Player> availablePlayers)
    {
        int randomIndex = Random.Shared.Next(availablePlayers.Count);
        return availablePlayers[randomIndex];
    }
}