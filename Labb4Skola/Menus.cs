using Labb4Skola.Models;
using Spectre.Console;
using System.Text;

namespace Labb4Skola
{
    internal class Menus
    {
        public static void ShowLogo()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();
            Console.WriteLine();

            if (AnsiConsole.Profile.Width < 70)
            {
                AnsiConsole.MarkupLine("[#76A8FF]CHASCORE[/]");
                return;
            }

            AnsiConsole.MarkupLine("[#EAF0F6] ██████╗██╗  ██╗ █████╗ ███████╗ ██████╗ ██████╗ ██████╗ ███████╗[/]");
            AnsiConsole.MarkupLine("[#EAF0F6]██╔════╝██║  ██║██╔══██╗██╔════╝██╔════╝██╔═══██╗██╔══██╗██╔════╝[/]");
            AnsiConsole.MarkupLine("[#EAF0F6]██║     ███████║███████║███████╗██║     ██║   ██║██████╔╝█████╗  [/]");

            AnsiConsole.MarkupLine("[#76A8FF]██║     ██╔══██║██╔══██║╚════██║██║     ██║   ██║██╔══██╗██╔══╝  [/]");
            AnsiConsole.MarkupLine("[#76A8FF]╚██████╗██║  ██║██║  ██║███████║╚██████╗╚██████╔╝██║  ██║███████╗[/]");
            AnsiConsole.MarkupLine("[#76A8FF] ╚═════╝╚═╝  ╚═╝╚═╝  ╚═╝╚══════╝ ╚═════╝ ╚═════╝ ╚═╝  ╚═╝╚══════╝[/]");

            Console.ResetColor();
        }

        public static int StartMenu()
        {
            ShowPageHeader("V Ä L K O M M E N", "Chas Academys skoldatabas");

            AnsiConsole.MarkupLine("[#ADBBD0]Använd piltangenterna för att välja och enter för att bekräfta.[/]");
            Console.WriteLine();

            string selectedOption = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[#76A8FF]Huvudmeny[/]")
                    .HighlightStyle(Style.Parse("#EAF0F6 on #243955"))
                    .AddChoices(
                        "Elever",
                        "Personal",
                        "Kurser",
                        "Avsluta programmet"));

            if (selectedOption == "Elever")
            {
                return 1;
            }

            if (selectedOption == "Personal")
            {
                return 2;
            }

            if (selectedOption == "Kurser")
            {
                return 3;
            }

            return 0;
        }

