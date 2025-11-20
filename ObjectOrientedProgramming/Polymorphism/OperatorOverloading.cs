using System;

public class Complex
{
    public int Real { get; set; }
    public int Imaginary { get; set; }

    // Overloading + operator
    public static Complex operator +(Complex c1, Complex c2)
    {
        return new Complex
        {
            Real = c1.Real + c2.Real,
            Imaginary = c1.Imaginary + c2.Imaginary
        };
    }

    // To print complex number easily
    public override string ToString()
    {
        return $"{Real} + {Imaginary}i";
    }
}

class Program5
{
    static void Main()
    {
        Complex c1 = new Complex { Real = 1, Imaginary = 2 };
        Complex c2 = new Complex { Real = 3, Imaginary = 4 };

        Complex c3 = c1 + c2; // Calls overloaded + operator

        Console.WriteLine("sum = " + c3);
    }
}
