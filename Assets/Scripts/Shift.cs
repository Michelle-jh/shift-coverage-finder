using System;
//one scheduled work shift, and who is covering it if the employee is out
public class Shift
{
    public string Day;
    public string ShiftLabel;
    public TimeSpan StartTime;
    public TimeSpan EndTime;
    public string EmployeeName;
    public string CoveredBy = "";

    public Shift(string day, string label, TimeSpan start, TimeSpan end, string employeeName)
    {
        Day = day;
        ShiftLabel = label;
        StartTime = start;
        EndTime = end;
        EmployeeName = employeeName;
    }

    public void AssignCoverage(string name)
    {
        CoveredBy = name;
    }
}