using Labb4Skola.Models;
using Spectre.Console;

namespace Labb4Skola
{
    internal class CourseManager
    {
        public static void ShowActiveCourses()
        {
            using var schoolContext = new SkolaContext();

            var courseStatusQuery = from course in schoolContext.Kursers
                                    join courseStatus in schoolContext.Statuses
                                    on course.Kursstatus equals courseStatus.StatusId
                                    where courseStatus.Statusnamn == "Aktiv"
                                    orderby course.Kursnamn
                                    select new
                                    {
                                        course.Kursnamn,
                                        courseStatus.Statusnamn
                                    };

            var courses = courseStatusQuery.ToList();

            if (courses.Count == 0)
            {
                AnsiConsole.MarkupLine("[#EBCB8B]Det finns inga aktiva kurser att visa.[/]");
                return;
            }

            var table = new Table()
                .SquareBorder()
                .BorderColor(new Color(99, 119, 145))
                .Expand();

            table.AddColumn("[#76A8FF]Kurs[/]");
            table.AddColumn("[#76A8FF]Status[/]");

            foreach (var course in courses)
            {
                table.AddRow(
                    Markup.Escape(course.Kursnamn),
                    $"[#86CAA0]{Markup.Escape(course.Statusnamn ?? "")}[/]");
            }

            AnsiConsole.Write(table);
        }
    }
}