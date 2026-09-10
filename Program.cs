using System;
using System.Linq;

namespace POE_Revision_5121
{
    internal class Program
    {
        private string password;
        private string username;

        private static void Main(string[] args)
        {
            Program program = new Program();

            Console.WriteLine("Please enter your username: ");
            string username = Console.ReadLine();

            Console.WriteLine("Please enter your password: ");
            string password = Console.ReadLine();

            program.RegisterUser(username, password);

            Console.WriteLine("Please re-enter your username: ");
            string usernameLogin = Console.ReadLine();

            Console.WriteLine("Please re-enter your password: ");
            string passwordLogin = Console.ReadLine();
            program.LoginUser(usernameLogin, passwordLogin);
        }

        // Method to check password validity
        public static bool CheckPasswordComplexity(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8)
                return false;

            bool hasUpperCase = password.Any(char.IsUpper);
            bool hasNumber = password.Any(char.IsDigit);
            bool hasSpecialChar = password.Any(ch => !char.IsLetterOrDigit(ch));

            return hasUpperCase && hasNumber && hasSpecialChar;
        }

        // Method to check username validity
        public static bool CheckUserName(string userName)
        {
            return !string.IsNullOrEmpty(userName) && userName.Contains("_");
        }

        // Register user
        public void RegisterUser(string username, string password)
        {
            if (CheckUserName(username) && CheckPasswordComplexity(password))
            {
                this.username = username;
                this.password = password;
                Console.WriteLine("Registration successful.");
            }
            else
            {
                if (!CheckUserName(username))
                    Console.WriteLine("Invalid username, please add an underscore.");
                if (!CheckPasswordComplexity(password))
                    Console.WriteLine("Invalid password, please add an uppercase letter, a number, and a special character.");
            }
        }

        // Login user
        public void LoginUser(string username, string password)
        {
            if (this.username == username && this.password == password)
            {
                Console.WriteLine("Login successful.");
            }
            else
            {
                Console.WriteLine("Failed login.");
            }
        }
    }
}