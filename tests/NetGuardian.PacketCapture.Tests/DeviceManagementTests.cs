using System.Net;
using System.Net.NetworkInformation;
using NetGuardian.PacketCapture.Models;
using NetGuardian.PacketCapture.Services;

namespace NetGuardian.PacketCapture.Tests;

public class DeviceManagementTests
{
    [Fact]
    public void Update_TracksDeviceStateAndCounters()
    {
        var manager = new DeviceManager(new PacketDirectionDetector());
        var localIp = IPAddress.Parse("192.168.1.10");
        var packet = new PacketInfo
        {
            SourceMac = PhysicalAddress.Parse("98-0d-51-51-cb-79"),
            SourceIp = localIp,
            DestinationIp = IPAddress.Parse("8.8.8.8"),
            Length = 120,
            Timestamp = DateTime.UtcNow
        };

        manager.Update(packet, localIp);
        var device = manager.GetDevice("98:0d:51:51:cb:79");

        Assert.NotNull(device);
        Assert.Equal("98:0d:51:51:cb:79", device!.MacAddress);
        Assert.Equal(localIp, device.CurrentIp);
        Assert.Equal(120, device.UploadBytes);
        Assert.True(device.IsOnline);
    }

    [Fact]
    public void AddAndFindPolicy_StoresPoliciesByMac()
    {
        var manager = new PolicyManager();
        manager.AddPolicy(new DevicePolicy
        {
            DeviceMac = "98:0d:51:51:cb:79",
            UploadLimitKbps = 25,
            DownloadLimitKbps = 50,
            BlockInternet = false,
            Enabled = true
        });

        var policy = manager.GetPolicy("98:0d:51:51:cb:79");

        Assert.NotNull(policy);
        Assert.Equal(25, policy!.UploadLimitKbps);
        Assert.Equal(50, policy.DownloadLimitKbps);
    }
}
