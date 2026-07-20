
using System.Net;
using Microsoft.Extensions.DependencyInjection;
using PacketDotNet;
using SharpPcap;
using NetGuardian.PacketCapture.Models;
using NetGuardian.PacketCapture.Services;

public static class Program
{
    public static void Main(string[] args)
    {
        var targetMac = ParseTargetMac(args);
        var kbpsLimit = ParseKbpsLimit(args);
        var devices = CaptureDeviceList.Instance;

        if (devices.Count == 0)
        {
            Console.WriteLine("No capture devices found.");
            return;
        }

        var device = devices[0];

        Console.WriteLine($"Using: {device.Description}");

        var serviceProvider = BuildServiceProvider();
        var policyManager = serviceProvider.GetRequiredService<IPolicyManager>();
        var deviceManager = serviceProvider.GetRequiredService<IDeviceManager>();
        var policyEngine = serviceProvider.GetRequiredService<IPolicyEngine>();
        var directionDetector = serviceProvider.GetRequiredService<IPacketDirectionDetector>();
        var localNetworkDetector = serviceProvider.GetRequiredService<ILocalNetworkDetector>();
        var statistics = serviceProvider.GetRequiredService<TrafficStatisticsService>();

        if (!string.IsNullOrWhiteSpace(targetMac))
        {
            if (kbpsLimit > 0)
            {
                policyManager.AddPolicy(new DevicePolicy
                {
                    DeviceMac = targetMac,
                    UploadLimitKbps = kbpsLimit,
                    DownloadLimitKbps = kbpsLimit,
                    BlockInternet = false,
                    Enabled = true
                });
                Console.WriteLine($"Configured policy for {targetMac}: {kbpsLimit} kbps");
            }
            else
            {
                Console.WriteLine($"Monitoring device with MAC: {targetMac}");
            }
        }

        device.Open();

        var localIp = NetworkHelper.GetLocalIPv4();

        if (localIp == null)
        {
            Console.WriteLine("Unable to determine local IP.");
            return;
        }

        device.OnPacketArrival += (sender, e) =>
        {
            var packet = Packet.ParsePacket(
                e.GetPacket().LinkLayerType,
                e.Data.ToArray());

            var info = PacketParser.Parse(packet);
            deviceManager.Update(info, localIp);

            if (!string.IsNullOrWhiteSpace(targetMac) && kbpsLimit > 0)
            {
                var decision = policyEngine.Evaluate(info, localIp);
                if (decision != PolicyDecision.Allow)
                {
                    Console.WriteLine($"Policy decision: {decision} for {targetMac}");
                }
            }

            ConsolePrinter.Print(info, localIp, directionDetector, localNetworkDetector, device.Name);

            statistics.Process(info, localIp, device.Name);
        };

        Console.WriteLine("Starting capture...");
        device.StartCapture();

        Console.WriteLine("Press ENTER to stop...");
        Console.ReadLine();

        device.StopCapture();
        device.Close();

        Console.WriteLine();
        statistics.PrintStatistics();

        Console.WriteLine("Capture stopped.");
    }

    private static ServiceProvider BuildServiceProvider()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IPacketDirectionDetector, PacketDirectionDetector>();
        services.AddSingleton<ILocalNetworkDetector, LocalNetworkDetector>();
        services.AddSingleton<IBandwidthUsageTracker, BandwidthUsageTracker>();
        services.AddSingleton<IDeviceManager, DeviceManager>();
        services.AddSingleton<IPolicyManager, PolicyManager>();
        services.AddSingleton<IPolicyEngine, PolicyEngine>();
        services.AddSingleton<TrafficStatisticsService>();
        return services.BuildServiceProvider();
    }

    private static string? ParseTargetMac(string[] args)
    {
        for (var index = 0; index < args.Length; index++)
        {
            var arg = args[index];
            if (arg.StartsWith("--limit-mac=", StringComparison.OrdinalIgnoreCase))
            {
                return arg[(arg.IndexOf('=') + 1)..].Trim();
            }

            if (arg.Equals("--limit-mac", StringComparison.OrdinalIgnoreCase) && index + 1 < args.Length)
            {
                return args[index + 1].Trim();
            }
        }

        return null;
    }

    private static int ParseKbpsLimit(string[] args)
    {
        for (var index = 0; index < args.Length; index++)
        {
            var arg = args[index];
            if (arg.StartsWith("--limit-kbps=", StringComparison.OrdinalIgnoreCase))
            {
                return int.TryParse(arg[(arg.IndexOf('=') + 1)..].Trim(), out var kbps) ? kbps : 0;
            }

            if (arg.Equals("--limit-kbps", StringComparison.OrdinalIgnoreCase) && index + 1 < args.Length)
            {
                return int.TryParse(args[index + 1].Trim(), out var kbps) ? kbps : 0;
            }
        }

        return 0;
    }
}
