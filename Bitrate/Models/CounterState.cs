using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bitrate.Models
{
    public class CounterState
    {
        public long PreviousRx { get; set; }
        public long PreviousTx { get; set; }
        public DateTime PreviousTimestamp { get; set; }

        public bool Initialized { get; set; } = false;
    }
}
