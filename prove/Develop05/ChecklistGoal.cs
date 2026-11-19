public class ChecklistGoal : Goal
{
    private int _complete;
    private int _inProgress;
    private int _bonusPoints;

    public ChecklistGoal(string title, string description, int points, int bonusPoints, int complete) : base(title, description, points)
    {
        _bonusPoints = bonusPoints;
        _complete = complete;
        _inProgress = 0;
    }

    public override string Display()
    {
        if (IsComplete())
        {
            return $"[X] {_title} ({_description}) -- Currently completed: {_inProgress}/{_complete}";
        }
        else
        {
            return $"[ ] {_title} ({_description}) -- Currently completed: {_inProgress}/{_complete}";
        }
    }

    public override string GetSaveString()
    {
        return $"ChecklistGoal:{_title},{_description},{_points},{_bonusPoints},{_complete},{_inProgress}";
    }

    public bool IsComplete()
    {
        if (_inProgress == _complete)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public override int RecordEvent()
    {
        _inProgress++;
        if (_inProgress == _complete)
        {
            return _points + _bonusPoints;
        }
        else
        {
            return _points;
        }
    }
    
    public void SetProgress(int inProgress)
    {
        _inProgress = inProgress;
    }
}