using System;
using System.Linq;
using System.Text;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace Sole
{
    [Serializable]
    public class SensorTimeSeries
    {
        private string sSensorID { get; set; }
        private List<Sole.SoleSensorData> lSensorTimeList { get; set; }
        private List<float> lSensorStepinFrameList { get; set; }
        private List<float> lSensorStepoutFrameList { get; set; }

        public string Get_sSensorID
        {
            get { return this.sSensorID; }
        }
        public List<Sole.SoleSensorData> Get_lSensorTimeList
        {
            get { return this.lSensorTimeList; }
        }
        public List<float> Get_lSensorStepinFrameList
        {
            get { return this.lSensorStepinFrameList; }
        }
        public List<float> Get_lSensorStepoutFrameList
        {
            get { return this.lSensorStepoutFrameList; }
        }



        public SensorTimeSeries(string Sensorid, List<Sole.SoleSensorData> listofsensordata)
        {
            this.sSensorID = Sensorid;
            this.lSensorTimeList= listofsensordata;
            //this.Calculating_SteppingFrames(listofsensordata);
        }

        public bool SensorTimeSeriesUpdate(string Sensorid, List<Sole.SoleSensorData> listofsensordata)
        {
            this.sSensorID = Sensorid;
            this.lSensorTimeList = listofsensordata;
            //this.Calculating_SteppingFrames(listofsensordata);
            return true;
        }
        public bool SensorTimeSeriesFramsUpdate(List<float> starttime, List<float> endtime)
        {
            this.lSensorStepinFrameList = starttime;
            this.lSensorStepoutFrameList = endtime;
            return true;
        }
        private void Calculating_SteppingFrames(List<SoleSensorData> listsensordata)
        {
            if (listsensordata.Count < 6)
            {
                //Debug.Log("listsensordata.Count < 6");
            }
            else
            {
                for (int i = 0; i < listsensordata.Count - 5; i++)
                {
                    if (listsensordata[i].Get_bSensorSteppingFlag == true && listsensordata[i + 1].Get_bSensorSteppingFlag == true && listsensordata[i + 2].Get_bSensorSteppingFlag == true && listsensordata[i + 3].Get_bSensorSteppingFlag == false && listsensordata[i + 4].Get_bSensorSteppingFlag == false && listsensordata[i + 5].Get_bSensorSteppingFlag == false)
                    {//step out
                        this.lSensorStepoutFrameList.Add(listsensordata[i + 3].Get_iTimeStamp);
                    }

                    if (listsensordata[i].Get_bSensorSteppingFlag == false && listsensordata[i + 1].Get_bSensorSteppingFlag == false && listsensordata[i + 2].Get_bSensorSteppingFlag == false && listsensordata[i + 3].Get_bSensorSteppingFlag == true && listsensordata[i + 4].Get_bSensorSteppingFlag == true && listsensordata[i + 5].Get_bSensorSteppingFlag == true)
                    {//step out
                        this.lSensorStepinFrameList.Add(listsensordata[i + 3].Get_iTimeStamp);
                    }
                }
            }
        }

    }
}


