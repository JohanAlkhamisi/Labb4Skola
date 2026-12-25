using Labb4Skola.Models;
using Spectre.Console;

namespace Labb4Skola
{
    internal class StudentManager
    {
        public static List<Klasser> GetClasses()
        {
            using (var schoolContext = new SkolaContext())
            {
                var classQuery = from schoolClass in schoolContext.Klassers
                                 orderby schoolClass.Klassnamn
                                 select schoolClass;

                return classQuery.ToList();
            }
        }

        public static bool ClassExists(int classId)
        {
            using (var schoolContext = new SkolaContext())
            {
                return schoolContext.Klassers.Find(classId) != null;
            }
        }

        public static bool PersonalNumberExists(string personalNumber)
        {
            using (var schoolContext = new SkolaContext())
            {
                var studentQuery = from student in schoolContext.Elevers
                                   where student.Personnummer == personalNumber
                                   select student;

                return studentQuery.Any();
            }
        }

        public static bool StudentFirstNameExists(string studentFirstName)
        {
            using (var schoolContext = new SkolaContext())
            {
                var studentQuery = from student in schoolContext.Elevers
                                   where student.Fornamn == studentFirstName
                                   select student;

                return studentQuery.Any();
            }
        }

        public static bool StudentExists(string studentFirstName, string studentLastName)
        {
            using (var schoolContext = new SkolaContext())
            {
                var studentQuery = from student in schoolContext.Elevers
                                   where student.Fornamn == studentFirstName && student.Efternamn == studentLastName
                                   select student;

                return studentQuery.Any();
            }
        }

        public static bool IsStudentRegisteredForCourse(string studentFirstName, string studentLastName, string courseName)
        {
            using (var schoolContext = new SkolaContext())
            {
                var courseQuery = from course in schoolContext.Kursers
                                  join registration in schoolContext.Kursregistreringars
                                  on course.KursId equals registration.KursId
                                  join student in schoolContext.Elevers
                                  on registration.ElevId equals student.ElevId
                                  where course.Kursnamn == courseName && student.Fornamn == studentFirstName && student.Efternamn == studentLastName
                                  select course;

                return courseQuery.Any();
            }
        }

        public static bool StudentHasGrade(string studentFirstName, string studentLastName, string courseName)
        {
            using (var schoolContext = new SkolaContext())
            {
                var gradeQuery = from studentGrade in schoolContext.ElevBetygs
                                 join student in schoolContext.Elevers
                                 on studentGrade.ElevId equals student.ElevId
                                 join course in schoolContext.Kursers
                                 on studentGrade.KursId equals course.KursId
                                 where student.Fornamn == studentFirstName && student.Efternamn == studentLastName && course.Kursnamn == courseName
                                 select studentGrade;

                return gradeQuery.Any();
            }
        }

        public static bool GradeExists(string gradeValue)
        {
            using (var schoolContext = new SkolaContext())
            {
                var gradeQuery = from grade in schoolContext.Betygs
                                 where grade.Betygsvarde == gradeValue
                                 select grade;

                return gradeQuery.Any();
            }
        }

        public static void ShowAllStudents(int sortBy = 0, int sortOrder = 1)
        {
            using (var schoolContext = new SkolaContext())
            {
                var query = from student in schoolContext.Elevers
                            select student;

                if (sortBy == 1 && sortOrder == 1)
                {
                    query = from student in query
                            orderby student.Fornamn ascending
                            select student;
                }
                else if (sortBy == 1 && sortOrder == 2)
                {
                    query = from student in query
                            orderby student.Fornamn descending
                            select student;
                }
                else if (sortBy == 2 && sortOrder == 1)
                {
                    query = from student in query
                            orderby student.Efternamn ascending
                            select student;
                }
                else if (sortBy == 2 && sortOrder == 2)
                {
                    query = from student in query
                            orderby student.Efternamn descending
                            select student;
                }

                var students = query.ToList();

                if (students.Count == 0)
                {
                    AnsiConsole.MarkupLine("[#EBCB8B]Det finns inga elever registrerade.[/]");
                    return;
                }

                var table = new Table()
                    .SquareBorder()
                    .BorderColor(new Color(99, 119, 145))
                    .Expand();

                table.AddColumn("[#76A8FF]Förnamn[/]");
                table.AddColumn("[#76A8FF]Efternamn[/]");

                foreach (var student in students)
                {
                    table.AddRow(
                        Markup.Escape(student.Fornamn),
                        Markup.Escape(student.Efternamn));
                }

                AnsiConsole.Write(table);
            }
        }

