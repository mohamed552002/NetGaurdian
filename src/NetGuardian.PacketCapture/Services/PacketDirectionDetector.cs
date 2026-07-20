using System.Net;
using NetGuardian.PacketCapture.Models;

namespace NetGuardian.PacketCapture.Services;

public interface IPacketDirectionDetector
{
    PacketDirection Detect(PacketInfo packet, IPAddress localIp);
}

public sealed class PacketDirectionDetector : IPacketDirectionDetector
{
    public PacketDirection Detect(PacketInfo packet, IPAddress localIp)
    {
        if (packet.SourceIp == null && packet.DestinationIp == null)
        {
            return PacketDirection.Unknown;
        }

        if (packet.SourceIp != null && packet.SourceIp.Equals(localIp) && packet.DestinationIp != null && packet.DestinationIp.Equals(localIp))
        {
            return PacketDirection.Local;
        }

        if (packet.SourceIp != null && packet.SourceIp.Equals(localIp))
        {
            return PacketDirection.Upload;
        }

        if (packet.DestinationIp != null && packet.DestinationIp.Equals(localIp))
        {
            return PacketDirection.Download;
        }

        return PacketDirection.Unknown;
    }
}
