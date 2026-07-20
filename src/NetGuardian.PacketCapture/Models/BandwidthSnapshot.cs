namespace NetGuardian.PacketCapture.Models;

public sealed class BandwidthSnapshot
{
    public TimeSpan Window { get; init; }

    public double UploadBytesPerSecond { get; init; }

    public double DownloadBytesPerSecond { get; init; }

    public double TotalBytesPerSecond { get; init; }

    public long UploadBytes { get; init; }

    public long DownloadBytes { get; init; }

    public long TotalBytes { get; init; }
}
