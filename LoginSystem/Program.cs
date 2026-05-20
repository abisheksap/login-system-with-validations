using System;
using System.IO;

namespace LoginSystem
{
    // abstraction
    abstract class Account
    {
        // student name:Anil Kumar Budhathoki
        // student id : 250766501
        // canvas id: bj19lk

        private string _username; // encapsulated fields with public properties
        private string _password; // encapsulated fields with public properties

        public string Username // encapsulated field with public property
        {
            get { return _username; }
            set { _username = value; }
        }

        public string Password
        {
            get { return _password; }
            set { _password = value; }
        }

        public abstract bool IsPasswordLongEnough(string password);// abstract method to be implemented by subclasses
        public abstract string DisplayInfo(); // abstract method to be implemented by subclasses
    }


    class UserAccount : Account // concrete class that inherits from Account and implements abstract methods
    {
        public override bool IsPasswordLongEnough(string password) // check password length requirement
        {
            return password.Length >= 10;
        }

        public override string DisplayInfo() // display account information
        {
            return "Account holder : " + Username;
        }
    }


    class FileManager
    {
        private string _commonPwdFile; // file that contains common passwords (read only, never written)
        private string _userFolder; // folder to store user files (each file named <username>.txt)

        public FileManager()
        {
            _commonPwdFile = "passwords.txt"; // cummon password list (read only, never written)
            _userFolder = "users";

            // create a folder to keep all user files organised
            if (!Directory.Exists(_userFolder))
                Directory.CreateDirectory(_userFolder);
        }

        private string GetUserFilePath(string username)// username wise file naming
        {
            return Path.Combine(_userFolder, username.Trim().ToLower() + ".txt");
        }


        public bool UsernameExists(string username)
        {
            return File.Exists(GetUserFilePath(username)); // if user already exists , the file will exist
        }