        public static void ShowStudentsByClass(int classId)
        {
            using (var schoolContext = new SkolaContext())
            {
                var classQuery = from schoolClass in schoolContext.Klassers
                                 where schoolClass.KlassId == classId
                                 select schoolClass.Klassnamn;

                var className = classQuery.FirstOrDefault();

                if (className == null)
                {
                    AnsiConsole.MarkupLine("[#FF8585]Klassen kunde inte hittas.[/]");
                    return;
                }

                var query = from student in schoolContext.Elevers
                            where student.KlassId == classId
                            select student;

                var students = query.ToList();

                if (students.Count == 0)
                {
                    AnsiConsole.MarkupLine("[#EBCB8B]Det finns inga elever registrerade i den valda klassen.[/]");
                    return;
                }

                var table = new Table()
                    .SquareBorder()
                    .BorderColor(new Color(99, 119, 145))
                    .Expand();

                table.AddColumn("[#76A8FF]Förnamn[/]");
                table.AddColumn("[#76A8FF]Efternamn[/]");
                table.AddColumn("[#76A8FF]Klass[/]");

                foreach (var student in students)
                {
                    table.AddRow(
                        Markup.Escape(student.Fornamn),
                        Markup.Escape(student.Efternamn),
                        Markup.Escape(className));
                }

                AnsiConsole.Write(table);
            }
        }

        public static void AddStudent(string firstName, string lastName, string personalNumber, int klassId)
        {
            using (var schoolContext = new SkolaContext())
            {
                var studentIds = from student in schoolContext.Elevers
                                 select student.ElevId;

                int nextStudentId = 1;

                if (studentIds.Any())
                {
                    nextStudentId = studentIds.Max() + 1;
                }

                var newStudent = new Elever();

                newStudent.ElevId = nextStudentId;

                newStudent.Fornamn = firstName;

                newStudent.Efternamn = lastName;

                newStudent.Personnummer = personalNumber;

                newStudent.KlassId = klassId;

                schoolContext.Elevers.Add(newStudent);
                schoolContext.SaveChanges();
            }
        }

        public static void ShowAllStudentDetails()
        {
            using (var schoolContext = new SkolaContext())
            {
                var students = schoolContext.Elevers.ToList();

                if (students.Count == 0)
                {
                    AnsiConsole.MarkupLine("[#EBCB8B]Det finns inga elever registrerade.[/]");
                    return;
                }

                var table = new Table()
                    .SquareBorder()
                    .BorderColor(new Color(99, 119, 145))
                    .ShowRowSeparators()
                    .Expand();

                table.AddColumn("[#76A8FF]Elev[/]");
                table.AddColumn("[#76A8FF]Klass[/]");
                table.AddColumn("[#76A8FF]Kurs[/]");
                table.AddColumn("[#76A8FF]Betyg[/]");

                foreach (var student in students)
                {
                    var studentCourseQuery = from registration in schoolContext.Kursregistreringars
                                             where registration.ElevId == student.ElevId
                                             join course in schoolContext.Kursers
                                             on registration.KursId equals course.KursId
                                             orderby course.Kursnamn
                                             select course;

                    var studentCourses = studentCourseQuery.ToList();

                    var studentClassQuery = from schoolClass in schoolContext.Klassers
                                            where schoolClass.KlassId == student.KlassId
                                            select schoolClass.Klassnamn;

                    var className = string.Join(", ", studentClassQuery);

                    if (string.IsNullOrWhiteSpace(className))
                    {
                        className = "Klass saknas";
                    }

                    if (studentCourses.Count == 0)
                    {
                        table.AddRow(
                            Markup.Escape(student.Fornamn + " " + student.Efternamn),
                            Markup.Escape(className),
                            "[#EBCB8B]Ingen kursregistrering[/]",
                            "[#ADBBD0]Ej aktuellt[/]");
                    }
                    else
                    {
                        foreach (var course in studentCourses)
                        {
                            var gradeQuery = from grade in schoolContext.ElevBetygs
                                             where grade.ElevId == student.ElevId && grade.KursId == course.KursId
                                             join betyg in schoolContext.Betygs
                                             on grade.BetygId equals betyg.BetygId
                                             select betyg.Betygsvarde;

                            var gradeValue = gradeQuery.FirstOrDefault();

                            string gradeText;

                            if (gradeValue == null)
                            {
                                gradeText = "[#EBCB8B]Ej betygsatt[/]";
                            }
                            else
                            {
                                gradeText = Markup.Escape(gradeValue);
                            }

                            table.AddRow(
                                Markup.Escape(student.Fornamn + " " + student.Efternamn),
                                Markup.Escape(className),
                                Markup.Escape(course.Kursnamn),
                                gradeText);
                        }
                    }
                }

                AnsiConsole.Write(table);
            }
        }

