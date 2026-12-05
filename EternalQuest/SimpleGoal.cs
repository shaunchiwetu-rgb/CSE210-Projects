public class SimpleGoal : Goal
{
    private bool _isComplete;

    // Constructor for creating a new goal
    public SimpleGoal(string name, string description, int points)
        : this(name, description, points, false)
    {
    }

    // Constructor for loading an existing goal
    public SimpleGoal(string name, string description, int points, bool isComplete)
        : base(name, description, points)
    {
        _isComplete = isComplete;
    }

    public override int RecordEvent()
    {
        if (!_isComplete)
        {
            _isComplete = true;
            return GetPoints();
        }

        return 0;
    }

    public override bool IsComplete()
    {
        return _isComplete;
    }

    public override string GetDetailsString()
    {
        string status = _isComplete ? "[X]" : "[ ]";

        return $"{status} {GetName()} ({GetDescription()})";
    }

    public override string GetStringRepresentation()
    {
        return $"SimpleGoal|{base.GetStringRepresentation()}|{_isComplete}";
    }
}