        public static void StudentMenu()
        {
            int menuChoice = -1;

            while (menuChoice != 0)
            {
                ShowPageHeader("Elever", "Huvudmeny / Elever");

                AnsiConsole.MarkupLine("[#ADBBD0]Använd piltangenterna för att välja och enter för att bekräfta.[/]");
                Console.WriteLine();

                string selectedOption = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[#76A8FF]Välj ett alternativ[/]")
                        .HighlightStyle(Style.Parse("#EAF0F6 on #243955"))
                        .AddChoices(
                            "Visa alla elever",
                            "Visa elever i en klass",
                            "Visa klass, kurser och betyg",
                            "Registrera en ny elev",
                            "Registrera betyg för en elev",
                            "Tillbaka till huvudmenyn"));

                if (selectedOption == "Visa alla elever")
                {
                    menuChoice = 1;
                }
                else if (selectedOption == "Visa elever i en klass")
                {
                    menuChoice = 2;
                }
                else if (selectedOption == "Visa klass, kurser och betyg")
                {
                    menuChoice = 4;
                }
                else if (selectedOption == "Registrera en ny elev")
                {
                    menuChoice = 3;
                }
                else if (selectedOption == "Registrera betyg för en elev")
                {
                    menuChoice = 5;
                }
                else
                {
                    menuChoice = 0;
                }

                switch (menuChoice)
                {
                    case 1:
                        {
                            ShowPageHeader("Alla elever", "Huvudmeny / Elever / Alla elever");

                            string selectedSortBy = AnsiConsole.Prompt(
                                new SelectionPrompt<string>()
                                    .Title("[#76A8FF]Sortera efter[/]")
                                    .HighlightStyle(Style.Parse("#EAF0F6 on #243955"))
                                    .AddChoices(
                                        "Förnamn",
                                        "Efternamn",
                                        "Utan sortering"));

                            int sortBy = 0;

                            if (selectedSortBy == "Förnamn")
                            {
                                sortBy = 1;
                            }
                            else if (selectedSortBy == "Efternamn")
                            {
                                sortBy = 2;
                            }

                            int sortOrder = 1;

                            if (sortBy != 0)
                            {
                                Console.WriteLine();

                                string selectedSortOrder = AnsiConsole.Prompt(
                                    new SelectionPrompt<string>()
                                        .Title("[#76A8FF]Välj sorteringsordning[/]")
                                        .HighlightStyle(Style.Parse("#EAF0F6 on #243955"))
                                        .AddChoices(
                                            "Stigande, A till Ö",
                                            "Fallande, Ö till A"));

                                if (selectedSortOrder == "Fallande, Ö till A")
                                {
                                    sortOrder = 2;
                                }
                            }

                            Console.WriteLine();

                            StudentManager.ShowAllStudents(sortBy, sortOrder);

                            WaitForReturn("elevmenyn");

                            break;
                        }

                    case 2:
                        {
                            ShowPageHeader("Elever i en klass", "Huvudmeny / Elever / Klass");

                            var classes = StudentManager.GetClasses();

                            if (classes.Count == 0)
                            {
                                AnsiConsole.MarkupLine("[#EBCB8B]Det finns inga klasser att välja mellan.[/]");
                                WaitForReturn("elevmenyn");
                                break;
                            }

                            var selectedClass = AnsiConsole.Prompt(
                                new SelectionPrompt<Klasser>()
                                    .Title("[#76A8FF]Välj klass[/]")
                                    .PageSize(10)
                                    .MoreChoicesText("[#ADBBD0]Använd piltangenterna för att se fler klasser.[/]")
                                    .HighlightStyle(Style.Parse("#EAF0F6 on #243955"))
                                    .UseConverter(GetClassName)
                                    .AddChoices(classes));

                            Console.WriteLine();

                            StudentManager.ShowStudentsByClass(selectedClass.KlassId);

                            WaitForReturn("elevmenyn");

                            break;
                        }

                    case 3:
                        {
                            ShowPageHeader("Registrera ny elev", "Huvudmeny / Elever / Registrera elev");

                            var classes = StudentManager.GetClasses();

                            if (classes.Count == 0)
                            {
                                AnsiConsole.MarkupLine("[#EBCB8B]Det finns inga klasser att välja mellan.[/]");
                                WaitForReturn("elevmenyn");
                                break;
                            }

                            var firstName = ReadRequiredText("Ange elevens förnamn", 50);

                            Console.WriteLine();

                            var lastName = ReadRequiredText("Ange elevens efternamn", 50);

                            Console.WriteLine();

                            string personalNumber;
                            bool personalNumberExists;

                            do
                            {
                                personalNumber = ReadRequiredText("Ange personnummer", 13);

                                personalNumberExists = StudentManager.PersonalNumberExists(personalNumber);

                                if (personalNumberExists)
                                {
                                    AnsiConsole.MarkupLine("[#FF8585]Personnumret finns redan registrerat. Ange ett annat personnummer.[/]");
                                }

                            } while (personalNumberExists);

                            Console.WriteLine();

                            var selectedClass = AnsiConsole.Prompt(
                                new SelectionPrompt<Klasser>()
                                    .Title("[#76A8FF]Välj elevens klass[/]")
                                    .PageSize(10)
                                    .MoreChoicesText("[#ADBBD0]Använd piltangenterna för att se fler klasser.[/]")
                                    .HighlightStyle(Style.Parse("#EAF0F6 on #243955"))
                                    .UseConverter(GetClassName)
                                    .AddChoices(classes));

                            int classId = selectedClass.KlassId;

                            Console.WriteLine();

                            StudentManager.AddStudent(firstName, lastName, personalNumber, classId);

                            AnsiConsole.MarkupLine("[#86CAA0]Eleven har registrerats.[/]");

                            WaitForReturn("elevmenyn");

                            break;
                        }

                    case 4:
                        {
                            ShowPageHeader("Klass, kurser och betyg", "Huvudmeny / Elever / Elevinformation");

                            StudentManager.ShowAllStudentDetails();

                            WaitForReturn("elevmenyn");

                            break;
                        }

                    case 5:
                        {
                            ShowPageHeader("Registrera betyg", "Huvudmeny / Elever / Registrera betyg");

                            string studentFirstName;
                            bool studentFirstNameExists;

                            do
                            {
                                studentFirstName = ReadRequiredText("Ange elevens förnamn", 50);

                                studentFirstNameExists = StudentManager.StudentFirstNameExists(studentFirstName);

                                if (!studentFirstNameExists)
                                {
                                    AnsiConsole.MarkupLine("[#FF8585]Ingen elev med det förnamnet hittades. Försök igen.[/]");
                                }

                            } while (!studentFirstNameExists);

                            Console.WriteLine();

                            string studentLastName;
                            bool studentExists;

                            do
                            {
                                studentLastName = ReadRequiredText("Ange elevens efternamn", 50);

                                studentExists = StudentManager.StudentExists(studentFirstName, studentLastName);

                                if (!studentExists)
                                {
                                    AnsiConsole.MarkupLine("[#FF8585]Ingen elev med det förnamnet och efternamnet hittades. Ange efternamnet igen.[/]");
                                }

                            } while (!studentExists);

                            Console.WriteLine();

                            string courseName;
                            bool courseExists;

                            do
                            {
                                courseName = ReadRequiredText("Ange kursens namn", 50);

                                courseExists = StudentManager.IsStudentRegisteredForCourse(studentFirstName, studentLastName, courseName);

                                if (!courseExists)
                                {
                                    AnsiConsole.MarkupLine("[#FF8585]Eleven är inte registrerad på en kurs med det namnet. Ange kursnamnet igen.[/]");
                                }

                            } while (!courseExists);

                            if (StudentManager.StudentHasGrade(studentFirstName, studentLastName, courseName))
                            {
                                Console.WriteLine();
                                AnsiConsole.MarkupLine("[#EBCB8B]Eleven har redan ett registrerat betyg i den här kursen.[/]");
                                WaitForReturn("elevmenyn");
                                break;
                            }

                            Console.WriteLine();

                            string teacherFirstName;
                            bool teacherFirstNameExists;

                            do
                            {
                                teacherFirstName = ReadRequiredText("Ange lärarens förnamn", 50);

                                teacherFirstNameExists = StaffManager.TeacherFirstNameExists(teacherFirstName);

                                if (!teacherFirstNameExists)
                                {
                                    AnsiConsole.MarkupLine("[#FF8585]Ingen lärare med det förnamnet hittades. Försök igen.[/]");
                                }

                            } while (!teacherFirstNameExists);

                            Console.WriteLine();

                            string teacherLastName;
                            bool teacherExists;

                            do
                            {
                                teacherLastName = ReadRequiredText("Ange lärarens efternamn", 50);

                                teacherExists = StaffManager.TeacherExists(teacherFirstName, teacherLastName);

                                if (!teacherExists)
                                {
                                    AnsiConsole.MarkupLine("[#FF8585]Ingen lärare med det förnamnet och efternamnet hittades. Ange efternamnet igen.[/]");
                                }

                            } while (!teacherExists);

                            Console.WriteLine();

                            string gradeValue;
                            bool gradeExists;

                            do
                            {
                                gradeValue = AnsiConsole.Prompt(
                                    new SelectionPrompt<string>()
                                        .Title("[#76A8FF]Välj elevens betyg[/]")
                                        .HighlightStyle(Style.Parse("#EAF0F6 on #243955"))
                                        .AddChoices("A", "B", "C", "D", "E", "F"));

                                gradeExists = StudentManager.GradeExists(gradeValue);

                                if (!gradeExists)
                                {
                                    AnsiConsole.MarkupLine("[#FF8585]Det valda betyget saknas i databasen. Välj ett annat betyg.[/]");
                                }

                            } while (!gradeExists);

                            Console.WriteLine();

                            DateOnly gradeDate = DateOnly.FromDateTime(DateTime.Today);
                            bool isChoosingDate = true;

                            while (isChoosingDate)
                            {
                                string selectedDateOption = AnsiConsole.Prompt(
                                    new SelectionPrompt<string>()
                                        .Title("[#76A8FF]Välj datum för betygsättningen[/]")
                                        .HighlightStyle(Style.Parse("#EAF0F6 on #243955"))
                                        .AddChoices(
                                            "Registrera med dagens datum",
                                            "Registrera med ett annat datum"));

                                int dateChoice = 1;

                                if (selectedDateOption == "Registrera med ett annat datum")
                                {
                                    dateChoice = 2;
                                }

                                switch (dateChoice)
                                {
                                    case 1:
                                        {
                                            gradeDate = DateOnly.FromDateTime(DateTime.Today);
                                            isChoosingDate = false;
                                            break;
                                        }

                                    case 2:
                                        {
                                            Console.WriteLine();

                                            int year = ReadRequiredNumber("Ange år (2020 till 2027)", 2020, 2027);

                                            Console.WriteLine();

                                            int month = ReadRequiredNumber("Ange månad (1 till 12)", 1, 12);

                                            int daysInMonth = DateTime.DaysInMonth(year, month);

                                            Console.WriteLine();

                                            int day = ReadRequiredNumber($"Ange dag (1 till {daysInMonth})", 1, daysInMonth);

                                            gradeDate = new DateOnly(year, month, day);
                                            isChoosingDate = false;
                                            break;
                                        }
                                }
                            }

                            Console.WriteLine();

                            AnsiConsole.MarkupLine($"[#ADBBD0]Datum för betygsättningen: {gradeDate:yyyy-MM-dd}[/]");

                            Console.WriteLine();

                            StudentManager.SetStudentGrade(studentFirstName, studentLastName, courseName, teacherFirstName, teacherLastName, gradeValue, gradeDate);

                            WaitForReturn("elevmenyn");

                            break;
                        }

                    case 0:
                        break;

                    default:
                        {
                            AnsiConsole.MarkupLine("[#FF8585]Valet kunde inte hanteras.[/]");
                            WaitForReturn("elevmenyn");
                            break;
                        }
                }
            }
        }

