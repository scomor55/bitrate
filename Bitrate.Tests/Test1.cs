using Microsoft.VisualStudio.TestTools.UnitTesting;
using Bitrate.Models;
using Bitrate.Logic;
using System;
using System.Collections.Generic;
using Bitrate.Enums;

namespace Bitrate.Tests
{
    [TestClass]
    public class NetworkMonitorTests
    {

        [TestMethod]
        public void BitrateCalculator_Calculate_ReturnsExpectedBitrate()
        {
            long previous = 1000;
            long current = 2000;
            double interval = 1;

            double result = BitrateCalculator.Calculate(previous, current, interval);

            Assert.AreEqual(8000, result);
        }

        [TestMethod]
        public void Calculate_NormalDelta_ReturnsCorrectRate()
        {
            long previous = 1000;
            long current = 5000;
            double interval = 2; 

            double rate = BitrateCalculator.Calculate(previous, current, interval);

            Assert.AreEqual(16000, rate);
        }


        [DataTestMethod]
        [DataRow(0.8, AlarmLevel.Warning)]
        [DataRow(0.5, AlarmLevel.Critical)]
        [DataRow(2.7, AlarmLevel.Warning)]
        [DataRow(3.5, AlarmLevel.Critical)]
        public void AlarmEvaluator_Evaluate_ReturnsCorrectAlarm(double value, AlarmLevel expected)
        {
            var result = AlarmEvaluator.Evaluate(value);
            Assert.IsNotNull(result, "Expected an AlarmLevel, got null");
            Assert.AreEqual(expected, result.Value);
        }

        [TestMethod]
        public void SimulatedIncrement_IsWithinExpectedRange()
        {
            var device = new DeviceInfo("Arista", "X-Video");

            device.AddNic(new NicEntry("Test NIC", "00:11:22:33:44:55"));

            var monitor = new NetworkBitrateMonitor(device, 2);

            long increment = monitor.SimulatedIncrement();
            Assert.IsTrue(increment >= 50000 && increment <= 200000);
        }

        [TestMethod]
        public void BitrateCalculator_ReturnsZero_WhenCountersEqual()
        {
            double result = BitrateCalculator.Calculate(1000, 1000, 1);
            Assert.AreEqual(0, result);
        }


    }
}
