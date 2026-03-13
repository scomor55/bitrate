using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bitrate.Logic
{
    public static class BitrateCalculator
    {
        private const double BITS_PER_BYTE = 8.0;
        private const ulong MAX_64BIT = ulong.MaxValue;

        public static double Calculate(long previous, long current, double intervalSeconds)
        {
            ulong delta;

            if (current >= previous)
            {
                delta = (ulong)(current - previous);
            }
            else
            {
                delta = (MAX_64BIT - (ulong)previous) + (ulong)current + 1;
            }

            return (delta * BITS_PER_BYTE) / intervalSeconds;
        }
    }
}
