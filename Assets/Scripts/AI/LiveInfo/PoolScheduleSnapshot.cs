using System;
using System.Collections.Generic;

[Serializable]
public class PoolScheduleSnapshot
{
    public DateTime fetchedAt;

    public DateTime? closedFrom;
    public DateTime? closedTo;

    public List<ScheduleWindow> monday = new();
    public List<ScheduleWindow> tuesday = new();
    public List<ScheduleWindow> wednesday = new();
    public List<ScheduleWindow> thursday = new();
    public List<ScheduleWindow> friday = new();
    public List<ScheduleWindow> saturday = new();
    public List<ScheduleWindow> sunday = new();

    public bool HasAnySchedule()
    {
        return monday.Count > 0 ||
               tuesday.Count > 0 ||
               wednesday.Count > 0 ||
               thursday.Count > 0 ||
               friday.Count > 0 ||
               saturday.Count > 0 ||
               sunday.Count > 0;
    }

    public List<ScheduleWindow> GetWindowsFor(DayOfWeek day)
    {
        return day switch
        {
            DayOfWeek.Monday => monday,
            DayOfWeek.Tuesday => tuesday,
            DayOfWeek.Wednesday => wednesday,
            DayOfWeek.Thursday => thursday,
            DayOfWeek.Friday => friday,
            DayOfWeek.Saturday => saturday,
            DayOfWeek.Sunday => sunday,
            _ => monday
        };
    }
}