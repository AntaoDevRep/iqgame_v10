using System;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System.Collections.Generic;

public class GameModel : GameElement
{
    public Sole.SoleData GameSoleData = null;
    public List<Sole.SoleData> GameSoleDataList = null;
    public List<Sole.SensorTimeSeries> SensorTimeSeriesList=null;


    public Sole.SensorTimeSeries R_DSensortimeseries = null;
    //public Sole.SensorTimeSeries R_MTK1Sensortimeseries = new Sole.SensorTimeSeries("L_MTK1");
    //public Sole.SensorTimeSeries R_MTK2Sensortimeseries = new Sole.SensorTimeSeries("L_MTK2");
    //public Sole.SensorTimeSeries R_MTK3Sensortimeseries = new Sole.SensorTimeSeries("L_MTK3");
    //public Sole.SensorTimeSeries R_MTK4Sensortimeseries = new Sole.SensorTimeSeries("L_MTK4");
    //public Sole.SensorTimeSeries R_MTK5Sensortimeseries = new Sole.SensorTimeSeries("L_MTK5");
    //public Sole.SensorTimeSeries R_LSensortimeseries = new Sole.SensorTimeSeries("L_L");
    //public Sole.SensorTimeSeries R_CSensortimeseries = new Sole.SensorTimeSeries("L_C");
    //public Sole.SensorTimeSeries L_DSensortimeseries = new Sole.SensorTimeSeries("L_D");
    //public Sole.SensorTimeSeries L_MTK1Sensortimeseries = new Sole.SensorTimeSeries("L_MTK1");
    //public Sole.SensorTimeSeries L_MTK2Sensortimeseries = new Sole.SensorTimeSeries("L_MTK2");
    //public Sole.SensorTimeSeries L_MTK3Sensortimeseries = new Sole.SensorTimeSeries("L_MTK3");
    //public Sole.SensorTimeSeries L_MTK4Sensortimeseries = new Sole.SensorTimeSeries("L_MTK4");
    //public Sole.SensorTimeSeries L_MTK5Sensortimeseries = new Sole.SensorTimeSeries("L_MTK5");
    //public Sole.SensorTimeSeries L_LSensortimeseries = new Sole.SensorTimeSeries("L_L");
    //public Sole.SensorTimeSeries L_CSensortimeseries = new Sole.SensorTimeSeries("L_C");

    // Use this for initialization
    void Start ()
    {
        if (GameSoleData == null)
        {
            GameSoleData = new Sole.SoleData();
            GameSoleDataList.Add(GameSoleData);
        }
        //if (R_DSensortimeseries == null)
        //{
        //    R_DSensortimeseries = new Sole.SensorTimeSeries();
        //}
        //if (SensorTimeSeriesList == null)
        //{
        //    Sole.SensorTimeSeries R_DSensortimeseries = new Sole.SensorTimeSeries("R_D");
        //    SensorTimeSeriesList.Add(R_DSensortimeseries);
        //    Sole.SensorTimeSeries R_MTK1Sensortimeseries = new Sole.SensorTimeSeries("R_MTK1");
        //    SensorTimeSeriesList.Add(R_MTK1Sensortimeseries);
        //    Sole.SensorTimeSeries R_MTK2Sensortimeseries = new Sole.SensorTimeSeries("R_MTK2");
        //    SensorTimeSeriesList.Add(R_MTK2Sensortimeseries);
        //    Sole.SensorTimeSeries R_MTK3Sensortimeseries = new Sole.SensorTimeSeries("R_MTK3");
        //    SensorTimeSeriesList.Add(R_MTK3Sensortimeseries);
        //    Sole.SensorTimeSeries R_MTK4Sensortimeseries = new Sole.SensorTimeSeries("R_MTK4");
        //    SensorTimeSeriesList.Add(R_MTK4Sensortimeseries);
        //    Sole.SensorTimeSeries R_MTK5Sensortimeseries = new Sole.SensorTimeSeries("R_MTK5");
        //    SensorTimeSeriesList.Add(R_MTK5Sensortimeseries);
        //    Sole.SensorTimeSeries R_LSensortimeseries = new Sole.SensorTimeSeries("R_L");
        //    SensorTimeSeriesList.Add(R_LSensortimeseries);
        //    Sole.SensorTimeSeries R_CSensortimeseries = new Sole.SensorTimeSeries("R_C");
        //    SensorTimeSeriesList.Add(R_CSensortimeseries);

        //    Sole.SensorTimeSeries L_DSensortimeseries = new Sole.SensorTimeSeries("L_D");
        //    SensorTimeSeriesList.Add(L_DSensortimeseries);
        //    Sole.SensorTimeSeries L_MTK1Sensortimeseries = new Sole.SensorTimeSeries("L_MTK1");
        //    SensorTimeSeriesList.Add(L_MTK1Sensortimeseries);
        //    Sole.SensorTimeSeries L_MTK2Sensortimeseries = new Sole.SensorTimeSeries("L_MTK2");
        //    SensorTimeSeriesList.Add(L_MTK2Sensortimeseries);
        //    Sole.SensorTimeSeries L_MTK3Sensortimeseries = new Sole.SensorTimeSeries("L_MTK3");
        //    SensorTimeSeriesList.Add(L_MTK3Sensortimeseries);
        //    Sole.SensorTimeSeries L_MTK4Sensortimeseries = new Sole.SensorTimeSeries("L_MTK4");
        //    SensorTimeSeriesList.Add(L_MTK4Sensortimeseries);
        //    Sole.SensorTimeSeries L_MTK5Sensortimeseries = new Sole.SensorTimeSeries("L_MTK5");
        //    SensorTimeSeriesList.Add(L_MTK5Sensortimeseries);
        //    Sole.SensorTimeSeries L_LSensortimeseries = new Sole.SensorTimeSeries("L_L");
        //    SensorTimeSeriesList.Add(L_LSensortimeseries);
        //    Sole.SensorTimeSeries L_CSensortimeseries = new Sole.SensorTimeSeries("L_C");
        //    SensorTimeSeriesList.Add(L_CSensortimeseries);
        //}
    }
	
	// Update is called once per frame
	void Update () {
	
	}
}
