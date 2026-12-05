using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
//loads and saves employees as text files in Files/Employees
public static class EmployeeDatabase
{
    private static List<Employee> employeeList = new List<Employee>();
    private static string pathToEmployees;
    public static void LoadDatabase()
    {
        string projectFolder = Application.dataPath.Substring(0, Application.dataPath.LastIndexOf("/"));
        pathToEmployees = projectFolder + "/Files/Employees/";

        if (!Directory.Exists(pathToEmployees))
            Directory.CreateDirectory(pathToEmployees);

        string[] files = Directory.GetFiles(pathToEmployees, "*.txt");


        employeeList = new List<Employee>();
        foreach (string file in files)
            employeeList.Add(CreateEmployeeFromTextFile(file));
    }

    public static List<Employee> GetAllEmployees()
    {
        return employeeList;
    }

    public static Employee FindEmployee(string name)
    {
        foreach (Employee e in employeeList)
        {
            if (e.Name.ToLower() == name.Trim().ToLower())
                return e;
        }
        return null;
    }

    public static void AddEmployee(Employee e)
    {
        if (FindEmployee(e.Name) == null)
            employeeList.Add(e);
        WriteEmployeeToFile(e);
    }

    public static void DeleteEmployee(Employee e)
    {
        employeeList.Remove(e);
        string file = pathToEmployees + e.Name.Trim() + ".txt";
        if (File.Exists(file)) File.Delete(file);
    }

    private static void WriteEmployeeToFile(Employee e)
    {
        string text = e.Name + "\n";

        foreach (Shift s in e.WorkShifts)
            text += "SHIFT|" + s.Day + "|" + s.ShiftLabel + "|" + FormatTime(s.StartTime) + "|" + FormatTime(s.EndTime) + "\n";

        foreach (SetSchedule c in e.Commitments)
            text += "BUSY|" + c.Day + "|" + c.ShiftLabel + "|" + FormatTime(c.StartTime) + "|" + FormatTime(c.EndTime) + "|" + c.IsFlexible + "\n";

        File.WriteAllText(pathToEmployees + e.Name.Trim() + ".txt", text);
    }

    private static Employee CreateEmployeeFromTextFile(string path)
    {
        string[] lines = File.ReadAllText(path).Split('\n');
        Employee e = new Employee(lines[0].Trim());

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (line.Length == 0) continue;

            string[] parts = line.Split('|');

            if (parts[0] == "SHIFT")
                e.WorkShifts.Add(new Shift(parts[1], parts[2], TimeSpan.Parse(parts[3]), TimeSpan.Parse(parts[4]), e.Name));
            else if (parts[0] == "BUSY")
                e.Commitments.Add(new SetSchedule(parts[1], parts[2], TimeSpan.Parse(parts[3]), TimeSpan.Parse(parts[4]), bool.Parse(parts[5])));
        }
        return e;
    }

    private static string FormatTime(TimeSpan t)
    {
        return t.ToString(@"hh\:mm");
    }
}