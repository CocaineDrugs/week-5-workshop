using System;

namespace Task4
{
    class Program
    {
        static void Main()
        {
            VehicleBase car = new CarVehicle();
            VehicleBase bike = new BikeVehicle();

            car.Display();
            car.StartEngine();
            car.StopEngine();

            Console.WriteLine();

            bike.Display();
            bike.StartEngine();
            bike.StopEngine();
        }
    }
}
