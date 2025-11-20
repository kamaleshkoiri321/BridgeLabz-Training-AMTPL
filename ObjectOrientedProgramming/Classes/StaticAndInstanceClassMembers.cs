using System;

class  Circle
{
    static float PI = 3.141F;
    int radius;



    // Constructor
    public Circle(int Radius)
    {
        this.radius = Radius;
    }


    // methods to calculate area of circle
    public float CalculateArea()
    {
        return PI * radius * radius; // fileds value radius
    }

}


class Program3
{
    public static void Main(string[] args)
    {
        Circle C1 = new Circle(5);
        float Area1 = C1.CalculateArea();
        Console.WriteLine("Area of circle = {0}", Area1);


        Circle C2 = new Circle(8);
        float Area2 = C2.CalculateArea();
        Console.WriteLine("Area of circle = {0}", Area2);
    }

}

