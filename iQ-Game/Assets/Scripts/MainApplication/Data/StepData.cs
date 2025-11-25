using System;
using System.Linq;
using System.Text;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace Sole
{
    [Serializable]
    public class StepData
    {
        private string StepType { get; set; }
        private float StartFrame { get; set; }
        private float EndFrame { get; set; }
        private float FrameDuration { get; set; }

        private List<float> PeakingValueofSensors { get; set; }
        private List<float> AverageValueofSensors { get; set; }

        private List<float> PeakingFrameofSensors { get; set; }
        private List<float> AverageFrameofSensors { get; set; }


        public StepData()
        {
            //....
        }

        public bool StepDataupdate()
        {
            //....
            return true;
        }

    }


    //struct Step
    //{

    //}


}