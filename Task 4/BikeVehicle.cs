namespace Task4
{
    public class BikeVehicle : VehicleBase
    {
        public override void StartEngine() =>
            Console.WriteLine("Bike engine started.");

        public override void StopEngine() =>
            Console.WriteLine("Bike engine stopped.");
    }
}
