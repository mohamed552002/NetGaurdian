using System.Net;
using NetGuardian.PacketCapture.Models;
using NetGuardian.PacketCapture.Services;

namespace NetGuardian.PacketCapture.Tests;

public class PacketDirectionDetectorTests
{
    [Fact]
    public void Detect_ReturnsUpload_WhenSourceIpMatchesLocalIp()
    {
        var detector = new PacketDirectionDetector();
        var localIp = IPAddress.Parse("192.168.1.10");
        var packet = new PacketInfo
        {
            SourceIp = localIp,
            DestinationIp = IPAddress.Parse("8.8.8.8"),
            Length = 100,
            Timestamp = DateTime.UtcNow
        };

        var direction = detector.Detect(packet, localIp);

        Assert.Equal(PacketDirection.Upload, direction);
    }

    [Fact]
    public void Detect_ReturnsDownload_WhenDestinationIpMatchesLocalIp()
    {
        var detector = new PacketDirectionDetector();
        var localIp = IPAddress.Parse("192.168.1.10");
        var packet = new PacketInfo
        {
            SourceIp = IPAddress.Parse("8.8.8.8"),
            DestinationIp = localIp,
            Length = 100,
            Timestamp = DateTime.UtcNow
        };

        var direction = detector.Detect(packet, localIp);

        Assert.Equal(PacketDirection.Download, direction);
    }

    [Fact]
    public void Detect_ReturnsUnknown_WhenNeitherIpMatchesLocalIp()
    {
        var detector = new PacketDirectionDetector();
        var localIp = IPAddress.Parse("192.168.1.10");
        var packet = new PacketInfo
        {
            SourceIp = IPAddress.Parse("10.0.0.1"),
            DestinationIp = IPAddress.Parse("8.8.8.8"),
            Length = 100,
            Timestamp = DateTime.UtcNow
        };

        var direction = detector.Detect(packet, localIp);

        Assert.Equal(PacketDirection.Unknown, direction);
    }
}