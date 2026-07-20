using NetGuardian.PacketCapture.Models;

namespace NetGuardian.PacketCapture.Services;

public interface IBandwidthUsageTracker
{
    void Record(string deviceMac, PacketDirection direction, int packetLength, DateTime currentTime);
    long GetBytesInCurrentWindow(string deviceMac, PacketDirection direction, DateTime currentTime);
}

public sealed class BandwidthUsageTracker : IBandwidthUsageTracker
{
    private readonly Dictionary<string, UsageWindow> _windows = new(StringComparer.OrdinalIgnoreCase);

    public void Record(string deviceMac, PacketDirection direction, int packetLength, DateTime currentTime)
    {
        var normalizedMac = DevicePolicy.NormalizeMacAddress(deviceMac);
        if (string.IsNullOrWhiteSpace(normalizedMac))
        {
            return;
        }

        var key = BuildKey(normalizedMac, direction);
        if (!_windows.TryGetValue(key, out var window))
        {
            window = new UsageWindow();
            _windows[key] = window;
        }

        window.ResetIfExpired(currentTime);
        window.Bytes += packetLength;
    }

    public long GetBytesInCurrentWindow(string deviceMac, PacketDirection direction, DateTime currentTime)
    {
        var normalizedMac = DevicePolicy.NormalizeMacAddress(deviceMac);
        if (string.IsNullOrWhiteSpace(normalizedMac))
        {
            return 0;
        }

        var key = BuildKey(normalizedMac, direction);
        if (!_windows.TryGetValue(key, out var window))
        {
            return 0;
        }

        window.ResetIfExpired(currentTime);
        return window.Bytes;
    }

    private static string BuildKey(string deviceMac, PacketDirection direction)
    {
        return $"{deviceMac}:{direction}";
    }

    private sealed class UsageWindow
    {
        public DateTime WindowStart { get; private set; } = DateTime.UtcNow;
        public long Bytes { get; set; }

        public void ResetIfExpired(DateTime currentTime)
        {
            if (currentTime - WindowStart > TimeSpan.FromSeconds(1))
            {
                WindowStart = currentTime;
                Bytes = 0;
            }
        }
    }
}
