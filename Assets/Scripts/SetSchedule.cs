using System;
// one busy time for an employee (class, second job, prior commitment) and whether it is flexible
public class SetSchedule
{
    public string Day;
    public string ShiftLabel;
    public TimeSpan StartTime;
    public TimeSpan EndTime;
    public bool IsFlexible;

    public SetSchedule(string day, string shiftLabel, TimeSpan start, TimeSpan end, bool isFlexible)
    {
        Day = day;
        ShiftLabel = shiftLabel;
        StartTime = start;
        EndTime = end;
        IsFlexible = isFlexible;
    }
}