        public static void SetStudentGrade(string studentFirstName, string studentLastName, string courseName, string teacherFirstName, string teacherLastName, string gradeValue, DateOnly gradeDate)
        {
            try
            {
                using var schoolContext = new SkolaContext();

                var studentQuery = from student in schoolContext.Elevers
                                   where student.Fornamn == studentFirstName && student.Efternamn == studentLastName
                                   select student;

                if (studentQuery.Count() > 1)
                {
                    AnsiConsole.MarkupLine("[#EBCB8B]Flera elever har samma namn. Betyget kunde därför inte registreras.[/]");
                    return;
                }

                var selectedStudent = studentQuery.FirstOrDefault();

                var studentGradeIds = from studentGrade in schoolContext.ElevBetygs
                                      select studentGrade.ElevBetygId;

                int nextStudentGradeId = 1;

                if (studentGradeIds.Any())
                {
                    nextStudentGradeId = studentGradeIds.Max() + 1;
                }

                var courseGradeQuery = from course in schoolContext.Kursers
                                       where course.Kursnamn == courseName
                                       select course;

                if (courseGradeQuery.Count() > 1)
                {
                    AnsiConsole.MarkupLine("[#EBCB8B]Flera kurser har samma namn. Betyget kunde därför inte registreras.[/]");
                    return;
                }

                var selectedCourseGrade = courseGradeQuery.FirstOrDefault();

                var teacherGradeQuery = from teacher in schoolContext.Personals
                                        where teacher.Fornamn == teacherFirstName && teacher.Efternamn == teacherLastName && teacher.Befattning == "Lärare"
                                        select teacher;

                if (teacherGradeQuery.Count() > 1)
                {
                    AnsiConsole.MarkupLine("[#EBCB8B]Flera lärare har samma namn. Betyget kunde därför inte registreras.[/]");
                    return;
                }

                var selectedTeacherGrade = teacherGradeQuery.FirstOrDefault();

                var gradeQuery = from grade in schoolContext.Betygs
                                 where grade.Betygsvarde == gradeValue
                                 select grade;

                var selectedGrade = gradeQuery.FirstOrDefault();

                if (selectedStudent == null || selectedCourseGrade == null || selectedTeacherGrade == null || selectedGrade == null)
                {
                    AnsiConsole.MarkupLine("[#FF8585]Eleven, kursen, läraren eller betyget kunde inte hittas. Kontrollera uppgifterna.[/]");
                    return;
                }

                var registrationQuery = from registration in schoolContext.Kursregistreringars
                                        where registration.ElevId == selectedStudent.ElevId && registration.KursId == selectedCourseGrade.KursId
                                        select registration;

                var selectedRegistration = registrationQuery.FirstOrDefault();

                if (selectedRegistration == null)
                {
                    AnsiConsole.MarkupLine("[#FF8585]Eleven är inte registrerad på den valda kursen.[/]");
                    return;
                }

                var existingGradeQuery = from studentGrade in schoolContext.ElevBetygs
                                         where studentGrade.ElevId == selectedStudent.ElevId && studentGrade.KursId == selectedCourseGrade.KursId
                                         select studentGrade;

                var existingGrade = existingGradeQuery.FirstOrDefault();

                if (existingGrade != null)
                {
                    AnsiConsole.MarkupLine("[#EBCB8B]Eleven har redan ett registrerat betyg i den här kursen.[/]");
                    return;
                }

                var newGrade = new ElevBetyg
                {
                    ElevBetygId = nextStudentGradeId,
                    ElevId = selectedStudent.ElevId,
                    KursId = selectedCourseGrade.KursId,
                    LarareId = selectedTeacherGrade.PersonalId,
                    BetygId = selectedGrade.BetygId,
                    Betygsdatum = gradeDate
                };

                schoolContext.ElevBetygs.Add(newGrade);
                schoolContext.SaveChanges();

                AnsiConsole.MarkupLine("[#86CAA0]Betyget har registrerats.[/]");
            }
            catch (Exception error)
            {
                AnsiConsole.MarkupLine($"[#FF8585]Betyget kunde inte registreras: {Markup.Escape(error.Message)}[/]");

                if (error.InnerException != null)
                {
                    AnsiConsole.MarkupLine($"[#FF8585]Detaljer: {Markup.Escape(error.InnerException.Message)}[/]");
                }
            }
        }
    }
}