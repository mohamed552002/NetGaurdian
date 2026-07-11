
using SharpPcap;

public class DeviceDiscoveryService : IDeviceDiscoveryService
{
    public IEnumerable<NetworkAdapter> GetAdapters()
    {
        List<NetworkAdapter> adapters = new List<NetworkAdapter>();
        var devices = CaptureDeviceList.Instance;
        Console.WriteLine($"Devices found: {devices.Count}");
        foreach (var device in devices)
        {
            adapters.Add(new NetworkAdapter
            {
                Name = device.Name,
                Description = device.Description
            });
        }

        return adapters;
    }
}