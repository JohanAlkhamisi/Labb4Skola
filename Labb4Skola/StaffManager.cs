using Labb4Skola.Models;
using Spectre.Console;

namespace Labb4Skola
{
    internal class StaffManager
    {
        public static bool TeacherFirstNameExists(string teacherFirstName)
        {
            using (var schoolContext = new SkolaContext())
            {
                var teacherQuery = from teacher in schoolContext.Personals
                                   where teacher.Fornamn == teacherFirstName && teacher.Befattning == "Lärare"
                                   select teacher;

                return teacherQuery.Any();
            }
        }

        public static bool TeacherExists(string teacherFirstName, string teacherLastName)
        {
            using (var schoolContext = new SkolaContext())
            {
                var teacherQuery = from teacher in schoolContext.Personals
                                   where teacher.Fornamn == teacherFirstName && teacher.Efternamn == teacherLastName && teacher.Befattning == "Lärare"
                                   select teacher;

                return teacherQuery.Any();
            }
        }

        public static void ShowStaff(string staffPosition = "")
        {
            using (var schoolContext = new SkolaContext())
            {
                var query = from staff in schoolContext.Personals
                            select staff;

                if (!string.IsNullOrWhiteSpace(staffPosition))
                {
                    staffPosition = staffPosition.Trim();

                    query = from staff in query
                            where staff.Befattning == staffPosition
                            select staff;
                }

                var staffList = query.ToList();

                if (staffList.Count == 0)
                {
                    AnsiConsole.MarkupLine("[#EBCB8B]Det finns ingen personal att visa.[/]");
                    return;
                }

                var table = new Table()
                    .SquareBorder()
                    .BorderColor(new Color(99, 119, 145))
                    .Expand();

                table.AddColumn(new TableColumn("[#76A8FF]Id[/]").RightAligned());
                table.AddColumn("[#76A8FF]Förnamn[/]");
                table.AddColumn("[#76A8FF]Efternamn[/]");
                table.AddColumn("[#76A8FF]Befattning[/]");

                foreach (var staff in staffList)
                {
                    table.AddRow(
                        staff.PersonalId.ToString(),
                        Markup.Escape(staff.Fornamn),
                        Markup.Escape(staff.Efternamn),
                        Markup.Escape(staff.Befattning));
                }

                AnsiConsole.Write(table);
            }
        }

        public static void AddStaff(string staffFirstName, string staffLastName, string staffPosition)
        {
            using (var schoolContext = new SkolaContext())
            {
                var staffIds = from staff in schoolContext.Personals
                               select staff.PersonalId;

                int nextStaffId = 1;

                if (staffIds.Any())
                {
                    nextStaffId = staffIds.Max() + 1;
                }

                var newStaff = new Personal();

                newStaff.PersonalId = nextStaffId;

                newStaff.Fornamn = staffFirstName;

                newStaff.Efternamn = staffLastName;

                newStaff.Befattning = staffPosition;

                schoolContext.Personals.Add(newStaff);
                schoolContext.SaveChanges();
            }
        }

        public static void ShowTeachersPerDepartment()
        {
            using (var schoolContext = new SkolaContext())
            {
                var departments = schoolContext.Avdelningars.ToList();

                var table = new Table()
                    .SquareBorder()
                    .BorderColor(new Color(99, 119, 145))
                    .Expand();

                table.AddColumn("[#76A8FF]Avdelning[/]");
                table.AddColumn(new TableColumn("[#76A8FF]Antal lärare[/]").RightAligned());

                bool hasDepartments = false;

                foreach (var department in departments)
                {
                    int teacherCount = schoolContext.Personals.Count(p => p.Avdelning == department.AvdelningId && p.Befattning == "Lärare");

                    var departmentName = department.Avdelningsnamn;

                    if (string.IsNullOrWhiteSpace(departmentName))
                    {
                        departmentName = "Avdelning utan namn";
                    }

                    table.AddRow(
                        Markup.Escape(departmentName),
                        teacherCount.ToString());

                    hasDepartments = true;
                }

                if (!hasDepartments)
                {
                    AnsiConsole.MarkupLine("[#EBCB8B]Det finns inga avdelningar att visa.[/]");
                    return;
                }

                AnsiConsole.Write(table);
            }
        }
    }
}