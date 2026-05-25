/* Jeff O'Hara
 * 5-25-26
 * 
 * Password Security Toolkit
 * This app is designed to help users create and manage secure passwords. It includes features such as password analysis, generation, and storage. 
 * The app will provide users with insights into the strength of their passwords and offer suggestions for improvement.
 */ 
 
using System;

namespace PasswordSecurityToolkit
{
    class Program
    {
        static void Main(string[] args)
        {
            PasswordAnalyzer analyzer = new PasswordAnalyzer();
            PasswordGenerator generator = new PasswordGenerator();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n================================");
                Console.WriteLine("     PASSWORD SECURITY TOOLKIT");
                Console.WriteLine("================================");
                Console.WriteLine("Choose an option by typing the number.");
                Console.WriteLine();
                Console.WriteLine("1. Analyze password strength");
                Console.WriteLine("2. Generate secure password");
                Console.WriteLine("3. Exit");
                Console.Write("\nEnter your choice, such as 1 or 2: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    analyzer.AnalyzePassword();
                }
                else if (choice == "2")
                {
                    generator.GeneratePassword();

                }
                else if (choice == "3")
                {
                    running = false;
                    Console.WriteLine("Exiting the Password Security Toolkit. Stay safe online!");
                }
                else
                { 
                    Console.WriteLine("Invalid choice. Please enter 1, 2, or 3.");
                }
            }
        }
    }
}