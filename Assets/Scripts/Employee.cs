using System.Collections.Generic;
// holds one employee's name, work shifts and busy times
public class Employee
{
    public string Name;
    public List<Shift> WorkShifts = new List<Shift>();
    public List<SetSchedule> Commitments = new List<SetSchedule>();

    public Employee(string name)
    {
        Name = name;
    }
}