using NetGuardian.PacketCapture.Models;

namespace NetGuardian.PacketCapture.Services;

public interface IDevicePolicyManager
{
    void AddPolicy(DevicePolicy policy);
    void RemovePolicy(string deviceMac);
    void UpdatePolicy(DevicePolicy policy);
    DevicePolicy? FindPolicyByMac(string? deviceMac);
}

public sealed class DevicePolicyManager : IPolicyManager, IDevicePolicyManager
{
    private readonly Dictionary<string, DevicePolicy> _policies = new(StringComparer.OrdinalIgnoreCase);

    public void AddPolicy(DevicePolicy policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        _policies[policy.NormalizedMacAddress] = policy;
    }

    public void RemovePolicy(string deviceMac)
    {
        var normalizedMac = DevicePolicy.NormalizeMacAddress(deviceMac);
        if (!string.IsNullOrWhiteSpace(normalizedMac))
        {
            _policies.Remove(normalizedMac);
        }
    }

    public void UpdatePolicy(DevicePolicy policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        _policies[policy.NormalizedMacAddress] = policy;
    }

    public DevicePolicy? GetPolicy(string? deviceMac)
    {
        var normalizedMac = DevicePolicy.NormalizeMacAddress(deviceMac);
        return string.IsNullOrWhiteSpace(normalizedMac)
            ? null
            : _policies.TryGetValue(normalizedMac, out var policy) ? policy : null;
    }

    public DevicePolicy? FindPolicyByMac(string? deviceMac)
    {
        return GetPolicy(deviceMac);
    }
}
