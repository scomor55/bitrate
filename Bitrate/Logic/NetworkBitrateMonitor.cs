using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using Timer = System.Timers.Timer;
using Bitrate.Models;
using Bitrate.Enums;

namespace Bitrate.Logic
{
    public class NetworkBitrateMonitor
    {
        private readonly DeviceInfo _device;
        private readonly Dictionary<string, CounterState> _state = new();
        private readonly Timer _timer;
        private readonly Random _rng = new();

        private double rxSum = 0;
        private double txSum = 0;
        private int sampleCount = 0;

        public NetworkBitrateMonitor(DeviceInfo device, double pollingHz)
        {
            _device = device;
            double intervalMs = 1000.0 / pollingHz;
            _timer = new Timer(intervalMs);
            _timer.AutoReset = true;
            _timer.Elapsed += Poll;
        }

        public void Start()
        {
            ConsoleLogger.PrintDevice(_device);
            Console.WriteLine("\nMonitoring started...\n");
            _timer.Start();
            Console.ReadKey();
            _timer.Stop();
        }

        private void Poll(object? sender, ElapsedEventArgs e)
        {
            var nic = _device.NIC[0]; 

            nic.Rx += SimulatedIncrement();
            nic.Tx += SimulatedIncrement();
            nic.Timestamp = DateTime.UtcNow;

            if (!_state.ContainsKey(nic.MAC))
                _state[nic.MAC] = new CounterState();

            var state = _state[nic.MAC];

            if (!state.Initialized)
            {
                state.PreviousRx = nic.Rx;
                state.PreviousTx = nic.Tx;
                state.PreviousTimestamp = nic.Timestamp;
                state.Initialized = true;
                return;
            }

            double intervalSeconds = (nic.Timestamp - state.PreviousTimestamp).TotalSeconds;

            double rxRate = BitrateCalculator.Calculate(state.PreviousRx, nic.Rx, intervalSeconds);
            double txRate = BitrateCalculator.Calculate(state.PreviousTx, nic.Tx, intervalSeconds);

            double rxMbps = rxRate / 1000000;
            double txMbps = txRate / 1000000;

            var rxAlarm = AlarmEvaluator.Evaluate(rxMbps);
            var txAlarm = AlarmEvaluator.Evaluate(txMbps);

            ConsoleLogger.PrintBitrate(nic.Timestamp, rxMbps, txMbps, rxAlarm, txAlarm);

            state.PreviousRx = nic.Rx;
            state.PreviousTx = nic.Tx;
            state.PreviousTimestamp = nic.Timestamp;

            rxSum += rxRate;
            txSum += txRate;
            sampleCount++;

            if (sampleCount % 10 == 0)
            {
                double avgRx = rxSum / sampleCount / 1000000;
                double avgTx = txSum / sampleCount / 1000000;
                ConsoleLogger.PrintAverage(avgRx, avgTx);
            }
        }

        public long SimulatedIncrement()
        {
            return _rng.Next(50000, 200000);
        }
    }

}
