using System;

namespace PasswordSecurityToolkit
{
    // This class generates random passwords
    public class PasswordGenerator
    {
        private Random random = new Random();

        public void GeneratePassword()
        {
            Console.WriteLine("\n=== Secure Password Generator ===");
            Console.WriteLine("This tool creates a random password based on your selected length.");
            Console.WriteLine("Recommended length: 12 or more characters.\n");

            int length = GetPasswordLength();

            string characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*()-_=+";

            string password = "";

            // Build the pasword one character at a time 
            for (int i = 0; i < length; i++)
            {
                int randomIndex = random.Next(characters.Length);

                password += characters[randomIndex];
            }

            Console.WriteLine("\nGenerated Password: ");
            Console.WriteLine(password);
        }

        private int GetPasswordLength()
        {
            while (true)
            { 
                Console.Write("Enter desired password length, such as 12, 16, or 20: ");
                string input = Console.ReadLine().Trim();

                bool isValidNumber = int.TryParse(input, out int length);

                if (isValidNumber && length >= 8 && length <= 64)
                {
                    return length;
                }

                Console.WriteLine("Invalid length. Please enter a number between 8 and 64.");
            }
        }
    }
}