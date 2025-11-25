using System;

namespace Task5
{
    class Program
    {
        static void Main()
        {
            ElectronicsStore store = new ElectronicsStore();

            store.AddDevice(new Laptop("Dell", 1200));
            store.AddDevice(new Smartphone("Samsung", 800));

            store.ShowAllDevices();
        }
    }
}
