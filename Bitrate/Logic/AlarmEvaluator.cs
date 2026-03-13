using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bitrate.Enums;


namespace Bitrate.Logic
{
    public static class AlarmEvaluator
    {
        public static AlarmLevel? Evaluate(double valueMbps)
        {
            if ((valueMbps >= 0.7 && valueMbps < 1.0) || (valueMbps > 2.5 && valueMbps <= 3.0))
                return AlarmLevel.Warning;

            if (valueMbps < 0.7 || valueMbps > 3.0)
                return AlarmLevel.Critical;

            return null; 
        }
    }
}
