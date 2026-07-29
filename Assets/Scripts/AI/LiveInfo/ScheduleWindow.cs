using System;

[Serializable]
public class ScheduleWindow
{
    public TimeSpan Start;
    public TimeSpan End;

    public ScheduleWindow() { }

    public ScheduleWindow(TimeSpan start, TimeSpan end)
    {
        Start = start;
        End = end;
    }
}