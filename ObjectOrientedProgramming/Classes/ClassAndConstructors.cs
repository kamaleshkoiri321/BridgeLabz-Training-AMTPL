using System;

class ClassAndConstructors
{
    // Data Members (Fields)
    string firstName;
    string lastName;
    int age;

    // Parameterized Constructor [2 parameters]
    public ClassAndConstructors(string FirstName, string LastName)
    {
        this.firstName = FirstName;
        this.lastName = LastName;
        this.age = 0;
    }

    // Default Constructor
    public ClassAndConstructors()
    {
        firstName = "First name not provided";
        lastName = "Last name not provided";
        age = 0;
    }

    // Parameterized Constructor [3 parameters]
    public ClassAndConstructors(string FirstName, string LastName, int Age)
    {
        this.firstName = FirstName;
        this.lastName = LastName;
        this.age = Age;
    }

    // Method to print full name
    public void PrintFullName()
    {
        Console.WriteLine("Full name: {0}", this.firstName + " " + this.lastName);
    }

    // Destructor
    ~ClassAndConstructors()
    {
        // Optional cleanup code
    }
}

class Program1
{
    public static void Main()
    {
        ClassAndConstructors C1 = new ClassAndConstructors("Kamalesh", "Koiri");
        C1.PrintFullName();

        ClassAndConstructors C2 = new ClassAndConstructors();
        C2.PrintFullName();

        ClassAndConstructors C3 = new ClassAndConstructors("Rajiv", "Rai", 22);
        C3.PrintFullName();
    }
}
