using System.Net;
using System.Net.NetworkInformation;
using NetGuardian.PacketCapture.Models;
using NetGuardian.PacketCapture.Services;

namespace NetGuardian.PacketCapture.Tests;

public class BandwidthPolicyEngineTests
{
    [Fact]
    public void Evaluate_ReturnsLimitExceeded_WhenUploadExceedsConfiguredLimit()
    {
        var policyManager = new DevicePolicyManager();
        policyManager.AddPolicy(new DevicePolicy("98:0d:51:51:cb:79", 100, 1000, true));

        var engine = new BandwidthPolicyEngine(
            policyManager,
            new PacketDirectionDetector(),
            new BandwidthUsageTracker());

        var localIp = IPAddress.Parse("192.168.1.25");
        var packet = new PacketInfo
        {
            SourceMac = PhysicalAddress.Parse("98-0d-51-51-cb-79"),
            SourceIp = localIp,
            DestinationIp = IPAddress.Parse("8.8.8.8"),
            Length = 150,
            Timestamp = DateTime.UtcNow
        };

        var decision = engine.Evaluate(packet, localIp, DateTime.UtcNow);

        Assert.Equal(PolicyDecision.LimitExceeded, decision);
    }

    [Fact]
    public void Evaluate_ReturnsAllow_WhenTrafficStaysWithinLimit()
    {
        var policyManager = new DevicePolicyManager();
        policyManager.AddPolicy(new DevicePolicy("98:0d:51:51:cb:79", 1000, 1000, true));

        var engine = new BandwidthPolicyEngine(
            policyManager,
            new PacketDirectionDetector(),
            new BandwidthUsageTracker());

        var localIp = IPAddress.Parse("192.168.1.25");
        var packet = new PacketInfo
        {
            SourceMac = PhysicalAddress.Parse("98-0d-51-51-cb-79"),
            SourceIp = localIp,
            DestinationIp = IPAddress.Parse("8.8.8.8"),
            Length = 100,
            Timestamp = DateTime.UtcNow
        };

        var decision = engine.Evaluate(packet, localIp, DateTime.UtcNow);

        Assert.Equal(PolicyDecision.Allow, decision);
    }
}
