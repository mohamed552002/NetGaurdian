using NetGuardian.PacketCapture.Models;

namespace NetGuardian.PacketCapture.Services;

public interface IBandwidthCalculator
{
    TimeSpan Window { get; }

    void AddPacket(PacketInfo packet, PacketDirection direction);

    BandwidthSnapshot GetSnapshot(DateTime referenceTime);
}

public sealed class BandwidthCalculator : IBandwidthCalculator
{
    private readonly TimeSpan _window;
    private readonly Queue<BandwidthRecord> _records = new();

    public BandwidthCalculator()
        : this(TimeSpan.FromSeconds(10))
    {
    }

    public BandwidthCalculator(TimeSpan window)
    {
        if (window <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(window), "Window must be greater than zero.");
        }

        _window = window;
    }

    public TimeSpan Window => _window;

    public void AddPacket(PacketInfo packet, PacketDirection direction)
    {
        if (packet == null)
        {
            throw new ArgumentNullException(nameof(packet));
        }

        if (packet.Timestamp == default)
        {
            throw new ArgumentException("Packet timestamp must be set.", nameof(packet));
        }

        var record = new BandwidthRecord(packet.Timestamp, packet.Length, direction);
        _records.Enqueue(record);
    }

    public BandwidthSnapshot GetSnapshot(DateTime referenceTime)
    {
        PruneOldRecords(referenceTime);

        var uploadBytes = 0L;
        var downloadBytes = 0L;

        foreach (var record in _records)
        {
            switch (record.Direction)
            {
                case PacketDirection.Upload:
                    uploadBytes += record.Bytes;
                    break;

                case PacketDirection.Download:
                    downloadBytes += record.Bytes;
                    break;
            }
        }

        var totalBytes = uploadBytes + downloadBytes;
        var seconds = Math.Max(_window.TotalSeconds, 1.0);

        return new BandwidthSnapshot
        {
            Window = _window,
            UploadBytes = uploadBytes,
            DownloadBytes = downloadBytes,
            TotalBytes = totalBytes,
            UploadBytesPerSecond = uploadBytes / seconds,
            DownloadBytesPerSecond = downloadBytes / seconds,
            TotalBytesPerSecond = totalBytes / seconds
        };
    }

    private void PruneOldRecords(DateTime referenceTime)
    {
        while (_records.Count > 0)
        {
            var oldest = _records.Peek();
            if (referenceTime - oldest.Timestamp <= _window)
            {
                break;
            }

            _records.Dequeue();
        }
    }

    private readonly record struct BandwidthRecord(DateTime Timestamp, long Bytes, PacketDirection Direction);
}
