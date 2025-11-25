using UnityEngine;
using System.Collections;

public class GameController : GameElement
{

	// Use this for initialization
	void Start ()
    {
	
	}
	
	// Update is called once per frame
	void Update ()
    {
        app.gameview.PressureBar_Fun(app.gamemodel.GameSoleData);


        //if (app.gamemodel.SensorTimeSeriesList.Count == 0)
        //{
        //    //Debug.Log(app.gamemodel.SensorTimeSeriesList.Count);
        //}
        //else
        //{
        //    if (app.gamemodel.SensorTimeSeriesList[0] == null)
        //    {
        //        //Debug.Log("app.gamemodel.SensorTimeSeriesList[0] == null");
        //    }
        //    else
        //    {
        //        if (app.gamemodel.SensorTimeSeriesList[0].Get_lSensorStepinFrameList.Count > 0)
        //        {
        //            //Debug.Log(app.gamemodel.SensorTimeSeriesList[0].Get_lSensorStepinFrameList.Count);
        //            foreach (float starttime in app.gamemodel.SensorTimeSeriesList[0].Get_lSensorStepinFrameList)
        //            {
        //                //Debug.Log(starttime);
        //            }
        //        }
        //        if (app.gamemodel.SensorTimeSeriesList[0].Get_lSensorStepoutFrameList.Count > 0)
        //        {
        //            //Debug.Log(app.gamemodel.SensorTimeSeriesList[0].Get_lSensorStepoutFrameList.Count);
        //            foreach (float endtime in app.gamemodel.SensorTimeSeriesList[0].Get_lSensorStepoutFrameList)
        //            {
        //                //Debug.Log(endtime);
        //            }
        //        }
        //    }


        //}
    }
}