        public bool IsCommonPassword(string password) // checking existance of password in common password list
        {
            if (!File.Exists(_commonPwdFile))
                return false;

            string[] lines = File.ReadAllLines(_commonPwdFile);
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().ToLower() == password.Trim().ToLower())
                    return true;
            }
            return false;
        }


        public void SaveUser(string username, string password) // saving the user information to a file named <username>.txt in the users folder
        {
            string filePath = GetUserFilePath(username);
            using (StreamWriter w = new StreamWriter(filePath))
            {
                w.WriteLine("Username|Password"); // file header 
                w.WriteLine(username.Trim().ToLower() + "|" + password);
            }
        }

        
        public bool ValidateLogin(string username, string password) // looks for the username file for relogin and if yes vaidates passwords
        {
            string filePath = GetUserFilePath(username);

            if (!File.Exists(filePath))
                return false;

            string[] lines = File.ReadAllLines(filePath);
            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                    continue;

                string[] parts = lines[i].Split('|');
                if (parts.Length == 2
                    && parts[0].Trim().ToLower() == username.Trim().ToLower()
                    && parts[1].Trim() == password)
                {
                    return true;
                }
            }
            return false;
        }
    }


    interface IMenuService // interface defining the menu operations
    {
        void Register();
        void Login();
    }


    class MenuService : IMenuService
    {
        private FileManager _files;

        public MenuService()
        {
            _files = new FileManager(); // initialize the file manager to handle file operations
        }


        public void Register() // registration process for new accounts
        {
            Console.Clear();
            Header("REGISTER NEW ACCOUNT");

            string username = "";
            bool usernameOk = false;

            while (!usernameOk)
            {
                Console.Write("  Enter a username : ");
                username = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(username)) // validates username is not empty or whitespace
                {
                    Console.WriteLine();
                    Console.WriteLine("  Username cannot be empty.");
                    if (!AskRetryOrMenu("REGISTER NEW ACCOUNT")) return;
                    continue;
                }

                if (_files.UsernameExists(username)) // looks if the username is already taken or not. if taken msg displayed and user can retry or return to menu 
                {
                    Console.WriteLine();
                    Console.WriteLine("  That username is already taken.");
                    Console.WriteLine("  File '" + username.Trim().ToLower() + ".txt' already exists.");
                    if (!AskRetryOrMenu("REGISTER NEW ACCOUNT")) return;
                    continue;
                }

                usernameOk = true;
            }

            //pasword 
            UserAccount account = new UserAccount();
            string password = "";
            bool passwordOk = false;

            while (!passwordOk)
            {
                Console.Write("  Enter a password (min 10 chars) : ");
                password = Console.ReadLine();

                if (!account.IsPasswordLongEnough(password)) // checks the password length requirement and if not met, user can retry or return to menu
                {
                    Console.WriteLine();
                    Console.WriteLine("  Password must be at least 10 characters.");
                    if (!AskRetryOrMenu("REGISTER NEW ACCOUNT")) return;
                    continue;
                }

                if (_files.IsCommonPassword(password)) // checks whether the password is in the common password list and if yes, user can retry or return to menu
                {
                    Console.WriteLine();
                    Console.WriteLine("  That password is too common.");
                    Console.WriteLine("  It was found in the common password list.");
                    if (!AskRetryOrMenu("REGISTER NEW ACCOUNT")) return;
                    continue;
                }

                passwordOk = true;
            }


            account.Username = username;
            account.Password = password;
            _files.SaveUser(username, password); // saves new account details to a file called <username>.txt

            Console.Clear();
            Header("REGISTRATION SUCCESSFUL");
            Console.WriteLine("  " + account.DisplayInfo());
            Console.WriteLine("  Your account has been created!");   // sucess message with account info and file save confirmation
            Console.WriteLine("  Saved to file : " + username.Trim().ToLower() + ".txt");
            Pause();
        }


        public void Login() // login process for existing accounts
        {
            Console.Clear();
            Header("LOGIN TO SYSTEM");

            Console.Write("  Enter your username : ");
            string username = Console.ReadLine();

            UserAccount account = new UserAccount();
            string password = "";
            bool lengthOk = false;

            while (!lengthOk)
            {
                Console.Write("  Enter your password : ");
                password = Console.ReadLine();

                if (!account.IsPasswordLongEnough(password))   // password length validation
                {
                    Console.WriteLine();
                    Console.WriteLine("  Password must be at least 10 characters.");
                    if (!AskRetryOrMenu("LOGIN TO SYSTEM")) return;
                    continue;
                }

                lengthOk = true;
            }


            if (_files.ValidateLogin(username, password))   // checks if username,txt exists and yes validate the passoword 
            {
                Console.Clear();
                Header("LOGIN SUCCESSFUL");
                Console.WriteLine("  Welcome back, " + username + "!"); // welcome msg with username and login success confirmation
            }
            else
            {
                Console.Clear();
                Header("LOGIN UNSUCCESSFUL"); // login unsuccessful msg 
                Console.WriteLine("  Invalid username or password.");
                Console.WriteLine("  No matching account found.");
            }
            Pause();
        }



        private bool AskRetryOrMenu(string headerTitle) // options for retry or retur to menu
        {
            Console.WriteLine();
            Console.WriteLine("    [1]  Try again");
            Console.WriteLine("    [0]  Back to main menu");
            Console.Write("  Enter choice : ");
            string input = Console.ReadLine();

            if (input == "1")
            {
                Console.Clear();
                Header(headerTitle);
                return true;
            }
            return false;
        }

        private void Header(string title) // method to display a header for different sections of the program
        {
            Console.WriteLine();
            Console.WriteLine("  ==========================================");
            Console.WriteLine("    " + title);
            Console.WriteLine("  ==========================================");
            Console.WriteLine();
        }

        private void Pause() // key event 
        {
            Console.WriteLine();
            Console.WriteLine("  Press any key to return to the menu...");
            Console.ReadKey();
        }
    }


    class Program // main program class to run the application
    {
        static void Main(string[] args)
        {
            MenuService service = new MenuService();
            bool running = true;

            while (running) // main menu loop to display options and handle user input
            {
                Console.Clear();
                Console.WriteLine();
                Console.WriteLine("  ==========================================");
                Console.WriteLine("        ACCOUNT MANAGEMENT SYSTEM");
                Console.WriteLine("  ==========================================");
                Console.WriteLine();
                Console.WriteLine("    [1]  Register New Account");
                Console.WriteLine("    [2]  Login to System");
                Console.WriteLine("    [3]  Quit Program");
                Console.WriteLine();
                Console.Write("  Enter your choice (1-3) : ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        service.Register();
                        break;

                    case "2":
                        service.Login();
                        break;

                    case "3":
                        running = false; // quiting msg and exit the program
                        Console.Clear();
                        Console.WriteLine();
                        Console.WriteLine("  ==========================================");
                        Console.WriteLine("    THANK YOU FOR USING THE SYSTEM");
                        Console.WriteLine("    GOODBYE!");
                        Console.WriteLine("  ==========================================");
                        Console.WriteLine();
                        break;

                    default: // invalid option handling with retry prompt
                        Console.Clear();
                        Console.WriteLine();
                        Console.WriteLine("  Invalid option. Please enter 1, 2 or 3.");
                        Console.WriteLine();
                        Console.WriteLine("  Press any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}