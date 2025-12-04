using System;
using  Personality_Test;

namespace Personality_Test
{
    public class Login
    {
        private string storedUsername = null;
        private string storedPassword = null;

     

        public void LogIn()
        {
            Console.WriteLine("\n=== Log In ===");
            Console.WriteLine("[1] LogIn");
            Console.WriteLine("[2] Register");
            Console.WriteLine("[3] Exit");
            Console.Write("Your choice: ");
            string ch = Console.ReadLine();

            if (ch == "1")
            {
                Console.Write("Enter your username: ");
                string username = Console.ReadLine();

                Console.Write("Enter your password: ");
                string password = Console.ReadLine();

                if (storedUsername == null || storedPassword == null)
                {
                    Console.WriteLine("No account found. Please register first.");
                    LogIn();
                    return;
                }
                if (username == storedUsername && password == storedPassword)
                {
                    Console.WriteLine("Login successful!");
                    new Personality().PersonalityTests();


                }
                else
                {
                    Console.WriteLine("Invalid username or password.");
                    LogIn();
                   
                }
            }
            else if (ch == "2")
            {
                Register();
               
            }
            else if (ch == "3")
            {
                Console.WriteLine("Exiting the application. Goodbye!");
                Environment.Exit(0);
            }
            else if (string.IsNullOrEmpty(ch))
            {
                Console.WriteLine("Input cannot be empty. Please try again.");
                LogIn();
              
            }
            else
            {
                Console.WriteLine("Invalid choice.");
                LogIn();
               
            }
        }

        void Register()
        {
            Console.WriteLine("\n=== Register ===");

            // If account exists, update it
            if (storedUsername != null)
            {
                Console.Write("UserName: ");
                string newUsername = Console.ReadLine();

                if (newUsername == storedUsername)
                {
                    Console.WriteLine("Username already exists. Choose a different one.");
                    LogIn();
                    return;
                }

                Console.Write("Password: ");
                string newPassword = Console.ReadLine();

                storedUsername = newUsername;
                storedPassword = newPassword;

                Console.WriteLine("Account Updated Successfully");
                LogIn();
                return;
            }
           
            
                // Register new account
                Console.Write("Choose a username: ");
                string user = Console.ReadLine();

                Console.Write("Choose a Password: ");
                string pass = Console.ReadLine();

                if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
                {
                    Console.WriteLine("Username And Password Cannot Be Empty");
                    LogIn();
                    return;
                }

                storedUsername = user;
                storedPassword = pass;

                Console.WriteLine("Account Created Successfully");
                LogIn();
                return;
            
        }
    }
}
