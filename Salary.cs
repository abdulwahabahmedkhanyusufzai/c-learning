using System;

namespace SalaryApp{
   class Salary{
    static void Main(string[] args){
        Console.WriteLine("What is your salary?");
        if(int.TryParse(Console.ReadLine(),out int salary)){
           ApplyIncrement(ref mySalary);
        }
        Console.WriteLine($"Your incremented Salary is  {Salary}");
    }
    static void ApplyIncrement(ref int salary) {
    salary += 5000; // This changes the ORIGINAL variable in Main!
}
   }
}