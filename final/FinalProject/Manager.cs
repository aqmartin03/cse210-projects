public abstract class Manager
{
    protected Team _team;

    public Manager(Team team)
    {
        _team = team;
    }
    public abstract Player ChoosePlayer(List<Player> availablePlayers);
}