namespace NetGuardian.PacketCapture.Models;

public sealed class DevicePolicy
{
    public DevicePolicy()
    {
    }

    public DevicePolicy(string deviceMac, long uploadLimitBytesPerSecond, long downloadLimitBytesPerSecond, bool enabled)
    {
        DeviceMac = NormalizeMacAddress(deviceMac);
        UploadLimitKbps = (int)Math.Max(0, Math.Round(uploadLimitBytesPerSecond * 8.0 / 1000.0));
        DownloadLimitKbps = (int)Math.Max(0, Math.Round(downloadLimitBytesPerSecond * 8.0 / 1000.0));
        Enabled = enabled;
    }

    public string DeviceMac { get; set; } = string.Empty;

    public int UploadLimitKbps { get; set; }

    public int DownloadLimitKbps { get; set; }

    public bool BlockInternet { get; set; }

    public bool Enabled { get; set; } = true;

    public string NormalizedMacAddress => NormalizeMacAddress(DeviceMac);

    public bool MatchesMacAddress(string? deviceMac)
    {
        return string.Equals(NormalizedMacAddress, NormalizeMacAddress(deviceMac), StringComparison.OrdinalIgnoreCase);
    }

    public static string NormalizeMacAddress(string? deviceMac)
    {
        if (string.IsNullOrWhiteSpace(deviceMac))
        {
            return string.Empty;
        }

        var normalized = new string(deviceMac.Where(char.IsLetterOrDigit).ToArray());
        if (normalized.Length == 12)
        {
            return string.Join(":", Enumerable.Range(0, 6).Select(index => normalized.Substring(index * 2, 2).ToLowerInvariant()));
        }

        return normalized.ToLowerInvariant();
    }
}
