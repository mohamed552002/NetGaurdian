using System.Net;
using NetGuardian.PacketCapture.Models;

namespace NetGuardian.PacketCapture.Services;

public sealed class DeviceLimitService
{
    private readonly IPolicyManager _policyManager;
    private readonly IPolicyEngine _policyEngine;

    public DeviceLimitService()
        : this(new PolicyManager(), null)
    {
    }

    public DeviceLimitService(IPolicyManager? policyManager, IPolicyEngine? policyEngine)
    {
        _policyManager = policyManager ?? throw new ArgumentNullException(nameof(policyManager));
        _policyEngine = policyEngine ?? new PolicyEngine(_policyManager, new PacketDirectionDetector(), new BandwidthUsageTracker());
    }

    public bool IsTargetDevice(PacketInfo info, string targetMacAddress)
    {
        return NormalizeMacAddress(info.SourceMac?.ToString()) == NormalizeMacAddress(targetMacAddress)
            || NormalizeMacAddress(info.DestinationMac?.ToString()) == NormalizeMacAddress(targetMacAddress);
    }

    public string NormalizeMacAddress(string? macAddress)
    {
        return DevicePolicy.NormalizeMacAddress(macAddress);
    }

    public bool ShouldThrottle(PacketInfo info, string targetMacAddress, int maxKbps, DateTime currentTime, out string message)
    {
        if (!IsTargetDevice(info, targetMacAddress) || maxKbps <= 0)
        {
            message = string.Empty;
            return false;
        }

        var normalizedMac = NormalizeMacAddress(targetMacAddress);
        var policy = new DevicePolicy
        {
            DeviceMac = normalizedMac,
            UploadLimitKbps = maxKbps,
            DownloadLimitKbps = maxKbps,
            BlockInternet = false,
            Enabled = true
        };
        _policyManager.AddPolicy(policy);

        var decision = _policyEngine.Evaluate(info, ResolveDeviceIp(info) ?? IPAddress.Any);
        message = decision == PolicyDecision.LimitExceeded
            ? $"Throttling {normalizedMac} to {maxKbps} kbps."
            : string.Empty;

        return decision == PolicyDecision.LimitExceeded;
    }

    public bool TryLimitDevice(PacketInfo info, string targetMacAddress, out string message)
    {
        return ShouldThrottle(info, targetMacAddress, 25, DateTime.UtcNow, out message);
    }

    public IPAddress? ResolveDeviceIp(PacketInfo info)
    {
        return info.SourceIp ?? info.DestinationIp;
    }
}
