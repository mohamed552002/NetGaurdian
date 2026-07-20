using System.Net;
using NetGuardian.PacketCapture.Models;
using NetGuardian.PacketCapture.Services;

namespace NetGuardian.PacketCapture.Tests;

public class BandwidthCalculatorTests
{
    [Fact]
    public void GetSnapshot_ComputesBytesPerSecond_ForUploadAndDownload()
    {
        var window = TimeSpan.FromSeconds(10);
        var calculator = new BandwidthCalculator(window);
        var localIp = IPAddress.Parse("192.168.1.10");

        calculator.AddPacket(new PacketInfo
        {
            SourceIp = localIp,
            DestinationIp = IPAddress.Parse("8.8.8.8"),
            Length = 1000,
            Timestamp = DateTime.UtcNow
        }, PacketDirection.Upload);

        calculator.AddPacket(new PacketInfo
        {
            SourceIp = IPAddress.Parse("8.8.8.8"),
            DestinationIp = localIp,
            Length = 2000,
            Timestamp = DateTime.UtcNow
        }, PacketDirection.Download);

        var snapshot = calculator.GetSnapshot(DateTime.UtcNow);

        Assert.Equal(1000, snapshot.UploadBytes);
        Assert.Equal(2000, snapshot.DownloadBytes);
        Assert.Equal(3000, snapshot.TotalBytes);
        Assert.Equal(100, snapshot.UploadBytesPerSecond, 3);
        Assert.Equal(200, snapshot.DownloadBytesPerSecond, 3);
        Assert.Equal(300, snapshot.TotalBytesPerSecond, 3);
    }

    [Fact]
    public void GetSnapshot_PrunesRecordsOutsideWindow()
    {
        var window = TimeSpan.FromSeconds(5);
        var calculator = new BandwidthCalculator(window);
        var now = DateTime.UtcNow;

        calculator.AddPacket(new PacketInfo
        {
            SourceIp = IPAddress.Parse("192.168.1.10"),
            DestinationIp = IPAddress.Parse("8.8.8.8"),
            Length = 500,
            Timestamp = now - TimeSpan.FromSeconds(6)
        }, PacketDirection.Upload);

        calculator.AddPacket(new PacketInfo
        {
            SourceIp = IPAddress.Parse("192.168.1.10"),
            DestinationIp = IPAddress.Parse("8.8.8.8"),
            Length = 1500,
            Timestamp = now - TimeSpan.FromSeconds(2)
        }, PacketDirection.Upload);

        var snapshot = calculator.GetSnapshot(now);

        Assert.Equal(1500, snapshot.UploadBytes);
        Assert.Equal(300, snapshot.UploadBytesPerSecond, 3);
        Assert.Equal(0, snapshot.DownloadBytes);
    }
}
