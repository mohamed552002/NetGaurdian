namespace NetGuardian.PacketCapture.Models;

public enum PolicyDecision
{
    Allow,
    UploadLimitExceeded,
    DownloadLimitExceeded,
    DeviceBlocked,
    LimitExceeded = UploadLimitExceeded
}
