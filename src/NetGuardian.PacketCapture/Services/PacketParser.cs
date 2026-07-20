using PacketDotNet;
using NetGuardian.PacketCapture.Models;

namespace NetGuardian.PacketCapture.Services;

public static class PacketParser
{
    public static PacketInfo Parse(Packet packet)
    {
        var ethernet = packet.Extract<EthernetPacket>();
        var ipv4 = packet.Extract<IPv4Packet>();
        var ipv6 = packet.Extract<IPv6Packet>();
        var tcp = packet.Extract<TcpPacket>();
        var udp = packet.Extract<UdpPacket>();

        return new PacketInfo
        {
            SourceMac = ethernet?.SourceHardwareAddress,
            DestinationMac = ethernet?.DestinationHardwareAddress,

            SourceIp = ipv4?.SourceAddress ?? ipv6?.SourceAddress,
            DestinationIp = ipv4?.DestinationAddress ?? ipv6?.DestinationAddress,

            NetworkProtocol =
                ipv4 != null ? "IPv4" :
                ipv6 != null ? "IPv6" :
                "Unknown",

            TransportProtocol =
                tcp != null ? "TCP" :
                udp != null ? "UDP" :
                "Other",

            SourcePort = tcp?.SourcePort ?? udp?.SourcePort,
            DestinationPort = tcp?.DestinationPort ?? udp?.DestinationPort,

            Length = packet.Bytes.Length,

            Timestamp = DateTime.Now
        };
    }
}