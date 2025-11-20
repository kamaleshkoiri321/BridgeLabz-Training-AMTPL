using System;

class Inheritence
{
    // Base class
    public class Employee
    {
        public string FirstName;
        public string LastName;

        public void PrintFullName()
        {
            Console.WriteLine(FirstName + " " + LastName);
        }
    }

    // Derived class - inherits from Employee
    public class FullTimeEmployee : Employee
    {
        public float YearlySalary;
    }

    // Derived class - inherits from Employee
    public class PartTimeEmployee : Employee
    {
        public float HourlySalary;
    }

    public class Program2
    {
        public static void Main()
        {
            // Full-time employee
            FullTimeEmployee FTE = new FullTimeEmployee();
            FTE.FirstName = "Kamalesh";
            FTE.LastName = "Koiri";
            FTE.YearlySalary = 500000;

            FTE.PrintFullName();
            Console.WriteLine("Yearly Salary: " + FTE.YearlySalary);

            // Part-time employee
            PartTimeEmployee PTE = new PartTimeEmployee();
            PTE.FirstName = "Raj";
            PTE.LastName = "Sharma";
            PTE.HourlySalary = 5000;
            Console.WriteLine();

            PTE.PrintFullName();
            Console.WriteLine("Hourly Salary: " + PTE.HourlySalary);
        }
    }
}
