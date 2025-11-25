using System;

namespace Task3
{
    class Program
    {
        static void Main()
        {
            Printer p = new Printer();
            p.Print("Hello");
            p.Print(99);
            p.Print("Repeat", 3);

            Console.WriteLine("\n--- Teachers ---");

            Teacher nep = new NepaliTeacher("Bishnu");
            Teacher eng = new EnglishTeacher("John");

            nep.Teaching();
            eng.Teaching();

            nep.SalaryInfo();
            eng.SalaryInfo();
        }
    }
}
