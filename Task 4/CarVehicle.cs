namespace Task4
{
    public class CarVehicle : VehicleBase
    {
        public override void StartEngine() =>
            Console.WriteLine("Car engine started.");

        public override void StopEngine() =>
            Console.WriteLine("Car engine stopped.");
    }
}
