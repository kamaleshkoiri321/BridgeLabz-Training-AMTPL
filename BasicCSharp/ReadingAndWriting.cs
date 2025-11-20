using System;

class ReadingAndWriting
{
    static void Main(string[] args) 
    {
        Console.WriteLine("Enter your firstname : ");
        string FirstName = Console.ReadLine();

        Console.WriteLine("Enter your lastname : ");
        string LastName = Console.ReadLine();

        //Console.WriteLine("My name is " + UserName);
        Console.WriteLine("My name is {0} {1} ",FirstName , LastName);
    }
}