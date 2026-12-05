public class RecruitGenerator
{
    public List<Player> GeneratePlayers()
    {
        List<Player> players = new List<Player>();
        players.AddRange(GenerateQB());
        players.AddRange(GenerateRB());
        players.AddRange(GenerateWR());
        players.AddRange(GenerateTE());
        players.AddRange(GenerateDEF());
        players.AddRange(GenerateK());
        return players;
    }

    public List<Player> GenerateQB()
    {
        return new List<Player>
        {
            new Player("Bear Bachmeier", 47, "QB", 84),
            new Player("Darian Mensah", 10, "QB", 96),
            new Player("CJ Carr", 13, "QB", 95),
            new Player("Gunner Stockton", 14, "QB", 93),
            new Player("Julian Sayin", 10, "QB", 93),
            new Player("Trinidad Chambliss", 6, "QB", 93),
            new Player("Arch Manning", 16, "QB", 89),
            new Player("LaNorris Sellers", 16, "QB", 88)
        };
    }

    public List<Player> GenerateRB()
    {
        return new List<Player>
        {
            new Player("Nate Sheppard", 20, "RB", 96),
            new Player("DeSean Bishop", 95, "RB", 95),
            new Player("Jaden Baugh", 13, "RB", 95),
            new Player("Ahmad Hardy", 29, "RB", 94),
            new Player("Isaac Brown", 1, "RB", 94),
            new Player("Kewan Lacy", 2, "RB", 94),
            new Player("Nate Frazier", 3, "RB", 90),
            new Player("CJ Baxter", 88, "RB", 88),
            new Player("Mark Fletcher Jr.", 4, "RB", 90),
            new Player("Fluff Bothwell", 24, "RB", 89),
            new Player("Jordan Marshall", 23, "RB", 87),
            new Player("Sire Gaines", 26, "RB", 86)
        };
    }

    public List<Player> GenerateWR()
    {
        return new List<Player>
        {
            new Player("Jeremiah Smith", 4, "WR", 99),
            new Player("Malachi Toney", 1, "WR", 98),
            new Player("Charlie Becker", 80, "WR", 94),
            new Player("Duce Robinson", 0, "WR", 93),
            new Player("Jesse Legree", 4, "WR", 92),
            new Player("Ryan Coleman-Williams", 1, "WR", 91),
            new Player("Cam Coleman", 8, "WR", 94),
            new Player("KJ Duff", 8, "WR", 94),
            new Player("Cooper Barkate", 18, "WR", 90),
            new Player("Isaiah Sategna III", 1, "WR", 90),
            new Player("Bryant Wesco Jr.", 2, "WR", 89),
            new Player("Anthony Evans", 3, "WR", 88),
            new Player("Braylon Staley", 14, "WR", 87),
            new Player("Talyn Taylor", 1, "WR", 87),
            new Player("Evan Stewart", 7, "WR", 86),
            new Player("Legend Glasker", 1, "WR", 86)
        };
    }

    public List<Player> GenerateTE()
    {
        return new List<Player>
        {
            new Player("Hudson Wolfe", 81, "TE", 84),
            new Player("Miller Moss", 85, "TE", 82),
            new Player("Lawson Luckie", 7, "TE", 86),
            new Player("Walker Lyons", 7, "TE", 81),
            new Player("Jeremiah Hasley", 85, "TE", 87),
            new Player("Treydez Green", 7, "TE", 93),
            new Player("Jamari Johnson", 9, "TE", 90),
            new Player("Brett Norfleet", 87, "TE", 86)
        };
    }

    public List<Player> GenerateDEF()
    {
        return new List<Player>
        {
            new Player("Ohio State Defense", 0, "DEF", 95),
            new Player("Texas Defense", 0, "DEF", 92),
            new Player("BYU Defense", 0, "DEF", 86),
            new Player("Georgia Defense", 0, "DEF", 97),
            new Player("Indiana Defense", 0, "DEF", 90),
            new Player("Utah Defense", 0, "DEF", 85),
            new Player("Florida State Defense", 0, "DEF", 82),
            new Player("Washington Defense", 0, "DEF", 86)
        };
    }

    public List<Player> GenerateK()
    {
        return new List<Player>
        {
            new Player("Nate Rangel", 0, "K", 88),
            new Player("Adam Magyar", 0, "K", 84),
            new Player("Peyton Woodring", 86, "K", 86),
            new Player("Tate Sandell", 29, "K", 88),
            new Player("Lucas Carneiro", 17, "K", 87),
            new Player("Alex McPherson", 38, "K", 82),
            new Player("Connor Hawkins", 96, "K", 80),
            new Player("Cooper Ranvier", 28, "K", 77)
        };
    }
}
