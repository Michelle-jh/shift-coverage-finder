using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
// shows the weekly calendar, lets you pick coverage, and shows the final schedule
public class WeeklyCalendarManager : MonoBehaviour
{
    public GameObject calendarWindow;
    public Transform[] dayColumns;
    public CalendarShiftItem shiftItemPrefab;

    public GameObject optionsPanel;
    public Transform optionsContainer;
    public TMP_Text optionsTitle;
    public CoverageOptionItem optionItemPrefab;

    public Button doneButton;

    private string[] dayNames = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" };
    private List<CoverageResult> allResults = new List<CoverageResult>();
    private CoverageResult selected;
    private string calledOff = "";
    private bool finalView = false;

    void Start()
    {
        if (doneButton != null) doneButton.onClick.AddListener(OnDoneClicked);
    }

    public void ShowWindow()
    {
        calendarWindow.SetActive(true);
    }

    public void HideWindow()
    {
        calendarWindow.SetActive(false);
    }
    public void DisplayWeek(List<CoverageResult> results, string calledOffName)
    {
        allResults = results;
        calledOff = calledOffName;
        finalView = false;

        if (doneButton != null) doneButton.gameObject.SetActive(true);

        if (calledOff != "")
        {
            List<CoverageResult> mine = new List<CoverageResult>();
            foreach (CoverageResult r in allResults)
            {
                if (IsCalledOff(r)) mine.Add(r);
            }

            BuildBoxes(mine);
            ShowInstructions("Click the shift you need covered.");
        }
        else
        {
            BuildBoxes(allResults);
            ShowInstructions("Click a shift on the calendar to see who can cover it.");
        }
    }

    private bool IsCalledOff(CoverageResult r)
    {
        return calledOff != "" &&
               string.Equals(r.OpenShift.EmployeeName, calledOff, StringComparison.OrdinalIgnoreCase);
    }

    private void BuildBoxes(List<CoverageResult> list)
    {
        foreach (Transform column in dayColumns)
        {
            for (int i = column.childCount - 1; i >= 0; i--)
            {
                if (column.GetChild(i).GetComponent<CalendarShiftItem>() != null)
                    Destroy(column.GetChild(i).gameObject);
            }
        }

        List<CoverageResult> sorted = new List<CoverageResult>(list);
        sorted.Sort((a, b) => a.OpenShift.StartTime.CompareTo(b.OpenShift.StartTime));

        foreach (CoverageResult r in sorted)
        {
            int dayIndex = Array.IndexOf(dayNames, r.OpenShift.Day);

            if (dayIndex < 0)
            {
                Debug.Log("Skipping " + r.OpenShift.Day + " (calendar shows Monday to Friday only).");
                continue;
            }

            CalendarShiftItem item = Instantiate(shiftItemPrefab, dayColumns[dayIndex]);
            item.SetData(r, IsCalledOff(r), finalView);
        }
    }
    private void ClearOptionRows()
    {
        for (int i = optionsContainer.childCount - 1; i >= 0; i--)
        {
            if (optionsContainer.GetChild(i).GetComponent<CoverageOptionItem>() != null)
                Destroy(optionsContainer.GetChild(i).gameObject);
        }
    }

    private void ShowInstructions(string message)
    {
        selected = null;
        ClearOptionRows();
        optionsTitle.text = message;
        optionsPanel.SetActive(true);
    }

    public void SelectShift(CoverageResult r)
    {
        if (finalView) return;

        selected = r;
        ClearOptionRows();

        optionsTitle.text = r.OpenShift.Day + " " + r.OpenShift.ShiftLabel + "\nWho can cover?";

        if (r.FullyFree.Count + r.Maybe.Count == 0)
            optionsTitle.text += "\n\nNobody is available.";

        foreach (Employee e in r.FullyFree)
            Instantiate(optionItemPrefab, optionsContainer).SetData(e, false);

        foreach (Employee e in r.Maybe)
            Instantiate(optionItemPrefab, optionsContainer).SetData(e, true);

        optionsPanel.SetActive(true);
    }

    public void SwitchCoverage(Employee e)
    {
        if (selected == null || finalView) return;

        Shift s = selected.OpenShift;
        s.AssignCoverage(e.Name);

        BuildBoxes(allResults);
        ShowInstructions(e.Name + " now covers " + s.Day + " " + s.ShiftLabel +
                         ".\n\nClick another shift to cover it, or press Done when you are finished.");
    }

    public void OnDoneClicked()
    {
        finalView = true;
        BuildBoxes(allResults);
        ShowInstructions("Final schedule for the week.\n\nPress Back to start over.");

        if (doneButton != null) doneButton.gameObject.SetActive(false);
    }

    public void OnBackClicked()
    {
        HideWindow();
        GUIManager.instance.mainMenu.ShowWindow();
    }
}