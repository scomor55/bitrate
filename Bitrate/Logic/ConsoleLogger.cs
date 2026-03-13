using Bitrate.Enums;
using Bitrate.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bitrate.Logic
{
    public static class ConsoleLogger
    {
        public static void PrintDevice(DeviceInfo device)
        {
            Console.WriteLine($"Device: {device.Device}");
            Console.WriteLine($"Model : {device.Model}");
            var nic = device.NIC[0];
            Console.WriteLine($"NIC   : {nic.Description} ({nic.MAC})");
        }

        public static void PrintBitrate(DateTime timestamp, double rxMbps, double txMbps, AlarmLevel? rxAlarm, AlarmLevel? txAlarm)
        {
            string line = $"{timestamp:HH:mm:ss.fff} | RX: {rxMbps:F2} Mbps  | TX: {txMbps:F2} Mbps";
            if (rxAlarm != null)
                line += $" | RX [{rxAlarm}]";
            if (txAlarm != null)
                line += $" | TX [{txAlarm}]";
            Console.WriteLine(line);
        }

        public static void PrintAverage(double avgRxMbps, double avgTxMbps)
        {
            Console.WriteLine($"\n--- Average RX: {avgRxMbps:F2} Mbps | Average TX: {avgTxMbps:F2} Mbps ---\n");
        }
    }
}
