public class Draft
{
    public void RunDraft(List<Manager> managers, List<Team> teams, List<Player> availablePlayers)
    {
        for (int i = 0; i < 8; i++)
        {
            Console.WriteLine($"--- Draft Round {i + 1} ---");
            for (int teamIndex = 0; teamIndex < managers.Count; teamIndex++)
            {
                List<Player> validPlayers = new List<Player>();

                foreach (Player player in availablePlayers)
                {
                    if (teams[teamIndex].CanAddPlayer(player))
                    {
                        validPlayers.Add(player);
                    }
                }
                if (validPlayers.Count == 0)
                {
                    Console.WriteLine($"Team {teamIndex + 1} has no valid players.");
                    continue;
                }

                Player selectedPlayer = managers[teamIndex].ChoosePlayer(validPlayers);
                availablePlayers.Remove(selectedPlayer);
                teams[teamIndex].AddPlayer(selectedPlayer);

                Console.WriteLine($"Team {teamIndex + 1} drafted: {selectedPlayer.GetName()}, {selectedPlayer.GetPosition()}");
            }
            
        }
        Console.WriteLine("Congratulations, your draft is complete.");
    }
}