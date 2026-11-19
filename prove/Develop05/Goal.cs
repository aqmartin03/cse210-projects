using System.IO;
using System.ComponentModel.DataAnnotations;
using System.Net.Sockets;

public abstract class Goal
{
    protected string _title;
    protected string _description;
    protected int _points;

    public Goal(string title, string description, int points)
    {
        _title = title;
        _description = description;
        _points = points;
    }

    public string GetTitle()
    {
        return _title;
    }

    public abstract string Display();

    public abstract string GetSaveString();

    public abstract int RecordEvent();
}