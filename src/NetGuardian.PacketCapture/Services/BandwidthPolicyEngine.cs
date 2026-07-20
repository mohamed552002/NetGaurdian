using System.Net;
using NetGuardian.PacketCapture.Models;

namespace NetGuardian.PacketCapture.Services;

public interface IBandwidthPolicyEngine
{
    PolicyDecision Evaluate(PacketInfo packet, IPAddress localIp, DateTime currentTime);
}

public sealed class BandwidthPolicyEngine : IBandwidthPolicyEngine
{
    private readonly IPolicyManager _policyManager;
    private readonly IPacketDirectionDetector _directionDetector;
    private readonly IBandwidthUsageTracker _usageTracker;

    public BandwidthPolicyEngine()
        : this(new PolicyManager(), new PacketDirectionDetector(), new BandwidthUsageTracker())
    {
    }

    public BandwidthPolicyEngine(IPolicyManager policyManager, IPacketDirectionDetector directionDetector, IBandwidthUsageTracker usageTracker)
    {
        _policyManager = policyManager ?? throw new ArgumentNullException(nameof(policyManager));
        _directionDetector = directionDetector ?? throw new ArgumentNullException(nameof(directionDetector));
        _usageTracker = usageTracker ?? throw new ArgumentNullException(nameof(usageTracker));
    }

    public PolicyDecision Evaluate(PacketInfo packet, IPAddress localIp, DateTime currentTime)
    {
        ArgumentNullException.ThrowIfNull(packet);
        ArgumentNullException.ThrowIfNull(localIp);

        var direction = _directionDetector.Detect(packet, localIp);
        if (direction is PacketDirection.Local or PacketDirection.Unknown)
        {
            return PolicyDecision.Allow;
        }

        var policy = FindPolicy(packet);
        if (policy == null || !policy.Enabled)
        {
            return PolicyDecision.Allow;
        }

        if (policy.BlockInternet)
        {
            return PolicyDecision.DeviceBlocked;
        }

        var limitKbps = direction == PacketDirection.Upload ? policy.UploadLimitKbps : policy.DownloadLimitKbps;
        if (limitKbps <= 0)
        {
            return PolicyDecision.Allow;
        }

        _usageTracker.Record(policy.NormalizedMacAddress, direction, packet.Length, currentTime);

        var bytesInWindow = _usageTracker.GetBytesInCurrentWindow(policy.NormalizedMacAddress, direction, currentTime);
        var limitBytesPerSecond = limitKbps * 1000 / 8;
        return bytesInWindow > limitBytesPerSecond
            ? (direction == PacketDirection.Upload ? PolicyDecision.UploadLimitExceeded : PolicyDecision.DownloadLimitExceeded)
            : PolicyDecision.Allow;
    }

    private DevicePolicy? FindPolicy(PacketInfo packet)
    {
        return _policyManager.GetPolicy(packet.SourceMac?.ToString())
            ?? _policyManager.GetPolicy(packet.DestinationMac?.ToString());
    }
}
