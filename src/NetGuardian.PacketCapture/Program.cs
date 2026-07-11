using System.ComponentModel.Design;

public static class Program
{
    public static void Main(string[] args)
    {
        IDeviceDiscoveryService deviceDiscoveryService = new DeviceDiscoveryService();
        var adapters = deviceDiscoveryService.GetAdapters().ToList();
        if (!adapters.Any())
        {
            Console.WriteLine("No network adapters found.");
            return;
        }
        Console.WriteLine("Available Network Adapters:");
        foreach (var adapter in adapters)
        {
            Console.WriteLine($"Name: {adapter.Name}, Description: {adapter.Description}");
        }
        
        
    }
}
