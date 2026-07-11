public interface IDeviceDiscoveryService
{
    IEnumerable<NetworkAdapter> GetAdapters();
}