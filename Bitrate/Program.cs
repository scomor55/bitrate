/*
================================================================================
Program.cs - Network Bitrate Monitor
================================================================================

This program monitors network traffic (Rx and Tx) for an Arista X-Video device.
It reads the device and NIC data from a JSON file, calculates bitrates, and prints
the results along with alarms if thresholds are exceeded.

The program demonstrates:
- JSON deserialization into C# models
- Tracking received (Rx) and transmitted (Tx) bytes
- Bitrate calculation with 64-bit counter overflow handling
- Simulating network traffic for demonstration purposes
- Separation of concerns (SRP) using dedicated classes

================================================================================
Classes Overview:

1. DeviceInfo
   - Represents a device and its network interfaces
   - Properties:
       - Device: device name (read-only)
       - Model: device model (read-only)
       - NIC: list of NIC entries
   - Methods:
       - AddNic(NicEntry nic): adds a NIC to the device

2. NicEntry
   - Represents a single network interface
   - Properties:
       - Description: interface description
       - MAC: MAC address
       - Timestamp: last measurement time
       - Rx: received bytes
       - Tx: transmitted bytes

3. NetworkBitrateMonitor
   - Coordinates monitoring of the device
   - Responsibilities:
       - Periodically polls NICs at the configured interval
       - Calculates Rx and Tx bitrates using BitrateCalculator
       - Sends results to ConsoleLogger
       - Uses AlarmEvaluator to determine if alarms are needed
   - Methods:
       - Start(): starts monitoring and polling
       - Poll(): called on each timer tick to update measurements
       - SimulatedIncrement(): simulates byte increases
       - PrintDeviceInfo(): prints device and NIC info at startup

4. BitrateCalculator
   - Provides static Calculate method to compute bitrate between two readings
   - Handles 64-bit counter wrap-around automatically
   - Returns bitrate in bits per second

5. AlarmEvaluator
   - Determines alarm level based on current bitrate
   - Returns either Warning, Critical, or null if normal
   - Thresholds can be customized in one place

6. ConsoleLogger
   - Responsible for printing all monitoring information
   - Formats timestamps, Rx/Tx rates, and alarms consistently
   - Handles printing averages every N samples

================================================================================
Usage:

1. JSON File
   - Contains device and NIC data, example:
     {
       "Device": "Arista",
       "Model": "X-Video",
       "NIC": [
         {
           "Description": "Linksys ABR",
           "MAC": "14:91:82:3C:D6:7D",
           "Timestamp": "2020-03-23T18:25:43.511Z",
           "Rx": 3698574500,
           "Tx": 122558800
         }
       ]
     }

2. Main Method
   - Reads and deserializes the JSON into a DeviceInfo object
   - Instantiates NetworkBitrateMonitor with the device and polling frequency
   - Calls Start() to begin monitoring

================================================================================
Notes:

- Polling is set at 2 Hz, meaning measurements occur every 0.5 seconds.
- Separation of concerns ensures that calculation, alarm evaluation, and console logging
  are all handled in their respective classes.
- This structure makes testing easier and the code easier to maintain.
================================================================================
*/


using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Timers;
using Timer = System.Timers.Timer;
using Bitrate.Models;
using Bitrate.Logic;


public static class Program
{
    public static void Main()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        string jsonPath = "device.json"; 
        string json = File.ReadAllText(jsonPath);

        var device = JsonSerializer.Deserialize<DeviceInfo>(json, options)
                     ?? throw new Exception("Failed to parse JSON");

        var monitor = new NetworkBitrateMonitor(device, pollingHz: 2);
        monitor.Start();
    }
}