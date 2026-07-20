using System.Net;
using NetGuardian.PacketCapture.Models;
using NetGuardian.PacketCapture.Services;

namespace NetGuardian.PacketCapture.Tests;

public class TrafficStatisticsBandwidthIntegrationTests
{
    [Fact]
    public void TrafficStatisticsService_ExposesBandwidthSnapshot_ForDevice()
    {
        var service = new TrafficStatisticsService();
        var localIp = IPAddress.Parse("192.168.1.10");

        service.Process(new PacketInfo
        {
            SourceIp = localIp,
            DestinationIp = IPAddress.Parse("8.8.8.8"),
            Length = 1000,
            Timestamp = DateTime.UtcNow
        }, localIp);

        service.Process(new PacketInfo
        {
            SourceIp = IPAddress.Parse("8.8.8.8"),
            DestinationIp = localIp,
            Length = 2000,
            Timestamp = DateTime.UtcNow
        }, localIp);

        var snapshot = service.GetBandwidthSnapshot(localIp, DateTime.UtcNow);

        Assert.NotNull(snapshot);
        Assert.Equal(1000, snapshot.UploadBytes);
        Assert.Equal(2000, snapshot.DownloadBytes);
    }
}
