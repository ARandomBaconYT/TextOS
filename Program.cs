using System;
using System.Collections.Generic;
using System.Threading;

class Program
{
    static DateTime bootTime;
    static Random rand = new Random();
    static int bootMode = 1;
    static bool isAdmin = false;
    static string currentUser = "";
    static string currentPath = "";

    // ---------------- FILE SYSTEM ----------------
    static Dictionary<string, List<string>> fsGuest = new Dictionary<string, List<string>>()
    {
        { "/home/guest", new List<string> { "readme.txt", "notes.txt", "games" } },
        { "/home/guest/games", new List<string> { "SnakeGame.txf" } }
    };

    static Dictionary<string, List<string>> fsAdmin = new Dictionary<string, List<string>>()
    {
        { "/home/admin", new List<string> { "config.sys", "admin_notes.txt", "secret.txt", "games" } },
        { "/home/admin/games", new List<string> { "SnakeGame.txf" } },
        { "/bin", new List<string> { "app1.exe", "app2.exe" } },
        { "/etc", new List<string> { "settings.conf" } }
    };

    static Dictionary<string, string> fsAdminContent = new Dictionary<string, string>()
    {
        { "/home/admin/config.sys", "☯☢✈☂☮☘☠♛✿❄✪★♣♫" },
        { "/home/admin/secret.txt", "01000010 01110010 01101111 00100000 01100001 01110010 01100101 00100000 01111001 01101111 01110101 00100000 01110011 01100101 01110010 01101001 01101111 01110101 01110011 01101100 01111001 00100000 01110011 01101110 01101111 01101111 01110000 01101001 01101110 01100111 00100000 01101001 01101110 00100000 01110011 01100101 01100011 01110010 01100101 01110100 01110011 00111111" },
        { "/home/admin/admin_notes.txt", "23/12/25" }
    };

    static void Main()
    {
        bootTime = DateTime.Now;
        Console.CursorVisible = false;

        BootloaderMenu();

        if (bootMode == 1)
        {
            RunKernelLogs();
            RunBootScreen();
            WelcomeScreen();
            PasswordScreen();
            StartTextOS();
        }
        else if (bootMode == 2)
        {
            Console.WriteLine("Booting in Safe Mode...\n");
            Thread.Sleep(1000);
            PasswordScreen();
            StartTextOS();
        }
        else if (bootMode == 3)
        {
            Console.WriteLine("Booting in Recovery Mode...\n");
            PasswordScreen();
            StartTextOSRecovery();
        }
    }

    // ---------------- BOOTLOADER ----------------
    static void BootloaderMenu()
    {
        Console.Clear();
        Console.CursorVisible = true;
        Console.ForegroundColor = ConsoleColor.White;

        Console.WriteLine("TextOS Bootloader v0.1\n");
        Console.WriteLine("1) Normal Boot");
        Console.WriteLine("2) Safe Mode");
        Console.WriteLine("3) Recovery Shell\n");
        Console.Write("Select option: ");

        string choice = Console.ReadLine();
        switch (choice)
        {
            case "2": bootMode = 2; break;
            case "3": bootMode = 3; break;
            default: bootMode = 1; break;
        }
        Console.Clear();
    }

