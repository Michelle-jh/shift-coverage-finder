using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
// one shift box on the calendar, text and color

public class CalendarShiftItem : MonoBehaviour
{
    public TMP_Text shiftText;

    private CoverageResult result;

    private static Color normalColor = Color.white;
    private static Color highlightColor = new Color(1f, 0.85f, 0.55f);
    private static Color coveredColor = new Color(0.75f, 1f, 0.75f);

    public void SetData(CoverageResult r, bool isHighlighted, bool finalView)
    {
        result = r;
        Shift s = r.OpenShift;

        string start = DateTime.Today.Add(s.StartTime).ToString("h:mm tt");
        string end = DateTime.Today.Add(s.EndTime).ToString("h:mm tt");

        string who = s.EmployeeName;
        Color color = normalColor;

        if (s.CoveredBy != "")
        {
            who = "Covered by " + s.CoveredBy + "\n(" + Possessive(s.EmployeeName) + " shift)";
            if (!finalView) color = coveredColor;
        }
        else if (isHighlighted && !finalView)
        {
            color = highlightColor;
        }

        shiftText.text = s.ShiftLabel + "\n" + start + " - " + end + "\n" + who;
        GetComponent<Image>().color = color;
    }

    private string Possessive(string name)
    {
        if (name.EndsWith("s") || name.EndsWith("S")) return name + "'";
        return name + "'s";
    }

    public void OnClicked()
    {
        GUIManager.instance.weeklyCalendar.SelectShift(result);
    }
}