# NetGuardian Development Log
# Phase 02 — Packet Parsing & Internal Architecture

## Goal

The goal of this phase was to move beyond simply capturing packets and begin building the internal architecture of NetGuardian.

Instead of directly printing captured packets, we introduced an internal data model (`PacketInfo`) that represents a network packet in a clean, application-specific format.

This separates the networking library from the rest of the application and lays the foundation for future features like bandwidth monitoring, traffic analysis, filtering, exporting logs, and graphical interfaces.

---

# What We Learned

## SharpPcap

SharpPcap is responsible only for:

- Discovering adapters
- Opening network devices
- Capturing packets
- Raising events whenever a packet arrives

Example:

```text
Network Card
      │
      ▼
SharpPcap
      │
OnPacketArrival Event
```

SharpPcap knows nothing about TCP, UDP, HTTP, or applications.

---

## PacketDotNet

PacketDotNet parses raw packet bytes into protocol objects.

Example:

```text
Raw Bytes

↓

Ethernet

↓

IPv4

↓

TCP
```

Instead of manually reading bytes, PacketDotNet provides strongly typed classes such as:

- EthernetPacket
- IPv4Packet
- IPv6Packet
- TcpPacket
- UdpPacket

Example:

```csharp
var ethernet = packet.Extract<EthernetPacket>();
var ipv4 = packet.Extract<IPv4Packet>();
var tcp = packet.Extract<TcpPacket>();
```

---

# Why PacketInfo Exists

Initially, packet information was printed directly after capture.

Example:

```
Packet

↓

Console.WriteLine(...)
```

This approach tightly couples packet parsing with the user interface.

To improve the architecture we introduced our own model:

```
Packet

↓

PacketParser

↓

PacketInfo
```

PacketInfo represents the data our application cares about, independent of SharpPcap and PacketDotNet.

Current properties include:

- Source MAC
- Destination MAC
- Source IP
- Destination IP
- Network Protocol
- Transport Protocol
- Source Port
- Destination Port
- Packet Length
- Timestamp

---

# PacketParser

PacketParser is responsible for converting a PacketDotNet.Packet into our own PacketInfo object.

Responsibilities:

- Extract Ethernet information
- Extract IPv4 or IPv6 information
- Extract TCP or UDP information
- Populate PacketInfo
- Never print anything
- Never contain UI logic

Single Responsibility:

```
PacketDotNet.Packet

↓

PacketParser

↓

PacketInfo
```

---

# ConsolePrinter

ConsolePrinter exists only to display information.

Responsibilities:

- Receive PacketInfo
- Format text
- Print to console

It never communicates with SharpPcap directly.

This means future user interfaces can replace ConsolePrinter without changing the parser.

Examples:

- Avalonia Desktop
- MAUI Mobile
- ASP.NET Dashboard
- REST API

---

# Current Architecture

```
                SharpPcap
                     │
                     ▼
           PacketDotNet.Packet
                     │
                     ▼
              PacketParser
                     │
                     ▼
                PacketInfo
               /          \
              /            \
             ▼              ▼
ConsolePrinter     TrafficStatisticsService
```

This architecture follows the Single Responsibility Principle.

Each component has one clear job.

---

# Why This Design Is Better

Instead of writing code like this:

```
Capture Packet

↓

Extract Data

↓

Print Data

↓

Repeat
```

We now have reusable layers.

Any future component can use PacketInfo without knowing anything about packet capture.

Examples:

- Live bandwidth monitor
- Device tracking
- Export to JSON
- Export to CSV
- Save to database
- Machine Learning
- Intrusion Detection

---

# Current Packet Flow

```
Network Card

↓

SharpPcap

↓

OnPacketArrival

↓

PacketDotNet

↓

PacketParser

↓

PacketInfo

↓

ConsolePrinter

↓

TrafficStatisticsService
```

---

# Lessons Learned

During this phase we learned:

- Difference between packet capture and packet parsing
- OSI protocol layers
- Ethernet packets
- IPv4 packets
- IPv6 packets
- TCP packets
- UDP packets
- Strongly typed packet extraction
- Why architecture matters more than console output
- Separating business logic from infrastructure

---

# Next Phase

Phase 03 focuses on building the Statistics Engine.

Objectives:

- Detect upload traffic
- Detect download traffic
- Count transferred bytes
- Track traffic per device
- Maintain live statistics
- Prepare data for the future UI

Expected new components:

- DeviceStatistics
- TrafficStatisticsService
- NetworkHelper
- Live Dashboard

---

# Progress

Completed:

- Device Discovery ✅
- Packet Capture ✅
- Packet Parsing ✅
- PacketInfo Model ✅
- Console Printer ✅

Next:

⬜ Statistics Engine

⬜ Live Dashboard

⬜ Application Detection

⬜ Device Identification

⬜ Avalonia Desktop UI

⬜ Mobile Companion

⬜ Database

⬜ AI Analysis