        public static void StaffMenu()
        {
            int menuChoice = -1;

            while (menuChoice != 0)
            {
                ShowPageHeader("Personal", "Huvudmeny / Personal");

                AnsiConsole.MarkupLine("[#ADBBD0]Använd piltangenterna för att välja och enter för att bekräfta.[/]");
                Console.WriteLine();

                string selectedOption = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[#76A8FF]Välj ett alternativ[/]")
                        .HighlightStyle(Style.Parse("#EAF0F6 on #243955"))
                        .AddChoices(
                            "Visa personal",
                            "Visa antal lärare per avdelning",
                            "Registrera ny personal",
                            "Tillbaka till huvudmenyn"));

                if (selectedOption == "Visa personal")
                {
                    menuChoice = 1;
                }
                else if (selectedOption == "Visa antal lärare per avdelning")
                {
                    menuChoice = 2;
                }
                else if (selectedOption == "Registrera ny personal")
                {
                    menuChoice = 3;
                }
                else
                {
                    menuChoice = 0;
                }

                switch (menuChoice)
                {
                    case 1:
                        {
                            ShowPageHeader("Visa personal", "Huvudmeny / Personal / Visa personal");

                            string selectedPosition = AnsiConsole.Prompt(
                                new SelectionPrompt<string>()
                                    .Title("[#76A8FF]Välj befattning[/]")
                                    .HighlightStyle(Style.Parse("#EAF0F6 on #243955"))
                                    .AddChoices(
                                        "Alla befattningar",
                                        "Lärare",
                                        "Administratör",
                                        "Rektor",
                                        "Vaktmästare",
                                        "Annan befattning"));

                            Console.WriteLine();

                            if (selectedPosition == "Alla befattningar")
                            {
                                StaffManager.ShowStaff();
                            }
                            else
                            {
                                string staffPosition = selectedPosition;

                                if (selectedPosition == "Annan befattning")
                                {
                                    staffPosition = ReadRequiredText("Ange befattning", 50);
                                    Console.WriteLine();
                                }

                                StaffManager.ShowStaff(staffPosition);
                            }

                            break;
                        }

                    case 2:
                        {
                            ShowPageHeader("Lärare per avdelning", "Huvudmeny / Personal / Lärare per avdelning");

                            StaffManager.ShowTeachersPerDepartment();

                            break;
                        }

                    case 3:
                        {
                            ShowPageHeader("Registrera ny personal", "Huvudmeny / Personal / Registrera personal");

                            var staffFirstName = ReadRequiredText("Ange förnamn", 50);

                            Console.WriteLine();

                            var staffLastName = ReadRequiredText("Ange efternamn", 50);

                            Console.WriteLine();

                            var staffPosition = ReadRequiredText("Ange befattning", 50);

                            Console.WriteLine();

                            StaffManager.AddStaff(staffFirstName, staffLastName, staffPosition);

                            AnsiConsole.MarkupLine("[#86CAA0]Den anställda har registrerats.[/]");

                            break;
                        }

                    case 0:
                        break;

                    default:
                        AnsiConsole.MarkupLine("[#FF8585]Valet kunde inte hanteras.[/]");
                        break;
                }

                if (menuChoice != 0)
                {
                    WaitForReturn("personalmenyn");
                }
            }
        }

