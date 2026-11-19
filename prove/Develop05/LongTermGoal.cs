public class LongTermGoal : Goal
{
    private int _pointsNeeded;
    private int _pointsSoFar;

    public LongTermGoal(string title, string description, int points, int pointsNeeded) : base(title, description, points)
    {
        _pointsSoFar = 0;
        _pointsNeeded = pointsNeeded;
    }

    public override string Display()
    {
        if (_pointsNeeded <= _pointsSoFar)
        {
            return $"[X] {_title} ({_description}) -- Points Earned So Far: {_pointsSoFar}/{_pointsNeeded}";
        }
        else
        {
            return $"[ ] {_title} ({_description}) -- Points Earned So Far: {_pointsSoFar}/{_pointsNeeded}";
        }
    }

    public override string GetSaveString()
    {
        return $"LongTermGoal:{_title},{_description},{_points},{_pointsSoFar},{_pointsNeeded}";
    }

    public override int RecordEvent()
    {
        _pointsSoFar += _points;
        return _points;
    }

    public void SetPointsSoFar(int pointsSoFar)
    {
        _pointsSoFar = pointsSoFar;
    }
}