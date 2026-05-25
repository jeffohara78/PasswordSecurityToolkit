using System;

namespace PasswordSecurityToolkit
{
    // This class analyzes a password and gives a security feedback
    public class PasswordAnalyzer
    {
        public void AnalyzePassword()
        {
            Console.WriteLine("\n=== Password Strength Analyzer ===");
            Console.WriteLine("Enter a password and the program will evaluate its strength.");
            Console.WriteLine("This is for practice only. Do not enter a real personal password.\n");

            Console.Write("Enter a password to analyze: ");
            string password = Console.ReadLine();

            int score = 0;

            // Check password length
            if (password.Length >= 12)
            {
                score += 2;
            }
            else if (password.Length >= 8)
            {
                score += 1;
            }

            // These boolean variables track what the password contains
            bool hasUppercase = false;
            bool hasLowercase = false;
            bool hasDigit = false;
            bool hasSpecialCharacter = false;

            // Loop through each character in the password
            foreach (char character in password)
            {
                if (char.IsUpper(character))
                {
                    hasUppercase = true;
                }
                else if (char.IsLower(character))
                {
                    hasLowercase = true;
                }
                else if (char.IsDigit(character))
                {
                    hasDigit = true;
                }
                else
                {
                    // if the character is not a letter or digit, we consider it a special character
                    hasSpecialCharacter = true;
                }

            }

            if (hasUppercase)
            {
                score++;
            }

            if (hasLowercase)
            {
                score++;
            }

            if (hasDigit)
            {
                score++;
            }

            if (hasSpecialCharacter)
            {
                score++;
            }

            Console.WriteLine("\n--- Password Analysis Results ---");
            Console.WriteLine($"Length: {password.Length}");
            Console.WriteLine($"Uppercase Letter: {hasUppercase}");
            Console.WriteLine($"Lowercase Letter: {hasLowercase}");
            Console.WriteLine($"Number: {hasDigit}");
            Console.WriteLine($"Special Character: {hasSpecialCharacter}");
            Console.WriteLine($"Score: {score}/6");

            if (score >= 6)
            {
                Console.WriteLine("Strength = Strong!");
            }
            else if (score >= 4)
            {
                Console.WriteLine("Strength = Moderate.");
            }
            else
            { 
                Console.WriteLine("Strength = Weak.");
            }
        }
    }
}