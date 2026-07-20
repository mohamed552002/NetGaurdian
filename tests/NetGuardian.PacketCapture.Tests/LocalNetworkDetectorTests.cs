using System.Net;
using NetGuardian.PacketCapture.Models;
using NetGuardian.PacketCapture.Services;

namespace NetGuardian.PacketCapture.Tests;

public class LocalNetworkDetectorTests
{
    [Fact]
    public void Detect_ReturnsLocal_WhenRemoteAddressIsOnSameSubnet()
    {
        var detector = new LocalNetworkDetector(_ => IPAddress.Parse("255.255.255.0"));
        var localIp = IPAddress.Parse("192.168.1.10");
        var packet = new PacketInfo
        {
            SourceIp = localIp,
            DestinationIp = IPAddress.Parse("192.168.1.20"),
            Length = 100,
            Timestamp = DateTime.UtcNow
        };

        var result = detector.Detect(packet, localIp);

        Assert.Equal(NetworkScope.Local, result);
    }

    [Fact]
    public void Detect_ReturnsRemote_WhenRemoteAddressIsOutsideLocalSubnet()
    {
        var detector = new LocalNetworkDetector(_ => IPAddress.Parse("255.255.255.0"));
        var localIp = IPAddress.Parse("192.168.1.10");
        var packet = new PacketInfo
        {
            SourceIp = localIp,
            DestinationIp = IPAddress.Parse("10.0.0.5"),
            Length = 100,
            Timestamp = DateTime.UtcNow
        };

        var result = detector.Detect(packet, localIp);

        Assert.Equal(NetworkScope.Remote, result);
    }

    [Fact]
    public void Detect_ReturnsUnknown_WhenNeitherEndpointMatchesLocalIp()
    {
        var detector = new LocalNetworkDetector(_ => IPAddress.Parse("255.255.255.0"));
        var localIp = IPAddress.Parse("192.168.1.10");
        var packet = new PacketInfo
        {
            SourceIp = IPAddress.Parse("10.0.0.5"),
            DestinationIp = IPAddress.Parse("8.8.8.8"),
            Length = 100,
            Timestamp = DateTime.UtcNow
        };

        var result = detector.Detect(packet, localIp);

        Assert.Equal(NetworkScope.Unknown, result);
    }
}