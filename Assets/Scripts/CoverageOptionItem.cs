using TMPro;
using UnityEngine;
//side panel, shows coverage options

public class CoverageOptionItem : MonoBehaviour
{
    public TMP_Text nameText;
    private Employee employee;

    public void SetData(Employee e, bool isMaybe)
    {
        employee = e;
        nameText.text = "Switch to " + e.Name + (isMaybe ? " (maybe)" : " (free)");
    }

    public void OnSwitchClicked()
    {
        GUIManager.instance.weeklyCalendar.SwitchCoverage(employee);
    }
}