using System.Net;

namespace NetGuardian.PacketCapture.Models;

public class DeviceStatistics
{
    public required IPAddress Address { get; init; }
    public string? DeviceName { get; init; }

    public long UploadedBytes { get; private set; }

    public long DownloadedBytes { get; private set; }

    public long UploadPackets { get; private set; }

    public long DownloadPackets { get; private set; }

    public long LocalBytes { get; private set; }

    public long RemoteBytes { get; private set; }

    public long LocalPackets { get; private set; }

    public long RemotePackets { get; private set; }

    public long TotalPackets => UploadPackets + DownloadPackets;

    public long TotalScopePackets => LocalPackets + RemotePackets;

    public void AddUpload(int bytes)
    {
        UploadedBytes += bytes;
        UploadPackets++;
    }

    public void AddDownload(int bytes)
    {
        DownloadedBytes += bytes;
        DownloadPackets++;
    }

    public void AddLocal(int bytes)
    {
        LocalBytes += bytes;
        LocalPackets++;
    }

    public void AddRemote(int bytes)
    {
        RemoteBytes += bytes;
        RemotePackets++;
    }
}