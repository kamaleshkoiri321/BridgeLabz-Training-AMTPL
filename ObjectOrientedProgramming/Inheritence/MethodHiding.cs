using System;

class MethodHiding
{
    // Base class
    public class Employee
    {
        public string FirstName;
        public string LastName;

        public void PrintFullName()
        {
            Console.WriteLine(FirstName + " " + LastName + " - refering base class");
        }
    }

    // Derived class
    public class FullTimeEmployee : Employee
    {
        // Method hiding - hides base class method using 'new' keyboard
        public new void PrintFullName()
        {
            Console.WriteLine(FirstName + " " + LastName + "- refering derived class");
        }
    }

    public class Program2
    {
        public static void Main()
        {
            // Using derived class reference - calls derived method
            FullTimeEmployee FTE = new FullTimeEmployee();
            FTE.FirstName = "Full Time";
            FTE.LastName = "Employee";
            FTE.PrintFullName();  

            // Using base class reference - calls base method (method hiding effect)
            Employee E1 = new FullTimeEmployee();
            E1.FirstName = "Full Time";
            E1.LastName = "Employee";
            E1.PrintFullName();  
        }
    }
}
