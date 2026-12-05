using UnityEngine;
// switches between the three screens
public class GUIManager : MonoBehaviour
{
    public static GUIManager instance;

    public MainMenu mainMenu;
    public WeeklyCalendarManager weeklyCalendar;
    public EmployeeEditorManager employeeEditor;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        weeklyCalendar.HideWindow();
        employeeEditor.HideWindow();
        mainMenu.ShowWindow();
    }
}