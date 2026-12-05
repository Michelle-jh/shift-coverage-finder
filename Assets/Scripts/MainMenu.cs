using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
// main menu where you type the employee who is calling off and find coverage
public class MainMenu : MonoBehaviour
{
    public TMP_InputField calledOffInput;
    public Button editEmployeesButton;
    public TMP_Text messageText;   

    void Start()
    {
        EmployeeDatabase.LoadDatabase();
        editEmployeesButton.onClick.AddListener(OnEditEmployeesClicked);
    }

    public void ShowWindow()
    {
        gameObject.SetActive(true);
        ShowMessage("");
    }

    public void HideWindow()
    {
        gameObject.SetActive(false);
    }

    private void ShowMessage(string text)
    {
        if (messageText != null) messageText.text = text;
        if (text != "") Debug.Log(text);
    }

    public void OnEditEmployeesClicked()
    {
        HideWindow();
        GUIManager.instance.employeeEditor.ShowWindow();
    }

    public void OnFindCoverageClicked()
    {
        string name = calledOffInput.text.Trim();

        if (name != "")
        {
            Employee calledOff = EmployeeDatabase.FindEmployee(name);

            if (calledOff == null)
            {
                ShowMessage("No employee named " + name + " was found.");
                return;
            }

            name = calledOff.Name;

            if (calledOff.WorkShifts.Count == 0)
            {
                ShowMessage(name + " has no work shifts scheduled.");
                return;
            }
        }

        CoverageFinder finder = new CoverageFinder();
        List<CoverageResult> results = new List<CoverageResult>();

        foreach (Employee e in EmployeeDatabase.GetAllEmployees())
        {
            foreach (Shift s in e.WorkShifts)
            {
                s.CoveredBy = "";   
                results.Add(finder.FindCoverage(s, EmployeeDatabase.GetAllEmployees()));
            }
        }

        if (results.Count == 0)
        {
            ShowMessage("No shifts are scheduled yet. Add some in Create / Edit Employee Profiles.");
            return;
        }

        HideWindow();
        GUIManager.instance.weeklyCalendar.DisplayWeek(results, name);
        GUIManager.instance.weeklyCalendar.ShowWindow();
    }
}