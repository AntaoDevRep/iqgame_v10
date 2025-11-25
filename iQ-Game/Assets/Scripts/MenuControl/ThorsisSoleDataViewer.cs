using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ThorsisSoleDataViewer : MonoBehaviour
{
    [Header("Text Meshes to show the sensor pressures with order R-MTK(1-5), R-CAL(1-4), L-MTK(1-5), L-CAL(1-4)")]
    public List<TextMesh> pressureValues;
    [Header("Text Meshes to show battery levels")]
    public TextMesh leftSoleBattery;
    public TextMesh rightSoleBattery;
    [Header("Text Meshes to show sampling number")]
    public TextMesh samplingNo;
    [Header("Text Meshes to show notifications")]
    public TextMesh consoleText;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void viewSoleData(Sole.SoleData soleData)
    {
        if ( soleData == null || soleData.GetlSensorDataList == null || soleData.GetlSensorDataList.Count != 18 )
        {
            Debug.LogError("ThorsisSoleDataViewer: viewSoleData: invalid thorsis sole data ");
            consoleText.text = "invalid thorsis sole data ";
            return;
        }

        if ( pressureValues.Count != 18)
        {
            Debug.LogError("ThorsisSoleDataViewer: viewSoleData: the count of pressure values is wrong -> " + pressureValues.Count);
            consoleText.text = "wrong count of pressure values";
        }

        for(int i = 0; i < soleData.GetlSensorDataList.Count; i ++ )
        {
            pressureValues[i].text = (Math.Round(soleData.GetlSensorDataList[i].Get_fSensorForce, 1)).ToString();
        }

        leftSoleBattery.text = (Math.Round(soleData.GetLeftBattery(), 1)).ToString(); ;
        rightSoleBattery.text = (Math.Round(soleData.GetRightBattery(), 1)).ToString(); ;

        samplingNo.text = (Math.Round(soleData.GetiTimeStamp, 1)).ToString(); ;
    }
}
