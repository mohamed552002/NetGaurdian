using System.Net;
using NetGuardian.PacketCapture.Models;

namespace NetGuardian.PacketCapture.Services;

public interface IPolicyEngine
{
    PolicyDecision Evaluate(PacketInfo packet, IPAddress localIp);
}

public sealed class PolicyEngine : IPolicyEngine
{
    private readonly IPolicyManager _policyManager;
    private readonly IPacketDirectionDetector _directionDetector;
    private readonly IBandwidthUsageTracker _usageTracker;

    public PolicyEngine(IPolicyManager policyManager, IPacketDirectionDetector directionDetector, IBandwidthUsageTracker usageTracker)
    {
        _policyManager = policyManager ?? throw new ArgumentNullException(nameof(policyManager));
        _directionDetector = directionDetector ?? throw new ArgumentNullException(nameof(directionDetector));
        _usageTracker = usageTracker ?? throw new ArgumentNullException(nameof(usageTracker));
    }

    public PolicyDecision Evaluate(PacketInfo packet, IPAddress localIp)
    {
        ArgumentNullException.ThrowIfNull(packet);
        ArgumentNullException.ThrowIfNull(localIp);

        var policy = FindPolicy(packet);
        if (policy == null || !policy.Enabled)
        {
            return PolicyDecision.Allow;
        }

        if (policy.BlockInternet)
        {
            return PolicyDecision.DeviceBlocked;
        }

        var direction = _directionDetector.Detect(packet, localIp);
        if (direction is PacketDirection.Unknown or PacketDirection.Local)
        {
            return PolicyDecision.Allow;
        }

        _usageTracker.Record(policy.NormalizedMacAddress, direction, packet.Length, DateTime.UtcNow);
        var bytesInWindow = _usageTracker.GetBytesInCurrentWindow(policy.NormalizedMacAddress, direction, DateTime.UtcNow);

        var limitKbps = direction == PacketDirection.Upload ? policy.UploadLimitKbps : policy.DownloadLimitKbps;
        if (limitKbps <= 0)
        {
            return PolicyDecision.Allow;
        }

        var limitBytesPerSecond = limitKbps * 1000 / 8;
        return bytesInWindow > limitBytesPerSecond ?
            (direction == PacketDirection.Upload ? PolicyDecision.UploadLimitExceeded : PolicyDecision.DownloadLimitExceeded) :
            PolicyDecision.Allow;
    }

    private DevicePolicy? FindPolicy(PacketInfo packet)
    {
        return _policyManager.GetPolicy(packet.SourceMac?.ToString())
            ?? _policyManager.GetPolicy(packet.DestinationMac?.ToString());
    }
}
