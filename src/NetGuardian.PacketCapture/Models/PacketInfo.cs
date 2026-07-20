using System.Net;
using System.Net.NetworkInformation;

namespace NetGuardian.PacketCapture.Models;

public class PacketInfo
{
    public PhysicalAddress? SourceMac { get; init; }

    public PhysicalAddress? DestinationMac { get; init; }

    public IPAddress? SourceIp { get; init; }

    public IPAddress? DestinationIp { get; init; }

    public string NetworkProtocol { get; init; } = string.Empty;

    public string TransportProtocol { get; init; } = string.Empty;

    public int? SourcePort { get; init; }

    public int? DestinationPort { get; init; }

    public int Length { get; init; }

    public DateTime Timestamp { get; init; }
}