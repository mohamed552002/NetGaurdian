using System.Net;
using NetGuardian.PacketCapture.Models;

namespace NetGuardian.PacketCapture.Services;

public class TrafficStatisticsService
{
    private readonly Dictionary<IPAddress, DeviceStatistics> _devices = new();
    private readonly IPacketDirectionDetector _directionDetector;
    private readonly ILocalNetworkDetector _localNetworkDetector;
    private readonly Dictionary<IPAddress, BandwidthCalculator> _bandwidth = new();

    public TrafficStatisticsService()
        : this(new PacketDirectionDetector(), new LocalNetworkDetector())
    {
    }

    public TrafficStatisticsService(IPacketDirectionDetector directionDetector)
        : this(directionDetector, new LocalNetworkDetector())
    {
    }

    public TrafficStatisticsService(IPacketDirectionDetector directionDetector, ILocalNetworkDetector localNetworkDetector)
    {
        _directionDetector = directionDetector ?? throw new ArgumentNullException(nameof(directionDetector));
        _localNetworkDetector = localNetworkDetector ?? throw new ArgumentNullException(nameof(localNetworkDetector));
    }

    public void Process(PacketInfo packet, IPAddress localIp, string? deviceName = null)
    {
        if (packet.SourceIp == null || packet.DestinationIp == null)
            return;

        if (!_devices.ContainsKey(localIp))
        {
            _devices[localIp] = new DeviceStatistics
            {
                Address = localIp,
                DeviceName = deviceName
            };
        }

        var stats = _devices[localIp];
        var direction = _directionDetector.Detect(packet, localIp);
        var scope = _localNetworkDetector.Detect(packet, localIp);

        switch (direction)
        {
            case PacketDirection.Upload:
                stats.AddUpload(packet.Length);
                break;

            case PacketDirection.Download:
                stats.AddDownload(packet.Length);
                break;

            case PacketDirection.Unknown:
                break;
        }

        switch (scope)
        {
            case NetworkScope.Local:
                stats.AddLocal(packet.Length);
                break;

            case NetworkScope.Remote:
                stats.AddRemote(packet.Length);
                break;

            case NetworkScope.Unknown:
                break;
        }

        // Update per-device bandwidth calculator
        if (!_bandwidth.TryGetValue(localIp, out var calculator))
        {
            calculator = new BandwidthCalculator();
            _bandwidth[localIp] = calculator;
        }

        calculator.AddPacket(packet, direction);
    }

    public StatisticsSnapshot? GetSnapshot(IPAddress address)
    {
        if (!_devices.TryGetValue(address, out var device))
        {
            return null;
        }

        return new StatisticsSnapshot
        {
            Address = device.Address,
            UploadedBytes = device.UploadedBytes,
            DownloadedBytes = device.DownloadedBytes,
            UploadPackets = device.UploadPackets,
            DownloadPackets = device.DownloadPackets,
            LocalBytes = device.LocalBytes,
            RemoteBytes = device.RemoteBytes,
            LocalPackets = device.LocalPackets,
            RemotePackets = device.RemotePackets
        };
    }

    public void PrintStatistics()
    {
        Console.WriteLine();
        Console.WriteLine("============= Statistics =============");

        foreach (var device in _devices.Values)
        {
            Console.WriteLine($"Device: {device.Address}");
            Console.WriteLine($"Upload  : {device.UploadedBytes:N0} bytes ({device.UploadPackets:N0} packets)");
            Console.WriteLine($"Download: {device.DownloadedBytes:N0} bytes ({device.DownloadPackets:N0} packets)");
            Console.WriteLine($"Total   : {device.TotalPackets:N0} packets");
            Console.WriteLine();
        }
    }

    public BandwidthSnapshot? GetBandwidthSnapshot(IPAddress address, DateTime referenceTime)
    {
        if (!_bandwidth.TryGetValue(address, out var calculator))
            return null;

        return calculator.GetSnapshot(referenceTime);
    }
}