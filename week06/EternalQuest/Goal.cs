using System;

public abstract class Goal
{
    private string _shortName;
    private string _description;
    private int _points;

    public Goal(string name, string description, int points)
    {
        _shortName = name;
        _description = description;
        _points = points;
    }

    protected string ShortName => _shortName;
    protected string Description => _description;
    protected int Points => _points;

    // Records one accomplishment and returns the points earned.
    public abstract int RecordEvent();

    public abstract bool IsComplete();

    public virtual string GetDetailsString()
    {
        string checkbox = IsComplete() ? "[X]" : "[ ]";
        return $"{checkbox} {_shortName} ({_description})";
    }

    public string GetName()
    {
        return _shortName;
    }

    public abstract string GetStringRepresentation();
}