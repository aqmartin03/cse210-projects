public class SimpleGoal : Goal
{
    private bool _completed;

    public SimpleGoal(string title, string description, int points) : base(title, description, points)
    {
        _completed = false;
    }

    public override string Display()
    {
        if (_completed)
        {
            return $"[X] {_title} ({_description})";
        }
        else
        {
            return $"[ ] {_title} ({_description})";
        }
    }

    public override string GetSaveString()
    {
        return $"SimpleGoal:{_title},{_description},{_points},{_completed}";
    }

    public void SetComplete(bool completed)
    {
        if (completed)
        {
            _completed = true;
        }
        else
        {
            _completed = false;
        }
    }

    public override int RecordEvent()
    {
        if (!_completed)
        {
            _completed = true;
            return _points;
        }
        else
        {
            return 0;
        }
    }
}