        public static void CourseMenu()
        {
            int menuChoice = -1;

            while (menuChoice != 0)
            {
                ShowPageHeader("Kurser", "Huvudmeny / Kurser");

                AnsiConsole.MarkupLine("[#ADBBD0]Använd piltangenterna för att välja och enter för att bekräfta.[/]");
                Console.WriteLine();

                string selectedOption = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[#76A8FF]Välj ett alternativ[/]")
                        .HighlightStyle(Style.Parse("#EAF0F6 on #243955"))
                        .AddChoices(
                            "Visa aktiva kurser",
                            "Tillbaka till huvudmenyn"));

                if (selectedOption == "Visa aktiva kurser")
                {
                    menuChoice = 1;
                }
                else
                {
                    menuChoice = 0;
                }

                switch (menuChoice)
                {
                    case 1:
                        {
                            ShowPageHeader("Aktiva kurser", "Huvudmeny / Kurser / Aktiva kurser");

                            CourseManager.ShowActiveCourses();

                            break;
                        }

                    case 0:
                        break;

                    default:
                        AnsiConsole.MarkupLine("[#FF8585]Valet kunde inte hanteras.[/]");
                        break;
                }

                if (menuChoice != 0)
                {
                    WaitForReturn("kursmenyn");
                }
            }
        }

