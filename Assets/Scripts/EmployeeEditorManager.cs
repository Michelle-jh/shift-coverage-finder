using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
// screen for creating and editing employees and their schedules
public class EmployeeEditorManager : MonoBehaviour
{
    public GameObject editorWindow;

    public TMP_Dropdown employeePicker;
    public TMP_InputField nameInput;
    public TMP_Dropdown typeDropdown;
    public TMP_Dropdown dayDropdown;
    public TMP_InputField labelInput;
    public TMP_InputField startInput;
    public TMP_InputField endInput;
    public Toggle flexibleToggle;
    public TMP_Text entriesText;
    public TMP_InputField removeNumberInput;
    public TMP_Text statusText;

    public Button addButton;
    public Button removeButton;
    public Button saveButton;
    public Button backButton;

    private string[] days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" };
    private Employee current;
    private List<Shift> workShifts = new List<Shift>();
    private List<SetSchedule> commitments = new List<SetSchedule>();

    void Start()
    {
        typeDropdown.ClearOptions();
        typeDropdown.AddOptions(new List<string> { "Work shift", "Busy (class, etc.)" });
        dayDropdown.ClearOptions();
        dayDropdown.AddOptions(new List<string>(days));

        employeePicker.onValueChanged.AddListener(LoadSelected);
        addButton.onClick.AddListener(OnAddClicked);
        removeButton.onClick.AddListener(OnRemoveClicked);
        saveButton.onClick.AddListener(OnSaveClicked);
        backButton.onClick.AddListener(OnBackClicked);
    }

    public void ShowWindow()
    {
        editorWindow.SetActive(true);
        RefreshPicker(0);
        LoadSelected(0);
        statusText.text = "";
    }

    public void HideWindow()
    {
        editorWindow.SetActive(false);
    }

    private void RefreshPicker(int selectedIndex)
    {
        employeePicker.ClearOptions();
        List<string> options = new List<string> { "(New employee)" };
        foreach (Employee e in EmployeeDatabase.GetAllEmployees())
            options.Add(e.Name);
        employeePicker.AddOptions(options);
        employeePicker.SetValueWithoutNotify(selectedIndex);
    }

    private void LoadSelected(int index)
    {
        workShifts = new List<Shift>();
        commitments = new List<SetSchedule>();

        if (index <= 0)
        {
            current = null;
            nameInput.text = "";
        }
        else
        {
            current = EmployeeDatabase.GetAllEmployees()[index - 1];
            nameInput.text = current.Name;
            workShifts.AddRange(current.WorkShifts);
            commitments.AddRange(current.Commitments);
        }
        RefreshEntries();
    }

    private string Fmt(TimeSpan t)
    {
        return t.ToString(@"hh\:mm");
    }

    private void RefreshEntries()
    {
        string text = "";
        int n = 1;

        foreach (Shift s in workShifts)
        {
            text += n + ".  SHIFT  " + s.Day + "  " + s.ShiftLabel + "  " + Fmt(s.StartTime) + " - " + Fmt(s.EndTime) + "\n";
            n++;
        }
        foreach (SetSchedule c in commitments)
        {
            text += n + ".  BUSY  " + c.Day + "  " + c.ShiftLabel + "  " + Fmt(c.StartTime) + " - " + Fmt(c.EndTime)
                    + (c.IsFlexible ? "  (flexible)" : "  (not flexible)") + "\n";
            n++;
        }

        if (text == "") text = "No shifts or busy times yet.";
        entriesText.text = text;
    }

    private bool TryReadTime(string text, out TimeSpan time)
    {
        time = TimeSpan.Zero;
        DateTime parsed;
        if (DateTime.TryParse(text.Trim(), out parsed))
        {
            time = parsed.TimeOfDay;
            return true;
        }
        return false;
    }

    private string CleanName(string raw)
    {
        string cleaned = raw.Trim();
        foreach (char c in Path.GetInvalidFileNameChars())
            cleaned = cleaned.Replace(c.ToString(), "");
        return cleaned;
    }

    private void OnAddClicked()
    {
        TimeSpan start, end;
        if (!TryReadTime(startInput.text, out start) || !TryReadTime(endInput.text, out end))
        {
            statusText.text = "Enter times in 24-hour format, like 08:00 and 12:30.";
            return;
        }
        if (end <= start)
        {
            statusText.text = "The end time must be after the start time.";
            return;
        }

        string day = days[dayDropdown.value];
        string label = labelInput.text.Trim().Replace("|", "");
        string employeeName = nameInput.text.Trim();

        if (typeDropdown.value == 0)
        {
            if (label == "") label = start < new TimeSpan(12, 30, 0) ? "1st shift" : "2nd shift";
            workShifts.Add(new Shift(day, label, start, end, employeeName));
        }
        else
        {
            if (label == "") label = "Busy";
            commitments.Add(new SetSchedule(day, label, start, end, flexibleToggle.isOn));
        }

        labelInput.text = "";
        statusText.text = "Added. Press Save to keep your changes.";
        RefreshEntries();
    }

    private void OnRemoveClicked()
    {
        int number;
        if (!int.TryParse(removeNumberInput.text.Trim(), out number) || number < 1 || number > workShifts.Count + commitments.Count)
        {
            statusText.text = "Type the number of the entry to remove.";
            return;
        }

        if (number <= workShifts.Count) workShifts.RemoveAt(number - 1);
        else commitments.RemoveAt(number - workShifts.Count - 1);

        removeNumberInput.text = "";
        statusText.text = "Removed. Press Save to keep your changes.";
        RefreshEntries();
    }

    private void OnSaveClicked()
    {
        string newName = CleanName(nameInput.text);
        if (newName == "")
        {
            statusText.text = "Type a name first.";
            return;
        }

        Employee existing = EmployeeDatabase.FindEmployee(newName);
        if (existing != null && existing != current)
        {
            statusText.text = newName + " already exists. Pick them from the list to edit.";
            return;
        }

        if (current != null && current.Name != newName)
            EmployeeDatabase.DeleteEmployee(current);

        Employee e = current != null ? current : new Employee(newName);
        e.Name = newName;
        e.WorkShifts = new List<Shift>(workShifts);
        e.Commitments = new List<SetSchedule>(commitments);
        foreach (Shift s in e.WorkShifts) s.EmployeeName = newName;

        EmployeeDatabase.AddEmployee(e);

        current = e;
        RefreshPicker(EmployeeDatabase.GetAllEmployees().IndexOf(e) + 1);
        statusText.text = "Saved " + newName + ".";
    }

    public void OnBackClicked()
    {
        HideWindow();
        GUIManager.instance.mainMenu.ShowWindow();
    }
}