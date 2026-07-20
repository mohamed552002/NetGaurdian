using System.Net;

namespace NetGuardian.PacketCapture.Models;

public sealed class StatisticsSnapshot
{
    public required IPAddress Address { get; init; }

    public long UploadedBytes { get; init; }

    public long DownloadedBytes { get; init; }

    public long UploadPackets { get; init; }

    public long DownloadPackets { get; init; }

    public long LocalBytes { get; init; }

    public long RemoteBytes { get; init; }

    public long LocalPackets { get; init; }

    public long RemotePackets { get; init; }

    public long TotalPackets => UploadPackets + DownloadPackets;

    public long TotalScopePackets => LocalPackets + RemotePackets;
}
