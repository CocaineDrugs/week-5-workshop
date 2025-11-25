namespace Task2
{
    public class Vehicle
    {
        public string Brand { get; set; }
        public double Speed { get; set; }

        public Vehicle(string brand, double speed)
        {
            Brand = brand;
            Speed = speed;
        }

        public virtual void Start() => Console.WriteLine($"{Brand} started.");
        public virtual void Stop() => Console.WriteLine($"{Brand} stopped.");
        public virtual void DisplayInfo() =>
            Console.WriteLine($"Brand: {Brand}, Speed: {Speed} km/h");
    }
}
