namespace StudyTimer.Core;

public class TaskItem
{
    public string Title { get; set; } = "";
    public string Category { get; set; } = "Учёба";
    public int Done { get; set; }
    public override string ToString() => $"[{Category}] {Title} — помидоров: {Done}";
}

public class AppData
{
    public int WorkMinutes { get; set; } = 25;
    public int ShortMinutes { get; set; } = 5;
    public int LongMinutes { get; set; } = 15;
    public int TotalDone { get; set; }
    public string? SoundPath { get; set; }
    public List<TaskItem> Tasks { get; set; } = new();
}

public class PomodoroEngine
{
    private readonly AppData _data;
    private TimeSpan _left;
    private DateTime _end;
    public bool IsBreak { get; private set; }
    public bool Running { get; private set; }

    public PomodoroEngine(AppData data) { _data = data; Reset(); }

    private bool IsLong => _data.TotalDone > 0 && _data.TotalDone % 4 == 0;
    public TimeSpan Total => TimeSpan.FromMinutes(Math.Clamp(
        !IsBreak ? _data.WorkMinutes : IsLong ? _data.LongMinutes : _data.ShortMinutes, 1, 120));
    public TimeSpan Left => !Running ? _left : _end > DateTime.UtcNow ? _end - DateTime.UtcNow : TimeSpan.Zero;
    public double Progress => 1 - Left / Total;
    public string Text => TimeSpan.FromSeconds(Math.Ceiling(Left.TotalSeconds)).ToString(Left.TotalMinutes >= 60 ? @"h\:mm\:ss" : @"mm\:ss");
    public string Phase => !IsBreak ? "Фокус" : IsLong ? "Длинный перерыв" : "Перерыв";

    public void Start() { if (Running) return; _end = DateTime.UtcNow + _left; Running = true; }
    public void Pause() { _left = Left; Running = false; }
    public void Reset() { Running = false; _left = Total; }

    // true — этап только что закончился
    public bool Tick(TaskItem? task)
    {
        if (!Running || Left > TimeSpan.Zero) return false;
        if (!IsBreak) { _data.TotalDone++; if (task != null) task.Done++; }
        IsBreak = !IsBreak;
        Reset();
        return true;
    }
}
