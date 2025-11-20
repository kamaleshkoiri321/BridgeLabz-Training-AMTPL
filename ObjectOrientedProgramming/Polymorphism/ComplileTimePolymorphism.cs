using System;

public class CompileTimePolymorphism
{
    // 1. Overloading by Number of Parameters
    public void Print(int a)
    {
        Console.WriteLine($"One int: {a}");
    }
    public void Print(int a, int b)
    {
        Console.WriteLine($"Two ints: {a}, {b}");
    }




    // 2. Overloading by Parameter Data Types
    public void Print(string text)
    {
        Console.WriteLine($"Text: {text}");
    }
    public void Print(double value)
    {
        Console.WriteLine($"Double: {value}");
    }




    // 3. Overloading by Parameter Arrangement (Order)
    public void Print(int a, string text)
    {
        Console.WriteLine($"Int then string: {a}, {text}");
    }
    public void Print(string text, int a)
    {
        Console.WriteLine($"String then int: {text}, {a}");
    }
}





class Program5
{
    static void Main()
    {
        CompileTimePolymorphism demo = new CompileTimePolymorphism();

        // 1. Number of Parameters
        demo.Print(42);           // One int
        demo.Print(5, 7);         // Two ints

        // 2. Data Types
        demo.Print("Hello");     // Text
        demo.Print(3.1415);       // Double

        // 3. Arrangement (Order)
        demo.Print(21, "A");    // Int, string
        demo.Print("B", 22);    // String, int
    }
}
