using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Bitrate.Models
{
    public class DeviceInfo
    {
        public string Device { get; }

        public string Model { get; }

        public List<NicEntry> NIC { get; set; } = new();

        public DeviceInfo(string device, string model)
        {
            Device = device;
            Model = model;
        }

        public void AddNic(NicEntry nic) => NIC.Add(nic);
    }
}
