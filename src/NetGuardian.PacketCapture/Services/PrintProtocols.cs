using System.Net;
using NetGuardian.PacketCapture.Models;

namespace NetGuardian.PacketCapture.Services;

public static class ConsolePrinter
{
    public static void Print(PacketInfo info)
        => Print(info, null, null, null, null);

    public static void Print(PacketInfo info, IPAddress? localIp, IPacketDirectionDetector? directionDetector, ILocalNetworkDetector? localNetworkDetector, string? deviceName = null)
    {
        Console.WriteLine("==================================================");

        Console.WriteLine($"Source MAC        : {info.SourceMac}");
        Console.WriteLine($"Destination MAC   : {info.DestinationMac}");

        Console.WriteLine();

        Console.WriteLine($"Network Protocol  : {info.NetworkProtocol}");
        Console.WriteLine($"Transport Protocol: {info.TransportProtocol}");

        Console.WriteLine();

        Console.WriteLine($"Source IP         : {info.SourceIp}");
        Console.WriteLine($"Destination IP    : {info.DestinationIp}");

        if (info.SourcePort.HasValue)
        {
            Console.WriteLine($"Source Port       : {info.SourcePort}");
            Console.WriteLine($"Destination Port  : {info.DestinationPort}");
        }

        Console.WriteLine($"Length            : {info.Length} bytes");
        Console.WriteLine($"Timestamp         : {info.Timestamp}");

        if (localIp != null && directionDetector != null)
        {
            var dir = directionDetector.Detect(info, localIp);
            Console.WriteLine($"Direction         : {dir}");
        }

        if (localIp != null && localNetworkDetector != null)
        {
            var scope = localNetworkDetector.Detect(info, localIp);
            Console.WriteLine($"Scope             : {scope}");
        }

        if (!string.IsNullOrEmpty(deviceName))
        {
            Console.WriteLine($"Capture Device    : {deviceName}");
        }

        Console.WriteLine("==================================================");
    }
}