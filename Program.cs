using System;

namespace RecruitmentApp 
{
    class Program 
    {
        static void Main(string[] args) 
        {  
            Console.Write("Enter Username: ");
            string username = Console.ReadLine();

            Console.Write("Enter Age: ");
            // Use TryParse to avoid crashing if input is not a number
            if (int.TryParse(Console.ReadLine(), out int age)) 
            {
                string status = age > 25 ? "eligible" : "not eligible";
                Console.WriteLine($"{username}, you are {status} for Senior Developer.");
            }
            else 
            {
                Console.WriteLine("Invalid age input.");
            }
        }
    }
}