using System;

class Polymorphism
{
    public class Employee
    {
        public string FirstName = "first name";
        public string LastName = "last name";

        public virtual void PrintFullName()   // virtual -> allows overriding
        {
            Console.WriteLine(FirstName + " " + LastName);
        }
    }

    // derived class 1
    public class FullTimeEmployee : Employee
    {
        public override void PrintFullName()  // overriding base method
        {
            Console.WriteLine(FirstName + " " + LastName + " - full time employee");
        }
    }

    // derived class 2
    public class PartTimeEmployee : Employee
    {
        public override void PrintFullName()  // overriding base method
        {
            Console.WriteLine(FirstName + " " + LastName + " - part time employee");
        }
    }

    // derived class 3
    public class TemporaryEmployee : Employee
    {
        public override void PrintFullName()  // overriding base method
        {
            Console.WriteLine(FirstName + " " + LastName + " - temporary employee");
        }

        // note: without override, base class method runs
    }


    class Program4
    {
        public static void Main()
        {
            Employee[] employees = new Employee[4];  // base-class array

            employees[0] = new Employee();            // base class object
            employees[1] = new FullTimeEmployee();    // derived class1 object
            employees[2] = new PartTimeEmployee();    // derived class2 object
            employees[3] = new TemporaryEmployee();   // derived class3 object

            foreach (var emp in employees)            // iterating through objects
            {
                emp.PrintFullName();                 // runtime polymorphism
            }
        }
    }
}
