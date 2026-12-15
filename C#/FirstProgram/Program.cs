using System;

class Program
{
    static void Main()
    {
        //Console.WriteLine("Hello World!");
        Console.Write("Enter Your Name : ");
        string Name = Console.ReadLine();
        Console.WriteLine("Hello {0}",Name);
        Console.WriteLine("Hello " + Name);
        Console.WriteLine($"Hello {Name}");
    }
}