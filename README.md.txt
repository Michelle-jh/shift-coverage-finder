SHIFT COVERAGE FINDER
ITCS 3112 Project
Michelle Jhonson

WHAT IT DOES
When a front desk employee calls off, this program shows which coworkers are
available to cover each of their shifts. The week is Monday to Friday with two
shifts per day: 1st shift (8:00 AM - 12:30 PM) and 2nd shift (12:30 PM - 5:00 PM).
This is based on my Maintenance and Facilities front desk job that I have at UNC Charlotte 
Housing and Residence Life.

HOW TO OPEN IT
1. Install Unity.
2. In Unity Hub, go to Projects > Add > "Add project from disk" and choose the
   unzipped project folder.
3. When the project opens, double-click the scene "shiftcoveragefinder" in the
   Project panel.
4. Press the Play button at the top of the editor and use the Game tab.
  
HOW TO USE IT
- Main menu: type the name of the employee who is calling off (for example
  Michelle) and click "Find Coverage". Leave the name blank to see the whole week.
- The calendar shows that employee's shifts. Click a shift to see who can cover
  it (fully free first, then "maybe" for people with a flexible commitment).
- Click a name to assign coverage. The whole week then appears with the change
  shown in green. You can cover as many of the shifts as you need.
- Press "Done" to see the final schedule for the week. Press "Back" to start over.
- "Create / Edit Employee Profiles" on the main menu opens a screen where you can
  add a new employee or edit an existing one (work shifts and busy times such as
  classes), then press Save.

EMPLOYEE FILES
Employees are stored as text files in the Files/Employees folder (next to
the Assets folder). The default employees are Michelle, Mercedes, Carla and
Lay'la. Each file is named after the employee. The first line is the name, then:

  SHIFT|Day|Label|Start|End                 
a shift the employee works

  BUSY|Day|Label|Start|End|True or False   
a class or other commitment
(True = flexible, False = not flexible)

