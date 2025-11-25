using System;

namespace Task2
{
    class Program
    {
        static void Main()
        {
            Car car = new Car("Toyota", 120, 5);
            Motorcycle bike = new Motorcycle("Yamaha", 95, true);

            car.Start();
            car.DisplayInfo();
            car.Stop();

            Console.WriteLine();

            bike.Start();
            bike.DisplayInfo();
            bike.Stop();
        }
    }
}
