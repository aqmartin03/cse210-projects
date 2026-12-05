public class Player
{
    private string _name;
    private int _jerseyNum;
    private string _position;
    private int _rating;

    public Player(string name, int jerseyNum, string position, int rating)
    {
        _name = name;
        _jerseyNum = jerseyNum;
        _position = position;
        _rating = rating;
    }

    public string GetName()
    {
        return _name;
    }

    public int GetJerseyNum()
    {
        return _jerseyNum;
    }

    public string GetPosition()
    {
        return _position;
    }

    public int GetRating()
    {
        return _rating;
    }

    public string DisplayPlayerInfo()
    {
        return $"Player: {_name}, Jersey: {_jerseyNum}, Position: {_position}, Rating: {_rating}";
    }
}