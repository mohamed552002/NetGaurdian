# Phase 01 - Packet Capture

## Goal
Capture live packets from a network adapter using SharpPcap.

## Completed
- Installed Npcap
- Installed SharpPcap
- Enumerated adapters
- Selected a capture device
- Opened the adapter
- Registered OnPacketArrival
- Started live capture
- Displayed packet timestamp
- Displayed packet length
- Stopped capture safely

## Lessons Learned
- Event handlers must be registered before StartCapture().
- StartCapture() begins asynchronous packet capture.
- The console application must remain running while capturing.
- Capture lifecycle:
  1. Open
  2. Subscribe events
  3. StartCapture
  4. Receive packets
  5. StopCapture
  6. Close

## Next Phase
Use PacketDotNet to decode Ethernet, IPv4, TCP, and UDP packets.