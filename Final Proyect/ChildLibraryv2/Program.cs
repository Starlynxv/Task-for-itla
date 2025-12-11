using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

// Capas propias
using ChildLibraryv2.Data;
using ChildLibraryv2.Services;
using ChildLibraryv2.Models;

namespace ChildLibraryv2
{
    internal class Program
    {

        private static readonly string CONNECTION_STRING =
            "Server=DESKTOP-9DV3MF8\\SQLEXPRESS;Database=ChildLibraryDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

        // ============================
        //  BANNER PRINCIPAL
        // ============================
        static void ShowBanner()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine(@"
  ██████╗██╗  ██╗██╗██╗     ██████╗ ██╗     ██╗██████╗ 
 ██╔════╝██║  ██║██║██║     ██╔══██╗██║     ██║██╔══██╗
 ██║     ███████║██║██║     ██████╔╝██║     ██║██║  ██║
 ██║     ██╔══██║██║██║     ██╔══██╗██║     ██║██║  ██║
 ╚██████╗██║  ██║██║███████╗██║  ██║███████╗██║██████╔╝
  ╚═════╝╚═╝  ╚═╝╚═╝╚══════╝╚═╝  ╚═╝╚══════╝╚═╝╚═════╝ 
                       CHILDLIBRARY SYSTEM
               Gestión Inteligente de Biblioteca Infantil
");

            Console.ForegroundColor = ConsoleColor.White;
        }

        static async Task Main(string[] args)
        {
            Console.Title = "Child Library - Console App";
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();

            // Mostrar banner al iniciar
            ShowBanner();
            Console.WriteLine("\nPresiona cualquier tecla para continuar...");
            Console.ReadKey();

            await RunLoginLoop();
        }

        // =========================================================
        //  HEADER / ESTILO CONSOLA
        // =========================================================

        static void PrintHeader()
        {

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=========================================");
            Console.WriteLine("        CHILD LIBRARY MANAGEMENT         ");
            Console.WriteLine("=========================================\n");
            Console.ForegroundColor = ConsoleColor.White;
        }

        static void PrintTitle(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"--- {message} ---\n");
            Console.ForegroundColor = ConsoleColor.White;
        }

