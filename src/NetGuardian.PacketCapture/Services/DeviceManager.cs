using System.Net;
using NetGuardian.PacketCapture.Models;

namespace NetGuardian.PacketCapture.Services;

public interface IDeviceManager
{
    void Update(PacketInfo packet);
    void Update(PacketInfo packet, IPAddress localIp);
    IReadOnlyCollection<Device> GetDevices();
    Device? GetDevice(string? macAddress);
    void RemoveInactiveDevices(TimeSpan? maxIdleTime = null);
}

public sealed class DeviceManager : IDeviceManager
{
    private readonly Dictionary<string, Device> _devices = new(StringComparer.OrdinalIgnoreCase);
    private readonly IPacketDirectionDetector _directionDetector;
    private readonly TimeSpan _defaultInactiveThreshold = TimeSpan.FromMinutes(5);

    public DeviceManager(IPacketDirectionDetector directionDetector)
    {
        _directionDetector = directionDetector ?? throw new ArgumentNullException(nameof(directionDetector));
    }

    public void Update(PacketInfo packet)
    {
        Update(packet, IPAddress.Any);
    }

    public void Update(PacketInfo packet, IPAddress localIp)
    {
        ArgumentNullException.ThrowIfNull(packet);

        var macAddress = NormalizeMacAddress(packet.SourceMac?.ToString() ?? packet.DestinationMac?.ToString());
        if (string.IsNullOrWhiteSpace(macAddress))
        {
            return;
        }

        if (!_devices.TryGetValue(macAddress, out var device))
        {
            device = new Device { MacAddress = macAddress, FirstSeen = DateTime.UtcNow, LastSeen = DateTime.UtcNow };
            _devices[macAddress] = device;
        }

        device.LastSeen = DateTime.UtcNow;
        device.IsOnline = true;
        device.PacketCount++;

        var direction = _directionDetector.Detect(packet, localIp);
        if (direction == PacketDirection.Upload)
        {
            device.UploadBytes += packet.Length;
            device.UploadSpeed = Math.Max(device.UploadSpeed, packet.Length);
        }
        else if (direction == PacketDirection.Download)
        {
            device.DownloadBytes += packet.Length;
            device.DownloadSpeed = Math.Max(device.DownloadSpeed, packet.Length);
        }

        if (packet.SourceIp != null)
        {
            device.CurrentIp = packet.SourceIp;
        }
        else if (packet.DestinationIp != null)
        {
            device.CurrentIp = packet.DestinationIp;
        }
    }

    public IReadOnlyCollection<Device> GetDevices()
    {
        return _devices.Values.ToList();
    }

    public Device? GetDevice(string? macAddress)
    {
        var normalizedMac = NormalizeMacAddress(macAddress);
        return string.IsNullOrWhiteSpace(normalizedMac)
            ? null
            : _devices.TryGetValue(normalizedMac, out var device) ? device : null;
    }

    public void RemoveInactiveDevices(TimeSpan? maxIdleTime = null)
    {
        var threshold = maxIdleTime ?? _defaultInactiveThreshold;
        var expired = _devices.Where(entry => DateTime.UtcNow - entry.Value.LastSeen > threshold).Select(entry => entry.Key).ToList();
        foreach (var key in expired)
        {
            _devices.Remove(key);
        }
    }

    private static string NormalizeMacAddress(string? macAddress)
    {
        if (string.IsNullOrWhiteSpace(macAddress))
        {
            return string.Empty;
        }

        var normalized = new string(macAddress.Where(char.IsLetterOrDigit).ToArray());
        if (normalized.Length == 12)
        {
            return string.Join(":", Enumerable.Range(0, 6).Select(index => normalized.Substring(index * 2, 2).ToLowerInvariant()));
        }

        return normalized.ToLowerInvariant();
    }
}
