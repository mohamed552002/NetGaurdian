
using SharpPcap;

public class DeviceDiscoveryService : IDeviceDiscoveryService
{
    public IEnumerable<NetworkAdapter> GetAdapters()
    {
        List<NetworkAdapter> adapters = new List<NetworkAdapter>();
        var devices = CaptureDeviceList.Instance;
        var oneDevice = devices[0];
        Console.WriteLine($"First device: {oneDevice.Name}, Description: {oneDevice.Description}");

        Console.WriteLine("Opening...");
        oneDevice.Open();

            Task.Delay(10000).ContinueWith(_ =>
            {
                SharpPcap.PacketArrivalEventHandler handler = (s, e) =>
                        {
                            Console.WriteLine("Packet arrived.");
                            Console.WriteLine($"Packet captured: {e.GetPacket().ToString()}");
                        };
                oneDevice.OnPacketArrival += (sender, e) =>
                    {
                        Console.WriteLine("Capture Starting.");
                        oneDevice.StartCapture();
                        
                        SharpPcap.PacketArrivalEventHandler handler = (s, e) =>
                        {
                            Console.WriteLine("Packet arrived.");
                            Console.WriteLine($"Packet captured: {e.GetPacket().ToString()}");
                        };
                        e.GetPacket();
                        Console.WriteLine(e.Data.ToString());

                        Console.WriteLine("Packet arrived.");
                        Console.WriteLine($"Packet captured: {e.GetPacket().ToString()}");
                    };
                oneDevice.StopCapture();
                Console.WriteLine("Capture stopped.");
            }).Wait();  ;

        
        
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