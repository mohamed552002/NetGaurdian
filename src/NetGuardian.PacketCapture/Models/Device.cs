using System.Net;

namespace NetGuardian.PacketCapture.Models;

public sealed class Device
{
    public string MacAddress { get; set; } = string.Empty;

    public IPAddress? CurrentIp { get; set; }

    public string? Hostname { get; set; }

    public string? Manufacturer { get; set; }

    public DateTime FirstSeen { get; set; } = DateTime.UtcNow;

    public DateTime LastSeen { get; set; } = DateTime.UtcNow;

    public long UploadBytes { get; set; }

    public long DownloadBytes { get; set; }

    public double UploadSpeed { get; set; }

    public double DownloadSpeed { get; set; }

    public int PacketCount { get; set; }

    public bool IsOnline { get; set; } = true;
}
