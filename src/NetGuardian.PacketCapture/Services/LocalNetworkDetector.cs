using System.Net;
using System.Net.NetworkInformation;
using NetGuardian.PacketCapture.Models;

namespace NetGuardian.PacketCapture.Services;

public interface ILocalNetworkDetector
{
    NetworkScope Detect(PacketInfo packet, IPAddress localIp);

    bool IsLocalNetworkAddress(IPAddress remoteAddress, IPAddress localIp);
}

public sealed class LocalNetworkDetector : ILocalNetworkDetector
{
    private readonly Func<IPAddress, IPAddress?> _maskResolver;

    public LocalNetworkDetector()
        : this(GetLocalNetworkMask)
    {
    }

    public LocalNetworkDetector(Func<IPAddress, IPAddress?> maskResolver)
    {
        _maskResolver = maskResolver ?? throw new ArgumentNullException(nameof(maskResolver));
    }

    public NetworkScope Detect(PacketInfo packet, IPAddress localIp)
    {
        if (packet.SourceIp == null || packet.DestinationIp == null)
        {
            return NetworkScope.Unknown;
        }

        if (packet.SourceIp.Equals(localIp))
        {
            return IsLocalNetworkAddress(packet.DestinationIp, localIp)
                ? NetworkScope.Local
                : NetworkScope.Remote;
        }

        if (packet.DestinationIp.Equals(localIp))
        {
            return IsLocalNetworkAddress(packet.SourceIp, localIp)
                ? NetworkScope.Local
                : NetworkScope.Remote;
        }

        return NetworkScope.Unknown;
    }

    public bool IsLocalNetworkAddress(IPAddress remoteAddress, IPAddress localIp)
    {
        if (remoteAddress == null || localIp == null)
        {
            return false;
        }

        if (remoteAddress.AddressFamily != localIp.AddressFamily)
        {
            return false;
        }

        var subnetMask = _maskResolver(localIp);
        if (subnetMask == null)
        {
            return false;
        }

        return IsSameSubnet(remoteAddress, localIp, subnetMask);
    }

    private static IPAddress? GetLocalNetworkMask(IPAddress localIp)
    {
        foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (nic.OperationalStatus != OperationalStatus.Up)
                continue;

            foreach (var unicast in nic.GetIPProperties().UnicastAddresses)
            {
                if (unicast.Address.Equals(localIp) && unicast.IPv4Mask != null)
                {
                    return unicast.IPv4Mask;
                }
            }
        }

        return null;
    }

    private static bool IsSameSubnet(IPAddress address1, IPAddress address2, IPAddress subnetMask)
    {
        var addressBytes1 = address1.GetAddressBytes();
        var addressBytes2 = address2.GetAddressBytes();
        var maskBytes = subnetMask.GetAddressBytes();

        if (addressBytes1.Length != addressBytes2.Length || addressBytes1.Length != maskBytes.Length)
        {
            return false;
        }

        for (var i = 0; i < addressBytes1.Length; i++)
        {
            if ((addressBytes1[i] & maskBytes[i]) != (addressBytes2[i] & maskBytes[i]))
            {
                return false;
            }
        }

        return true;
    }
}
