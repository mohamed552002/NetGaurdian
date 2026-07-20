using NetGuardian.PacketCapture.Models;

namespace NetGuardian.PacketCapture.Services;

public interface IPolicyManager
{
    void AddPolicy(DevicePolicy policy);
    void UpdatePolicy(DevicePolicy policy);
    void RemovePolicy(string deviceMac);
    DevicePolicy? GetPolicy(string? deviceMac);
}

public class PolicyManager : IPolicyManager
{
    private readonly Dictionary<string, DevicePolicy> _policies = new(StringComparer.OrdinalIgnoreCase);

    public void AddPolicy(DevicePolicy policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        _policies[policy.NormalizedMacAddress] = policy;
    }

    public void UpdatePolicy(DevicePolicy policy)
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

    public DevicePolicy? GetPolicy(string? deviceMac)
    {
        var normalizedMac = DevicePolicy.NormalizeMacAddress(deviceMac);
        return string.IsNullOrWhiteSpace(normalizedMac)
            ? null
            : _policies.TryGetValue(normalizedMac, out var policy) ? policy : null;
    }
}
