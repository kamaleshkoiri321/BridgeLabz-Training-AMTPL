using System;

class BuiltInDataTypes
{
    static void Main()
    {
        Console.WriteLine(" C# Built-in Data Types \n");

        // ---------- INTEGER TYPES ----------

        sbyte sb = -10;                // 8-bit signed (-128 to 127)
        byte b = 255;                  // 8-bit unsigned (0 to 255)
        short s = -30000;              // 16-bit signed
        ushort us = 65000;             // 16-bit unsigned
        int i = 100000;                // 32-bit signed
        uint ui = 4000000000;          // 32-bit unsigned
        long l = 922337203685;         // 64-bit signed
        ulong ul = 184467440737;       // 64-bit unsigned

        Console.WriteLine("---- Integer Types ----");
        Console.WriteLine($"sbyte: {sb}");
        Console.WriteLine($"byte: {b}");
        Console.WriteLine($"short: {s}");
        Console.WriteLine($"ushort: {us}");
        Console.WriteLine($"int: {i}");
        Console.WriteLine($"uint: {ui}");
        Console.WriteLine($"long: {l}");
        Console.WriteLine($"ulong: {ul}\n");


        // ---------- FLOATING POINT TYPES ----------

        float f = 3.14f;               // 32-bit floating point
        double d = 123.456;            // 64-bit floating point
        decimal dec = 123.456789m;     // 128-bit high-precision type

        Console.WriteLine("---- Floating Types ----");
        Console.WriteLine($"float: {f}");
        Console.WriteLine($"double: {d}");
        Console.WriteLine($"decimal: {dec}\n");


        // ---------- CHARACTER AND BOOLEAN ----------

        char ch = 'A';                 // Single Unicode character
        bool flag = true;              // Boolean value (true/false)

        Console.WriteLine("---- Char & Boolean ----");
        Console.WriteLine($"char: {ch}");
        Console.WriteLine($"bool: {flag}\n");


        // ---------- STRING TYPES ----------

        string str = "Hello C#";       // String (reference type)
        string? nullableStr = null;    // Nullable string

        Console.WriteLine("---- String Types ----");
        Console.WriteLine($"string: {str}");
        Console.WriteLine($"nullable string: {nullableStr}\n");


        // ---------- OBJECT & DYNAMIC ----------

        object obj = "This is an object";  // object: base type of all types
        dynamic dyn = 123;                  // dynamic: runtime type changes

        Console.WriteLine("---- Object & Dynamic ----");
        Console.WriteLine($"object: {obj}");
        Console.WriteLine($"dynamic: {dyn}\n");


        // ---------- DATE & TIME ----------

        DateTime now = DateTime.Now;   // Stores date & time

        Console.WriteLine("---- DateTime ----");
        Console.WriteLine($"Current Date & Time: {now}");
    }
}
