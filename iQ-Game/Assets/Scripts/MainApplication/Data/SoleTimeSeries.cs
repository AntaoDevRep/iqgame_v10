using System;
using System.Linq;
using System.Text;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace Sole
{
    [Serializable]
    public class SoleTimeSeries
    {
        private string SoleType { get; set; }
        private List<Sole.SensorTimeSeries> SensorTimeSeriesList { get; set; }
        private List<float> SoleStepinFrameList { get; set; }
        private List<float> SoleStepoutFrameList { get; set; }

        public SoleTimeSeries()
        {
             //.....
        }

        public bool SoleTimeSeriesupdate()
        {
            //.....
            return true;
        }

    }

    
}