        private static void ShowPageHeader(string title, string navigationPath)
        {
            ShowLogo();
            Console.WriteLine();

            AnsiConsole.MarkupLine($"[#ADBBD0]{Markup.Escape(navigationPath)}[/]");
            Console.WriteLine();

            var panel = new Panel($"[#76A8FF]{Markup.Escape(title)}[/]")
                .SquareBorder()
                .BorderColor(new Color(99, 119, 145))
                .Padding(1, 0)
                .Expand();

            AnsiConsole.Write(panel);

            Console.WriteLine();

            if (title.StartsWith("Registrera"))
            {
                AnsiConsole.MarkupLine("[#ADBBD0]Ange 0 i ett textfält för att avbryta och återgå till huvudmenyn.[/]");
                Console.WriteLine();
            }
        }

        private static string GetClassName(Klasser schoolClass)
        {
            return Markup.Escape(schoolClass.Klassnamn);
        }

        private static string ReadRequiredText(string prompt, int maxLength)
        {
            AnsiConsole.MarkupLine($"[#76A8FF]{Markup.Escape(prompt)}[/]");
            Console.Write("> ");

            var input = Console.ReadLine();

            if (input == null)
            {
                throw new EndOfStreamException("Inmatningen avslutades.");
            }

            if (input.Trim() == "0")
            {
                throw new OperationCanceledException("Registreringen har avbrutits.");
            }

            while (string.IsNullOrWhiteSpace(input) || input.Trim().Length > maxLength)
            {
                if (string.IsNullOrWhiteSpace(input))
                {
                    AnsiConsole.MarkupLine("[#FF8585]Fältet får inte vara tomt. Försök igen.[/]");
                }
                else
                {
                    AnsiConsole.MarkupLine($"[#FF8585]Ange högst {maxLength} tecken. Försök igen.[/]");
                }

                Console.Write("> ");
                input = Console.ReadLine();

                if (input == null)
                {
                    throw new EndOfStreamException("Inmatningen avslutades.");
                }

                if (input.Trim() == "0")
                {
                    throw new OperationCanceledException("Registreringen har avbrutits.");
                }
            }

            return input.Trim();
        }

        private static int ReadRequiredNumber(string prompt, int minimum, int maximum)
        {
            string input = ReadRequiredText(prompt, 11);
            int number;

            while (!int.TryParse(input, out number) || number < minimum || number > maximum)
            {
                AnsiConsole.MarkupLine($"[#FF8585]Ange ett heltal mellan {minimum} och {maximum}.[/]");
                input = ReadRequiredText(prompt, 11);
            }

            return number;
        }

        private static void WaitForReturn(string menuName)
        {
            Console.WriteLine();

            AnsiConsole.MarkupLine($"[#ADBBD0]Tryck på valfri tangent för att återgå till {Markup.Escape(menuName)}.[/]");

            Console.ReadKey(true);
        }
    }
}