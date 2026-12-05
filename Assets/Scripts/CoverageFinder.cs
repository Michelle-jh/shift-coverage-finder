using System.Collections.Generic;
//finds which employees are free, or maybe free, to cover a shift
public class CoverageResult
{
    public Shift OpenShift;
    public List<Employee> FullyFree = new List<Employee>();
    public List<Employee> Maybe = new List<Employee>();
}

public class CoverageFinder
{
    public CoverageResult FindCoverage(Shift openShift, List<Employee> employees)
    {
        CoverageResult result = new CoverageResult();
        result.OpenShift = openShift;

        foreach (Employee emp in employees)
        {
            if (emp.Name == openShift.EmployeeName) continue;

            SetSchedule conflict = FindConflict(emp, openShift);

            if (conflict == null) result.FullyFree.Add(emp);
            else if (conflict.IsFlexible) result.Maybe.Add(emp);
        }
        return result;
    }

    private SetSchedule FindConflict(Employee emp, Shift shift)
    {
        foreach (SetSchedule c in emp.Commitments)
        {
            bool sameDay = c.Day == shift.Day;
            bool overlaps = c.StartTime < shift.EndTime && c.EndTime > shift.StartTime;
            if (sameDay && overlaps) return c;
        }
        return null;
    }
}