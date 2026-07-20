using NetGuardian.PacketCapture.Models;

namespace NetGuardian.PacketCapture.Services;

public interface IEnforcementProvider
{
    Task ApplyPolicyAsync(PacketInfo packet, PolicyDecision decision);
}
