using System;
using System.Collections.Generic;
using System.Text;

namespace National_Bank_Management_System.Helpers
{
    public static class UserInputHelper
    {
        public static string StringInput(string Massage)
        {
            string userInput = default;
            bool isCorrect = false;

            while (!isCorrect)
            {
                Console.Write(Massage);
                userInput = Console.ReadLine();
                if (!String.IsNullOrEmpty(userInput)) { 
                
                    isCorrect = true;
                }
                else
                {
                    userInput = default;
                    Console.WriteLine("\n Your Input is Invalid\n");
                }
            }
            return userInput;
        }

        public static int IntInput(string Massage, int? max = null ) 
        {
            int userInput = default;
            bool isParsed = false;
            while (!isParsed)
            {
                Console.Write(Massage);
                isParsed = Int32.TryParse(Console.ReadLine(), out userInput);
                if (!isParsed || userInput <= 0 || (max.HasValue && userInput > max))
                {
                    userInput = default;
                    Console.WriteLine("\n Your Input is Invalid\n");
                    isParsed = false;
                }
            }
            return userInput;
        }

        public static decimal DecimalInput(string Massage)
        {
            decimal userInput = default;
            bool isParesd = false;
            while (!isParesd)
            {
                Console.Write(Massage);
                isParesd = decimal.TryParse(Console.ReadLine(), out userInput);
                if (!isParesd || userInput == 0)
                {
                    userInput = default;
                    Console.WriteLine("\n Your Input is Invalid\n");
                }
            }
            return userInput;
        }

        public static DateOnly DateInput(string Massage)
        {
            DateOnly userInput = default;
            bool isParesd = false;
            while (!isParesd)
            {
                Console.Write(Massage);
                isParesd = DateOnly.TryParse(Console.ReadLine(), out userInput);
                if (!isParesd)
                {
                    userInput = default;
                    Console.WriteLine("\n Your Input is Invalid\n");
                }
            }
            return userInput;
        }

        public static string ValidateStringInput(string Massage,int AcceptLength)
        {
            string userInput = default;
            bool isCorrect = false;

            while (!isCorrect)
            {
                Console.Write(Massage);
                userInput = Console.ReadLine();
                if (!String.IsNullOrEmpty(userInput) && userInput.Length == AcceptLength && userInput.All(char.IsDigit))
                {
                    isCorrect = true;
                }
                else
                {
                    userInput = default;
                    Console.WriteLine("\n Your Input is Invalid\n");
                }
            }
            return userInput;
        }


        public static bool CheckIfValueInt(string value)
        {
            bool isParsed = Int32.TryParse(value, out int val);

            return isParsed;
        }
            
    }
}
