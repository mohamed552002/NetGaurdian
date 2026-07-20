using System.Net.NetworkInformation;
using NetGuardian.PacketCapture.Models;
using NetGuardian.PacketCapture.Services;

namespace NetGuardian.PacketCapture.Tests;

public class DeviceLimitServiceTests
{
    [Fact]
    public void IsTargetDevice_MatchesNormalizedMacAddress()
    {
        var service = new DeviceLimitService();
        var packet = new PacketInfo
        {
            SourceMac = PhysicalAddress.Parse("98-0d-51-51-cb-79"),
            SourceIp = System.Net.IPAddress.Parse("192.168.1.25")
        };

        var isTarget = service.IsTargetDevice(packet, "98:0d:51:51:cb:79");

        Assert.True(isTarget);
    }

    [Fact]
    public void NormalizeMacAddress_ConvertsCommonFormatsToLowercaseColonSeparatedValue()
    {
        var service = new DeviceLimitService();

        var normalized = service.NormalizeMacAddress("98-0D-51-51-CB-79");

        Assert.Equal("98:0d:51:51:cb:79", normalized);
    }

    [Fact]
    public void ShouldThrottle_EnforcesConfiguredKbpsLimit()
    {
        var service = new DeviceLimitService();
        var packet = new PacketInfo
        {
            SourceMac = PhysicalAddress.Parse("98-0d-51-51-cb-79"),
            SourceIp = System.Net.IPAddress.Parse("192.168.1.25"),
            Length = 4000,
            Timestamp = DateTime.UtcNow
        };

        var throttled = service.ShouldThrottle(packet, "98:0d:51:51:cb:79", 25, DateTime.UtcNow, out var message);

        Assert.True(throttled);
        Assert.Contains("Throttling", message);
    }
}
