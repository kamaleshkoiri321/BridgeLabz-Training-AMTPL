using System;

class EscapeSequence
{
    static void Main()
    
    {
        
            Console.WriteLine("1. New Line (\\n):");
            Console.WriteLine("Hello\nWorld");

            Console.WriteLine("\n2. Tab (\\t):");
            Console.WriteLine("Name:\tKamalesh");

            Console.WriteLine("\n3. Backslash (\\\\):");
            Console.WriteLine("Path: C:\\Users\\Kamalesh");

            Console.WriteLine("\n4. Double Quote (\\\"):");
            Console.WriteLine("He said \"Hello\"");

            Console.WriteLine("\n5. Single Quote (\\'):");
            Console.WriteLine("Character: \'A\'");

            Console.WriteLine("\n12. Verbatim String (@):");
            Console.WriteLine(@"C:\Users\Kamalesh\Desktop");
    }
    


    
}

