using Spectre.Console;

namespace Labb4Skola
{
    internal class SchoolApp
    {
        public static void Run()
        {
            int menuChoice = -1;

            while (menuChoice != 0)
            {
                try
                {
                    menuChoice = Menus.StartMenu();

                    switch (menuChoice)
                    {
                        case 1:
                            Menus.StudentMenu();
                            break;

                        case 2:
                            Menus.StaffMenu();
                            break;

                        case 3:
                            Menus.CourseMenu();
                            break;

                        case 0:
                            Console.WriteLine("Applikationen avslutas.");
                            break;

                        default:
                            Console.WriteLine("Ogiltigt val. Tryck på valfri tangent.");
                            Console.ReadKey(true);
                            break;
                    }
                }
                catch (OperationCanceledException error)
                {
                    Console.WriteLine();
                    AnsiConsole.MarkupLine($"[#EBCB8B]{Markup.Escape(error.Message)}[/]");

                    if (Console.IsInputRedirected)
                    {
                        menuChoice = 0;
                    }
                    else
                    {
                        Console.WriteLine("Tryck på valfri tangent för att återgå till huvudmenyn.");
                        Console.ReadKey(true);
                        menuChoice = -1;
                    }
                }
                catch (EndOfStreamException)
                {
                    Console.WriteLine();
                    AnsiConsole.MarkupLine("[#EBCB8B]Inmatningen avslutades. Programmet stängs.[/]");
                    menuChoice = 0;
                }
                catch (Exception error)
                {
                    Console.WriteLine();
                    AnsiConsole.MarkupLine($"[#FF8585]Åtgärden kunde inte genomföras: {Markup.Escape(error.Message)}[/]");

                    if (Console.IsInputRedirected)
                    {
                        menuChoice = 0;
                    }
                    else
                    {
                        Console.WriteLine("Tryck på valfri tangent för att återgå till huvudmenyn.");
                        Console.ReadKey(true);
                        menuChoice = -1;
                    }
                }
            }
        }
    }
}