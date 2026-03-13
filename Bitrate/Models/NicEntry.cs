using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Bitrate.Models
{
    public class NicEntry
    {
        public string Description { get; }

        public string MAC { get;}

        public DateTime Timestamp { get; set; }

        public long Rx { get; set; }

        public long Tx { get; set; }

        public NicEntry(string description, string mac) {
            Description = description;
            MAC = mac;
        }
    }
}
