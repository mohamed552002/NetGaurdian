using System.Net.NetworkInformation;
using System.Net;
using System.Net.Sockets;

public static class NetworkHelper
{
    public static IPAddress? GetLocalIPv4()
    {
        foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (nic.OperationalStatus != OperationalStatus.Up)
                continue;

            foreach (var ip in nic.GetIPProperties().UnicastAddresses)
            {
                if (ip.Address.AddressFamily == AddressFamily.InterNetwork &&
                    !IPAddress.IsLoopback(ip.Address))
                {
                    return ip.Address;
                }
            }
        }

        return null;
    }
}