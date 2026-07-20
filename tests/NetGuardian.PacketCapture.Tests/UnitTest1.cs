using System.Net;
using NetGuardian.PacketCapture.Models;
using NetGuardian.PacketCapture.Services;

namespace NetGuardian.PacketCapture.Tests;

public class TrafficStatisticsServiceTests
{
    [Fact]
    public void Process_AccumulatesUploadAndDownloadStatistics()
    {
        var service = new TrafficStatisticsService();
        var localIp = IPAddress.Parse("192.168.1.10");

        service.Process(new PacketInfo
        {
            SourceIp = localIp,
            DestinationIp = IPAddress.Parse("8.8.8.8"),
            Length = 120,
            Timestamp = DateTime.UtcNow
        }, localIp);

        service.Process(new PacketInfo
        {
            SourceIp = IPAddress.Parse("8.8.8.8"),
            DestinationIp = localIp,
            Length = 300,
            Timestamp = DateTime.UtcNow
        }, localIp);

        var snapshot = service.GetSnapshot(localIp);

        Assert.NotNull(snapshot);
        Assert.Equal(2, snapshot.TotalPackets);
        Assert.Equal(1, snapshot.UploadPackets);
        Assert.Equal(1, snapshot.DownloadPackets);
        Assert.Equal(120, snapshot.UploadedBytes);
        Assert.Equal(300, snapshot.DownloadedBytes);
    }

    [Fact]
    public void Process_UsesInjectedPacketDirectionDetector()
    {
        var detector = new TestDirectionDetector(PacketDirection.Upload);
        var service = new TrafficStatisticsService(detector);
        var localIp = IPAddress.Parse("192.168.1.10");
        var packet = new PacketInfo
        {
            SourceIp = IPAddress.Parse("10.0.0.1"),
            DestinationIp = localIp,
            Length = 200,
            Timestamp = DateTime.UtcNow
        };

        service.Process(packet, localIp);

        var snapshot = service.GetSnapshot(localIp);

        Assert.NotNull(snapshot);
        Assert.Equal(1, snapshot.UploadPackets);
        Assert.Equal(0, snapshot.DownloadPackets);
        Assert.Equal(200, snapshot.UploadedBytes);
        Assert.Equal(0, snapshot.DownloadedBytes);
    }

    [Fact]
    public void Process_TracksLocalAndRemoteTraffic_ByScope()
    {
        var localNetworkDetector = new LocalNetworkDetector(_ => IPAddress.Parse("255.255.255.0"));
        var service = new TrafficStatisticsService(new PacketDirectionDetector(), localNetworkDetector);
        var localIp = IPAddress.Parse("192.168.1.10");

        service.Process(new PacketInfo
        {
            SourceIp = localIp,
            DestinationIp = IPAddress.Parse("192.168.1.20"),
            Length = 120,
            Timestamp = DateTime.UtcNow
        }, localIp);

        service.Process(new PacketInfo
        {
            SourceIp = IPAddress.Parse("8.8.8.8"),
            DestinationIp = localIp,
            Length = 300,
            Timestamp = DateTime.UtcNow
        }, localIp);

        var snapshot = service.GetSnapshot(localIp);

        Assert.NotNull(snapshot);
        Assert.Equal(120, snapshot.LocalBytes);
        Assert.Equal(300, snapshot.RemoteBytes);
        Assert.Equal(1, snapshot.LocalPackets);
        Assert.Equal(1, snapshot.RemotePackets);
    }

    private sealed class TestDirectionDetector : IPacketDirectionDetector
    {
        private readonly PacketDirection _direction;

        public TestDirectionDetector(PacketDirection direction)
        {
            _direction = direction;
        }

        public PacketDirection Detect(PacketInfo packet, IPAddress localIp)
        {
            return _direction;
        }
    }
}