        static void PrintInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[INFO] {message}");
            Console.ForegroundColor = ConsoleColor.White;
        }

        static void PrintSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n[SUCCESS] {message}");
            Console.ForegroundColor = ConsoleColor.White;
        }

        static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[ERROR] {message}");
            Console.ForegroundColor = ConsoleColor.White;
        }

        // =========================================================
        //  MENÚ DE AUTENTICACIÓN (LOGIN / REGISTER / EXIT)
        // =========================================================
        static async Task RunLoginLoop()
        {
            var optionsBuilder = new DbContextOptionsBuilder<LibraryContext>();
            optionsBuilder.UseSqlServer(CONNECTION_STRING);

            using var context = new LibraryContext(optionsBuilder.Options);
            var loginService = new LoginService(context);

            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                ShowBanner();   
                PrintTitle("AUTH MENU");


                Console.WriteLine("  [L] Login");
                Console.WriteLine("  [R] Register");
                Console.WriteLine("  [E] Exit");
                Console.Write("\nYour choice: ");

                string? choice = Console.ReadLine()?.Trim().ToUpper();
                Console.Clear();

                switch (choice)
                {
                    case "L":
                        await RunLogin(loginService);
                        break;

                    case "R":
                        await RunRegistration(loginService);
                        break;

                    case "E":
                        exit = true;
                        break;

                    default:
                        PrintHeader();
                        PrintError("Invalid option.");
                        Console.WriteLine("\nPress Enter to continue.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        // =========================================================
        //  REGISTRO DE TUTOR
        // =========================================================
        static async Task RunRegistration(LoginService loginService)
        {
            Console.Clear();
            PrintHeader();
            PrintTitle("NEW TUTOR REGISTRATION");

            Console.Write("First Name: ");
            string? firstName = Console.ReadLine();

            Console.Write("Last Name: ");
            string? lastName = Console.ReadLine();

            Console.Write("Email (Unique ID): ");
            string? email = Console.ReadLine();

            Console.Write("Phone (Use as Password): ");
            string? phone = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(phone))
            {
                PrintError("First Name, Email, and Phone are required fields.");
                Console.WriteLine("\nPress Enter to return to main menu.");
                Console.ReadLine();
                return;
            }

            PrintInfo("Registering tutor...");
            string result = await loginService.RegisterTutorAsync(
                firstName, lastName ?? "", email, phone);

            if (result.StartsWith("Success"))
            {
                PrintSuccess(result);
                PrintSuccess("You can now log in!");
            }
            else
            {
                PrintError(result);
            }

            Console.WriteLine("\nPress Enter to continue.");
            Console.ReadLine();
        }

        // =========================================================
        //  LOGIN DE TUTOR
        // =========================================================
        static async Task RunLogin(LoginService loginService)
        {
            Console.Clear();
            PrintHeader();
            PrintTitle("TUTOR LOGIN");

            Console.Write("Enter Email: ");
            string? email = Console.ReadLine();

            Console.Write("Enter Phone (Simulated Password): ");
            string? phone = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(phone))
            {
                PrintError("Email and Phone cannot be empty.");
                Console.WriteLine("\nPress Enter to return to main menu.");
                Console.ReadLine();
                return;
            }

            PrintInfo("Authenticating...");
            Tutor? authenticatedTutor =
                await loginService.AuthenticateTutorAsync(email.Trim(), phone.Trim());

            if (authenticatedTutor != null)
            {
                PrintSuccess($"SUCCESS! Welcome, {authenticatedTutor.FirstName} {authenticatedTutor.LastName}.");
                Console.WriteLine("Tutor ID: " + authenticatedTutor.TutorId);
                Console.WriteLine("\nPress any key to go to MAIN MENU.");
                Console.ReadKey();

                await RunMainMenu(authenticatedTutor);
            }
            else
            {
                PrintError("Login failed: Invalid Email or Phone number.");
                Console.WriteLine("\nPress Enter to return to main menu.");
                Console.ReadLine();
            }
        }

        // =========================================================
        //  MENÚ PRINCIPAL (CHILDREN / BOOKS / LOANS / LOGOUT)
        // =========================================================
        static async Task RunMainMenu(Tutor tutor)
        {
            var optionsBuilder = new DbContextOptionsBuilder<LibraryContext>();
            optionsBuilder.UseSqlServer(CONNECTION_STRING);

            using var context = new LibraryContext(optionsBuilder.Options);

            var loanService = new LoanService(context);
            var bookService = new BookService(context);
            var childService = new ChildService(context);

            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                PrintHeader();
                PrintTitle($"MAIN MENU | {tutor.FirstName} {tutor.LastName}");

                Console.WriteLine("  1. Children menu");
                Console.WriteLine("  2. Books menu");
                Console.WriteLine("  3. Loans menu");
                Console.WriteLine("  0. Logout");
                Console.Write("\nOption: ");

                string? op = Console.ReadLine()?.Trim();
                Console.Clear();

                switch (op)
                {
                    case "1":
                        await RunChildrenMenu(childService);
                        break;

                    case "2":
                        await RunBooksMenu(bookService);
                        break;

                    case "3":
                        await RunLoansMenu(loanService);
                        break;

                    case "0":
                        exit = true;
                        break;

                    default:
                        PrintHeader();
                        PrintError("Invalid option.");
                        Console.WriteLine("\nPress Enter to continue.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        // =========================================================
        //  SUBMENÚ: CHILDREN (con toggle activo/inactivo)
        // =========================================================
        static async Task RunChildrenMenu(ChildService childService)
        {
            bool back = false;

            while (!back)
            {
                Console.Clear();
                PrintHeader();
                PrintTitle("CHILDREN MENU");

                Console.WriteLine("  1. List ACTIVE children");
                Console.WriteLine("  2. List ALL children");
                Console.WriteLine("  3. Register new child");
                Console.WriteLine("  4. Toggle child status (Active/Inactive)");
                Console.WriteLine("  0. Back");
                Console.Write("\nOption: ");

                string? op = Console.ReadLine()?.Trim();
                Console.Clear();

                switch (op)
                {
                    case "1":
                        Console.Clear();
                        PrintHeader();
                        PrintTitle("ACTIVE CHILDREN");
                        {
                            var children = await childService.GetChildrenAsync(true);
                            if (children.Count == 0)
                            {
                                PrintInfo("No active children found.");
                            }
                            else
                            {
                                foreach (var c in children)
                                {
                                    Console.WriteLine(
                                        $"[{c.ChildId}] {c.FirstName} {c.LastName} | TutorId: {c.TutorId} | Active: {c.IsActive}");
                                }
                            }
                            Console.WriteLine("\nPress Enter to continue.");
                            Console.ReadLine();
                        }
                        break;

                    case "2":
                        Console.Clear();
                        PrintHeader();
                        PrintTitle("ALL CHILDREN");
                        {
                            var all = await childService.GetAllChildrenAsync();
                            if (all.Count == 0)
                            {
                                PrintInfo("No children found.");
                            }
                            else
                            {
                                foreach (var c in all)
                                {
                                    var status = c.IsActive ? "ACTIVE" : "INACTIVE";
                                    Console.WriteLine(
                                        $"[{c.ChildId}] {c.FirstName} {c.LastName} | TutorId: {c.TutorId} | Status: {status}");
                                }
                            }
                            Console.WriteLine("\nPress Enter to continue.");
                            Console.ReadLine();
                        }
                        break;

                    case "3":
                        Console.Clear();
                        PrintHeader();
                        PrintTitle("REGISTER NEW CHILD");

                        Console.Write("First Name: ");
                        string? fname = Console.ReadLine();

                        Console.Write("Last Name: ");
                        string? lname = Console.ReadLine();

                        Console.Write("Tutor ID: ");
                        if (!int.TryParse(Console.ReadLine(), out int tutorId))
                        {
                            PrintError("Invalid Tutor ID.");
                            Console.WriteLine("\nPress Enter to continue.");
                            Console.ReadLine();
                            break;
                        }

                        Console.Write("Date of Birth (yyyy-mm-dd) or blank: ");
                        string? dobText = Console.ReadLine();
                        DateTime? dob = null;
                        if (!string.IsNullOrWhiteSpace(dobText))
                        {
                            if (DateTime.TryParse(dobText, out DateTime parsed))
                                dob = parsed;
                            else
                                PrintError("Invalid date format. Leaving DOB empty.");
                        }

                        if (string.IsNullOrWhiteSpace(fname))
                        {
                            PrintError("First Name is required.");
                            Console.WriteLine("\nPress Enter to continue.");
                            Console.ReadLine();
                            break;
                        }

                        string childResult = await childService.AddChildAsync(
                            fname, lname ?? "", tutorId, dob);

                        if (childResult.StartsWith("Success"))
                            PrintSuccess(childResult);
                        else
                            PrintError(childResult);

                        Console.WriteLine("\nPress Enter to continue.");
                        Console.ReadLine();
                        break;

                    case "4":
                        Console.Clear();
                        PrintHeader();
                        PrintTitle("TOGGLE CHILD STATUS");

                        Console.Write("Enter Child ID: ");
                        if (!int.TryParse(Console.ReadLine(), out int childIdToggle))
                        {
                            PrintError("Invalid Child ID.");
                            Console.WriteLine("\nPress Enter to continue.");
                            Console.ReadLine();
                            break;
                        }

                        var updatedChild = await childService.ToggleChildStatusAsync(childIdToggle);
                        if (updatedChild == null)
                        {
                            PrintError("Child not found.");
                        }
                        else
                        {
                            var status = updatedChild.IsActive ? "ACTIVE" : "INACTIVE";
                            PrintSuccess($"Child [{updatedChild.ChildId}] is now {status}.");
                        }

                        Console.WriteLine("\nPress Enter to continue.");
                        Console.ReadLine();
                        break;

                    case "0":
                        back = true;
                        break;

                    default:
                        PrintHeader();
                        PrintError("Invalid option.");
                        Console.WriteLine("\nPress Enter to continue.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        // =========================================================
        //  SUBMENÚ: BOOKS
        // =========================================================
        static async Task RunBooksMenu(BookService bookService)
        {
            bool back = false;

            while (!back)
            {
                Console.Clear();
                PrintHeader();
                PrintTitle("BOOKS MENU");

                Console.WriteLine("  1. List all books");
                Console.WriteLine("  2. Add new book");
                Console.WriteLine("  0. Back");
                Console.Write("\nOption: ");

                string? op = Console.ReadLine()?.Trim();
                Console.Clear();

                switch (op)
                {
                    case "1":
                        Console.Clear();
                        PrintHeader();
                        PrintTitle("BOOKS IN LIBRARY");
                        {
                            var books = await bookService.GetAllBooksAsync();
                            if (books.Count == 0)
                            {
                                PrintInfo("No books found.");
                            }
                            else
                            {
                                foreach (var b in books)
                                {
                                    Console.WriteLine(
                                        $"[{b.BookId}] {b.Title} - {b.Author} | Topic: {b.Topic} | Stock: {b.AvailableQuantity}/{b.TotalQuantity}");
                                }
                            }
                            Console.WriteLine("\nPress Enter to continue.");
                            Console.ReadLine();
                        }
                        break;

                    case "2":
                        Console.Clear();
                        PrintHeader();
                        PrintTitle("ADD NEW BOOK");

                        Console.Write("Title: ");
                        string? title = Console.ReadLine();

                        Console.Write("Author: ");
                        string? author = Console.ReadLine();

                        Console.Write("ISBN (optional): ");
                        string? isbn = Console.ReadLine();

                        Console.Write("Topic (optional): ");
                        string? topic = Console.ReadLine();

                        Console.Write("Total quantity: ");
                        if (!int.TryParse(Console.ReadLine(), out int totalQty))
                        {
                            PrintError("Invalid quantity.");
                            Console.WriteLine("\nPress Enter to continue.");
                            Console.ReadLine();
                            break;
                        }

                        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author))
                        {
                            PrintError("Title and Author are required.");
                            Console.WriteLine("\nPress Enter to continue.");
                            Console.ReadLine();
                            break;
                        }

                        string bookResult = await bookService.AddBookAsync(
                            title, author, isbn, topic, totalQty);

                        if (bookResult.StartsWith("Success"))
                            PrintSuccess(bookResult);
                        else
                            PrintError(bookResult);

                        Console.WriteLine("\nPress Enter to continue.");
                        Console.ReadLine();
                        break;

                    case "0":
                        back = true;
                        break;

                    default:
                        PrintHeader();
                        PrintError("Invalid option.");
                        Console.WriteLine("\nPress Enter to continue.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        // =========================================================
        //  SUBMENÚ: LOANS (quick, listar, devolver, historial)
        // =========================================================
        static async Task RunLoansMenu(LoanService loanService)
        {
            bool back = false;

            while (!back)
            {
                Console.Clear();
                PrintHeader();
                PrintTitle("LOANS MENU");

                Console.WriteLine("  1. Quick loan");
                Console.WriteLine("  2. List ALL loans");
                Console.WriteLine("  3. List PENDING loans");
                Console.WriteLine("  4. Return loan");
                Console.WriteLine("  5. View history");
                Console.WriteLine("  0. Back");
                Console.Write("\nOption: ");

                string? op = Console.ReadLine()?.Trim();
                Console.Clear();

                switch (op)
                {
                    case "1":
                        await RunQuickLoanMenu(loanService);
                        break;

                    case "2":
                        await RunLoansListMenu(loanService);
                        break;

                    case "3":
                        await RunLoansPendingMenu(loanService);
                        break;

                    case "4":
                        await RunReturnLoanMenu(loanService);
                        break;

                    case "5":
                        await RunHistoryMenu(loanService);
                        break;

                    case "0":
                        back = true;
                        break;

                    default:
                        PrintHeader();
                        PrintError("Invalid option.");
                        Console.WriteLine("\nPress Enter to continue.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        // Quick loan
        static async Task RunQuickLoanMenu(LoanService loanService)
        {
            Console.Clear();
            PrintHeader();
            PrintTitle("QUICK LOAN");

            Console.Write("Child ID: ");
            if (!int.TryParse(Console.ReadLine(), out int childId))
            {
                PrintError("Invalid Child ID.");
                Console.WriteLine("\nPress Enter to continue.");
                Console.ReadLine();
                return;
            }

            Console.Write("Book ID: ");
            if (!int.TryParse(Console.ReadLine(), out int bookId))
            {
                PrintError("Invalid Book ID.");
                Console.WriteLine("\nPress Enter to continue.");
                Console.ReadLine();
                return;
            }

            Console.Write("Due date (yyyy-mm-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime dueDate))
            {
                PrintError("Invalid date format.");
                Console.WriteLine("\nPress Enter to continue.");
                Console.ReadLine();
                return;
            }

            bool ok = await loanService.CreateLoanAsync(childId, bookId, dueDate);
            if (ok) PrintSuccess("Loan created successfully.");
            else PrintError("Could not create loan (child inactive / no stock / invalid data).");

            Console.WriteLine("\nPress Enter to continue.");
            Console.ReadLine();
        }

        // Listar todos los loans
        static async Task RunLoansListMenu(LoanService loanService)
        {
            Console.Clear();
            PrintHeader();
            PrintTitle("ALL LOANS");

            var all = await loanService.GetAllLoansAsync();
            if (all.Count == 0)
            {
                PrintInfo("No loans found.");
            }
            else
            {
                foreach (var l in all)
                {
                    Console.WriteLine(
                        $"[{l.LoanId}] ChildId: {l.ChildId} | BookId: {l.BookId} | " +
                        $"LoanDate: {l.LoanDate:yyyy-MM-dd} | Due: {l.DueDate:yyyy-MM-dd} | Status: {l.Status}");
                }
            }
            Console.WriteLine("\nPress Enter to continue.");
            Console.ReadLine();
        }

        // Listar loans pendientes
        static async Task RunLoansPendingMenu(LoanService loanService)
        {
            Console.Clear();
            PrintHeader();
            PrintTitle("PENDING LOANS");

            var pending = await loanService.GetPendingLoansAsync();
            if (pending.Count == 0)
            {
                PrintInfo("No pending loans.");
            }
            else
            {
                foreach (var l in pending)
                {
                    Console.WriteLine(
                        $"[{l.LoanId}] ChildId: {l.ChildId} | BookId: {l.BookId} | " +
                        $"LoanDate: {l.LoanDate:yyyy-MM-dd} | Due: {l.DueDate:yyyy-MM-dd} | Status: {l.Status}");
                }
            }
            Console.WriteLine("\nPress Enter to continue.");
            Console.ReadLine();
        }

        // Registrar devolución
        static async Task RunReturnLoanMenu(LoanService loanService)
        {
            Console.Clear();
            PrintHeader();
            PrintTitle("RETURN LOAN");

            Console.Write("Loan ID: ");
            if (!int.TryParse(Console.ReadLine(), out int loanId))
            {
                PrintError("Invalid Loan ID.");
                Console.WriteLine("\nPress Enter to continue.");
                Console.ReadLine();
                return;
            }

            Console.Write("Fine applied (0 if none): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal fine))
            {
                PrintError("Invalid fine amount.");
                Console.WriteLine("\nPress Enter to continue.");
                Console.ReadLine();
                return;
            }

            bool ok = await loanService.ReturnLoanAsync(loanId, fine);
            if (ok) PrintSuccess("Loan returned and history updated.");
            else PrintError("Could not return loan (invalid ID or already returned).");

            Console.WriteLine("\nPress Enter to continue.");
            Console.ReadLine();
        }

        // Ver historial
        static async Task RunHistoryMenu(LoanService loanService)
        {
            Console.Clear();
            PrintHeader();
            PrintTitle("HISTORY OF RETURNS");

            var hist = await loanService.GetHistoryAsync();
            if (hist.Count == 0)
            {
                PrintInfo("No history records found.");
            }
            else
            {
                foreach (var h in hist)
                {
                    Console.WriteLine(
                        $"HistoryId: {h.HistoryId} | LoanId: {h.LoanId} | " +
                        $"ReturnDate: {h.ReturnDate:yyyy-MM-dd HH:mm} | Fine: {h.FineApplied:C}");
                }
            }
            Console.WriteLine("\nPress Enter to continue.");
            Console.ReadLine();
        }
    }
}