    // ---------------- KERNEL LOGS ----------------
    static void RunKernelLogs()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Green;
        string[] logs =
        {
            "[ OK ] Initializing kernel",
            "[ OK ] Loading memory manager",
            "[ OK ] Mounting filesystem",
            "[ WARN ] USB device not responding",
            "[ OK ] Starting services",
            "[ INFO ] Network ready",
            "[ OK ] Launching init process"
        };
        DateTime start = DateTime.Now;
        while ((DateTime.Now - start).TotalSeconds < 15)
        {
            Console.WriteLine(logs[rand.Next(logs.Length)]);
            Thread.Sleep(120);
        }
    }

    // ---------------- BOOT SCREEN ----------------
    static void RunBootScreen()
    {
        Console.BackgroundColor = ConsoleColor.White;
        Console.ForegroundColor = ConsoleColor.Black;
        Console.Clear();

        // Centered TEXTOS text
        string text = "TEXTOS";
        Console.SetCursorPosition((Console.WindowWidth - text.Length) / 2, Console.WindowHeight / 2);
        Console.WriteLine(text);

        // Spinner and status
        char[] spinner = { '-', '\\', '|', '/' };
        string[] status = { "Initializing user space...", "Starting services...", "Loading shell...", "Preparing login manager..." };
        DateTime startTime = DateTime.Now;
        int spin = 0;

        while ((DateTime.Now - startTime).TotalMilliseconds < 104432) // 1m44s32ms
        {
            Console.SetCursorPosition(Console.WindowWidth / 2, Console.WindowHeight - 2);
            Console.Write(spinner[spin % spinner.Length]);
            spin++;
            Console.SetCursorPosition(0, Console.WindowHeight - 1);
            Console.Write(status[new Random().Next(status.Length)].PadRight(Console.WindowWidth));
            Thread.Sleep(200);
        }

        Console.ResetColor();
        Console.Clear();
    }

    // ---------------- WELCOME SCREEN ----------------
    static void WelcomeScreen()
    {
        Console.Clear();
        Console.CursorVisible = false;
        PlayStartupBeeps();
        string welcome = "Welcome!";
        Console.SetCursorPosition((Console.WindowWidth - welcome.Length) / 2, Console.WindowHeight / 2);
        Console.WriteLine(welcome);
        Thread.Sleep(5000);
        Console.Clear();
    }

    // ---------------- PASSWORD SCREEN ----------------
    static void PasswordScreen()
    {
        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Enter password (Enter for Guest): ");
            string pass = ReadHiddenInput();
            if (string.IsNullOrEmpty(pass))
            {
                currentUser = "Guest";
                isAdmin = false;
                currentPath = "/home/guest";
                Console.WriteLine("\nLogged in as Guest.\n");
                Thread.Sleep(1000);
                Console.Clear();
                return;
            }
            else if (pass == "textos")
            {
                currentUser = "Admin";
                isAdmin = true;
                currentPath = "/home/admin";
                Console.WriteLine("\nAccess granted. Logged in as Admin.\n");
                Thread.Sleep(1000);
                Console.Clear();
                return;
            }
            else
            {
                Console.WriteLine("\nAccess denied.\n");
            }
        }
    }

    // ---------------- RECOVERY MODE ----------------
    static void StartTextOSRecovery()
    {
        Console.CursorVisible = true;
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("TextOS Recovery Shell v0.4");
        Console.WriteLine("Limited commands for recovery.\n");

        while (true)
        {
            Console.Write($"{currentUser}@recovery:{currentPath}$ ");
            string input = Console.ReadLine()?.Trim().ToLower();
            if (string.IsNullOrEmpty(input)) continue;

            switch (input)
            {
                case "help": Console.WriteLine("Commands: help, ls, cat, logoff, reinstall, lri"); break;
                case "ls": ListFilesRecovery(); break;
                case "cat": ReadFileRecovery(); break;
                case "reinstall": if (currentUser == "Admin") Reinstall(); else Console.WriteLine("Access denied."); break;
                case "lri": LoadRecoveryImage(); break;
                case "logoff": LogOff(); return;
                default: Console.WriteLine($"command not found: {input}"); break;
            }
        }
    }

    static void ListFilesRecovery()
    {
        if (currentUser == "Admin" && fsAdmin.ContainsKey(currentPath))
            Console.WriteLine(string.Join("  ", fsAdmin[currentPath]));
        else if (fsGuest.ContainsKey(currentPath))
            Console.WriteLine(string.Join("  ", fsGuest[currentPath]));
        else Console.WriteLine("Directory empty or does not exist.");
    }

    static void ReadFileRecovery()
    {
        Console.Write("Enter file name: ");
        string file = Console.ReadLine();
        string path = $"{currentPath}/{file}";
        if (currentUser == "Admin" && fsAdminContent.ContainsKey(path)) Console.WriteLine(fsAdminContent[path]);
        else if (fsGuest.ContainsKey(currentPath) && fsGuest[currentPath].Contains(file))
            if (file.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                Console.WriteLine("File is corrupted cannot proceed reading file.");
            else
                Console.WriteLine($"--- Contents of {file} ---\nThis is fake file content.\n---------------------------");
        else Console.WriteLine("File not found.");
    }

    static void Reinstall()
    {
        Console.Clear();
        Console.WriteLine("Resetting system...");
        char[] spinner = { '-', '\\', '|', '/' };
        for (int i = 0; i < 60; i++)
        {
            Console.SetCursorPosition(Console.WindowWidth / 2, Console.WindowHeight / 2);
            Console.Write(spinner[i % spinner.Length]);
            Thread.Sleep(500);
        }
        Console.Clear();
        Console.WriteLine("Reinstall complete.");
    }

    static void LoadRecoveryImage()
    {
        Console.Clear();
        Console.WriteLine("Loading recovery image...");
        Thread.Sleep(10000);
        Console.WriteLine("Recovery image loaded.");
    }

    // ---------------- TEXTOS SHELL ----------------
    static void StartTextOS()
    {
        Console.CursorVisible = true;
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("TextOS Linux v0.4");
        Console.WriteLine("Type 'help' for commands.\n");

        while (true)
        {
            Console.Write($"{currentUser}@textos:{currentPath}$ ");
            string input = Console.ReadLine()?.Trim().ToLower();
            if (string.IsNullOrEmpty(input)) continue;

            switch (input)
            {
                case "help": Console.WriteLine("Commands: help, ls, cd, cat, run, store, neofetch, shutdown, logoff"); break;
                case "ls": ListFiles(); break;
                case "cd": ChangeDirectory(); break;
                case "cat": ReadFile(); break;
                case "run": RunApp(); break;
                case "store": LaunchAppStore(); break;
                case "neofetch": ShowNeofetch(); break;
                case "shutdown": ShutdownSequence(); break; // Guest and Admin allowed now
                case "logoff": LogOff(); return;
                default: Console.WriteLine($"command not found: {input}"); break;
            }
        }
    }

    // ---------------- FILESYSTEM ----------------
    static void ListFiles()
    {
        if (currentUser == "Admin")
        {
            if (fsAdmin.ContainsKey(currentPath))
                Console.WriteLine(string.Join("  ", fsAdmin[currentPath]));
            else Console.WriteLine("Directory empty or does not exist.");
        }
        else
        {
            if (fsGuest.ContainsKey(currentPath))
                Console.WriteLine(string.Join("  ", fsGuest[currentPath]));
            else Console.WriteLine("Directory empty or does not exist.");
        }
    }

    static void ChangeDirectory()
    {
        Console.Write("Enter directory: ");
        string dir = Console.ReadLine();
        if (currentUser == "Admin")
        {
            if (fsAdmin.ContainsKey(dir)) currentPath = dir; else Console.WriteLine("Directory not found.");
        }
        else
        {
            if (fsGuest.ContainsKey(dir)) currentPath = dir; else Console.WriteLine("Directory not found.");
        }
    }

    static void ReadFile()
    {
        Console.Write("Enter file name: ");
        string file = Console.ReadLine();
        if (currentUser == "Admin")
        {
            string path = $"{currentPath}/{file}";
            if (fsAdminContent.ContainsKey(path)) Console.WriteLine(fsAdminContent[path]);
            else Console.WriteLine("File not found.");
        }
        else
        {
            if (fsGuest.ContainsKey(currentPath) && fsGuest[currentPath].Contains(file))
            {
                if (file.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                    Console.WriteLine("File is corrupted cannot proceed reading file.");
                else
                    Console.WriteLine($"--- Contents of {file} ---\nThis is fake file content.\n---------------------------");
            }
            else
            {
                Console.WriteLine("File not found.");
            }
        }
    }

    // ---------------- RUN APPS ----------------
    static void RunApp()
    {
        Console.Write("Enter app name: ");
        string app = Console.ReadLine().ToLower();

        if ((app == "snakegame.txf" && currentPath.EndsWith("games")) || app == "snake")
        {
            SnakeGame();
            return;
        }

        switch (app)
        {
            case "calc": Calculator(); break;
            case "echo": Echo(); break;
            case "time": ShowTime(); break;
            case "dice": RollDice(); break;
            default: Console.WriteLine($"Running {app}... (fake app)"); break;
        }
    }

    // ---------------- MINI APPS ----------------
    static void Calculator()
    {
        Console.WriteLine("Mini Calculator");
        Console.Write("Enter expression: ");
        string expr = Console.ReadLine();
        try { var result = new System.Data.DataTable().Compute(expr, null); Console.WriteLine($"Result: {result}"); }
        catch { Console.WriteLine("Invalid expression."); }
    }
    static void Echo() { Console.Write("Enter text to echo: "); Console.WriteLine(Console.ReadLine()); }
    static void ShowTime() { Console.WriteLine($"Current time: {DateTime.Now}"); }
    static void RollDice() { Console.WriteLine($"Dice rolled: {rand.Next(1, 7)}"); }

    // ---------------- APP STORE ----------------
    static void LaunchAppStore()
    {
        Console.Clear();
        Console.WriteLine("=== TextOS Mini-App Store ===");
        List<string> apps = new List<string> { "Snake Game" };
        for (int i = 0; i < apps.Count; i++)
            Console.WriteLine($"{i + 1}) {apps[i]}");
        Console.WriteLine("0) Exit Store");

        Console.Write("\nSelect an app to launch: ");
        if (int.TryParse(Console.ReadLine(), out int choice))
        {
            if (choice == 0) return;
            else if (choice == 1) SnakeGame();
            else Console.WriteLine("Invalid selection.");
        }
        else Console.WriteLine("Invalid input.");
    }

    // ---------------- SNAKE GAME ----------------
    static void SnakeGame()
    {
        Console.Clear();
        Console.CursorVisible = false;
        int width = 20, height = 10;
        int sx = width / 2, sy = height / 2;
        int ax = rand.Next(width), ay = rand.Next(height);
        ConsoleKey key = ConsoleKey.RightArrow;
        DateTime lastMove = DateTime.Now;

        while (true)
        {
            if ((DateTime.Now - lastMove).TotalMilliseconds > 200)
            {
                lastMove = DateTime.Now;
                switch (key)
                {
                    case ConsoleKey.UpArrow: if (sy > 0) sy--; break;
                    case ConsoleKey.DownArrow: if (sy < height - 1) sy++; break;
                    case ConsoleKey.LeftArrow: if (sx > 0) sx--; break;
                    case ConsoleKey.RightArrow: if (sx < width - 1) sx++; break;
                }
                if (sx == ax && sy == ay) { ax = rand.Next(width); ay = rand.Next(height); }
                Console.SetCursorPosition(0, 0);
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        if (x == sx && y == sy) Console.Write("O");
                        else if (x == ax && y == ay) Console.Write("@");
                        else Console.Write(".");
                    }
                    Console.WriteLine();
                }
            }
            if (Console.KeyAvailable)
            {
                ConsoleKey k = Console.ReadKey(true).Key;
                if (k == ConsoleKey.Escape) { Console.Clear(); Console.CursorVisible = true; return; }
                key = k;
            }
        }
    }

    // ---------------- NEOFETCH ----------------
    static void ShowNeofetch()
    {
        TimeSpan uptime = DateTime.Now - bootTime;
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(@"   _____            _   ____   ____  
  |_   _|__  _ __  | |_/ ___| / ___| 
    | |/ _ \| '_ \ | __\___ \ \___ \ 
    | | (_) | |_) || |_ ___) | ___) |
    |_|\___/| .__/  \__|____/ |____/ 
            |_|");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("OS: TextOS Linux x86_64");
        Console.WriteLine("Kernel: ToptSS Kerner v6.5");
        Console.WriteLine($"Processor: TextProcessing Power 480 | 2 cores | x86");
        Console.WriteLine($"Uptime: {uptime.Hours}h {uptime.Minutes}m {uptime.Seconds}s");
        Console.WriteLine($"User: {currentUser}");
        Console.WriteLine("Shell: textoshell");
        Console.WriteLine("Memory: 216MB / 1536MB"); // fake memory display
    }

    // ---------------- SHUTDOWN / LOGOFF ----------------
    static void ShutdownSequence() { Console.WriteLine("\nShutting down..."); PlayShutdownBeeps(); Thread.Sleep(1000); Environment.Exit(0); }
    static void LogOff() { Console.WriteLine("\nLogging off..."); PlayShutdownBeeps(); Thread.Sleep(500); Console.Clear(); PasswordScreen(); StartTextOS(); }

    static void PlayStartupBeeps() { Console.Beep(400, 200); Console.Beep(800, 200); Console.Beep(1200, 200); }
    static void PlayShutdownBeeps() { Console.Beep(1200, 200); Console.Beep(800, 200); Console.Beep(400, 200); }

    static string ReadHiddenInput()
    {
        string input = "";
        ConsoleKeyInfo key;
        while ((key = Console.ReadKey(true)).Key != ConsoleKey.Enter)
        {
            if (key.Key == ConsoleKey.Backspace && input.Length > 0) { input = input.Substring(0, input.Length - 1); Console.Write("\b \b"); }
            else if (key.Key != ConsoleKey.Backspace) { input += key.KeyChar; Console.Write("*"); }
        }
        Console.WriteLine();
        return input;
    }
}
