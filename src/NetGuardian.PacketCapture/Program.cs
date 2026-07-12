using System.ComponentModel.Design;
using SharpPcap;
public static class Program
{
    public static void Main(string[] args)
    {
            var devices = CaptureDeviceList.Instance;

            if (devices.Count == 0)
            {
                Console.WriteLine("No capture devices found.");
                return;
            }

            var device = devices[0];

            Console.WriteLine($"Using: {device.Description}");

            device.Open();

            device.OnPacketArrival += (sender, e) =>
            {
                Console.WriteLine("=================================");
                Console.WriteLine($"Time: {e.Header.Timeval.Date}");
                Console.WriteLine($"Length: {e.Data.Length} bytes");
            };

            Console.WriteLine("Starting capture...");
            device.StartCapture();

            Console.WriteLine("Press ENTER to stop...");
            Console.ReadLine();

            device.StopCapture();
            device.Close();

            Console.WriteLine("Capture stopped.");
                    
        
    }
}
