using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SensorDataViewer : MonoBehaviour {
    public GameObject LeftForefootSensors;
    public GameObject RighForefootSensors;
    public GameObject LeftHeelSensors;
    public GameObject RightHeelSensors;
    public GameObject TargetPreArea;

    public GameObject LeftForefootSole;
    public GameObject RightForefootSole;
    public GameObject LeftHeelSole;
    public GameObject RightHeelSole;

    public GameObject RightMark;

    public Text[] PreValueTexts;
    private Scrollbar[] activeSensorValueSliders;
       
    // Use this for initialization
    void Start () {
        LeftForefootSensors.SetActive(false);
        RighForefootSensors.SetActive(false);
        LeftHeelSensors.SetActive(false);
        RightHeelSensors.SetActive(false);
    }
	
	// Update is called once per frame
	void Update () {
		
	}

    public void blinkTheTargetPre(CalibrationType calibrationStep)
    {
        StartCoroutine(blinkUI(TargetPreArea, 0.5f, 4.0f));
        switch (calibrationStep)
        {
            case CalibrationType.LEFT_FOREFOOT:
                StartCoroutine(blinkUI(LeftForefootSole, 0.5f, 3.0f));
                break;
            case CalibrationType.LEFT_HEEL:
                StartCoroutine(blinkUI(LeftHeelSole, 0.5f, 3.0f));
                break;
            case CalibrationType.RIGHT_FOREFOOT:
                StartCoroutine(blinkUI(RightForefootSole, 0.5f, 3.0f));
                break;
            case CalibrationType.RIGHT_HEEL:
                StartCoroutine(blinkUI(RightHeelSole, 0.5f, 3.0f));
                break;
        }
    }

    private IEnumerator blinkUI(GameObject oj, float cycleTime, float wholeDuration)
    {
        float yieldTime = 0.0f;
        bool show = true;
        while (yieldTime <= wholeDuration)
        {
            oj.SetActive(show);
            show = !show;
            yield return new WaitForSeconds(cycleTime);
            yieldTime += cycleTime;
        }
    }

    public void startSensorDataView(Sole.SoleData soleData, CalibrationType calibrationStep)
    {
        RightMark.SetActive(false);
        switch (calibrationStep)
        {
            case CalibrationType.LEFT_FOREFOOT:
                LeftForefootSensors.SetActive(true);
                RighForefootSensors.SetActive(false);
                LeftHeelSensors.SetActive(false);
                RightHeelSensors.SetActive(false);
                activeSensorValueSliders = getActiveSensorSliders(LeftForefootSensors);
                break;
            case CalibrationType.LEFT_HEEL:
                LeftForefootSensors.SetActive(false);
                RighForefootSensors.SetActive(false);
                LeftHeelSensors.SetActive(true);
                RightHeelSensors.SetActive(false);
                activeSensorValueSliders = getActiveSensorSliders(LeftHeelSensors);
                break;
            case CalibrationType.RIGHT_FOREFOOT:
                LeftForefootSensors.SetActive(false);
                RighForefootSensors.SetActive(true);
                LeftHeelSensors.SetActive(false);
                RightHeelSensors.SetActive(false);
                activeSensorValueSliders = getActiveSensorSliders(RighForefootSensors);
                break;
            case CalibrationType.RIGHT_HEEL:
                LeftForefootSensors.SetActive(false);
                RighForefootSensors.SetActive(false);
                LeftHeelSensors.SetActive(false);
                RightHeelSensors.SetActive(true);
                activeSensorValueSliders = getActiveSensorSliders(RightHeelSensors);
                break;
            default:
                LeftForefootSensors.SetActive(false);
                RighForefootSensors.SetActive(false);
                LeftHeelSensors.SetActive(false);
                RightHeelSensors.SetActive(false);
                break;
        }

    }

    public void updateSensorDataView(Sole.SoleData soleData, CalibrationType calibrationStep, Sole.SoleData zeroSoleData)
    {
        switch (calibrationStep)
        {
            case CalibrationType.LEFT_FOREFOOT:
                if (activeSensorValueSliders==null || activeSensorValueSliders.Length != 5)
                {
                    activeSensorValueSliders = getActiveSensorSliders(LeftForefootSensors);
                }
                else
                {
                    activeSensorValueSliders[0].size = convertPressueToSilderValue(soleData.GetlSensorDataList[9].Get_fSensorForce, zeroSoleData.GetlSensorDataList[9].Get_fSensorForce);
                    activeSensorValueSliders[1].size = convertPressueToSilderValue(soleData.GetlSensorDataList[10].Get_fSensorForce, zeroSoleData.GetlSensorDataList[10].Get_fSensorForce);
                    activeSensorValueSliders[2].size = convertPressueToSilderValue(soleData.GetlSensorDataList[11].Get_fSensorForce, zeroSoleData.GetlSensorDataList[11].Get_fSensorForce);
                    activeSensorValueSliders[3].size = convertPressueToSilderValue(soleData.GetlSensorDataList[12].Get_fSensorForce, zeroSoleData.GetlSensorDataList[12].Get_fSensorForce);
                    activeSensorValueSliders[4].size = convertPressueToSilderValue(soleData.GetlSensorDataList[13].Get_fSensorForce, zeroSoleData.GetlSensorDataList[13].Get_fSensorForce);
                }
                break;
            case CalibrationType.LEFT_HEEL:
                if (activeSensorValueSliders == null || activeSensorValueSliders.Length != 4)
                {
                    activeSensorValueSliders = getActiveSensorSliders(LeftHeelSensors);
                }
                else
                {
                    activeSensorValueSliders[0].size = convertPressueToSilderValue(soleData.GetlSensorDataList[14].Get_fSensorForce, zeroSoleData.GetlSensorDataList[14].Get_fSensorForce);
                    activeSensorValueSliders[1].size = convertPressueToSilderValue(soleData.GetlSensorDataList[15].Get_fSensorForce, zeroSoleData.GetlSensorDataList[15].Get_fSensorForce);
                    activeSensorValueSliders[2].size = convertPressueToSilderValue(soleData.GetlSensorDataList[16].Get_fSensorForce, zeroSoleData.GetlSensorDataList[16].Get_fSensorForce);
                    activeSensorValueSliders[3].size = convertPressueToSilderValue(soleData.GetlSensorDataList[17].Get_fSensorForce, zeroSoleData.GetlSensorDataList[17].Get_fSensorForce);
                }
                break;
            case CalibrationType.RIGHT_FOREFOOT:
                if (activeSensorValueSliders == null || activeSensorValueSliders.Length != 5)
                {
                    activeSensorValueSliders = getActiveSensorSliders(RighForefootSensors);
                }
                else
                {
                    activeSensorValueSliders[0].size = convertPressueToSilderValue(soleData.GetlSensorDataList[0].Get_fSensorForce, zeroSoleData.GetlSensorDataList[0].Get_fSensorForce);
                    activeSensorValueSliders[1].size = convertPressueToSilderValue(soleData.GetlSensorDataList[1].Get_fSensorForce, zeroSoleData.GetlSensorDataList[1].Get_fSensorForce);
                    activeSensorValueSliders[2].size = convertPressueToSilderValue(soleData.GetlSensorDataList[2].Get_fSensorForce, zeroSoleData.GetlSensorDataList[2].Get_fSensorForce);
                    activeSensorValueSliders[3].size = convertPressueToSilderValue(soleData.GetlSensorDataList[3].Get_fSensorForce, zeroSoleData.GetlSensorDataList[3].Get_fSensorForce);
                    activeSensorValueSliders[4].size = convertPressueToSilderValue(soleData.GetlSensorDataList[4].Get_fSensorForce, zeroSoleData.GetlSensorDataList[4].Get_fSensorForce);
                }
                break;
            case CalibrationType.RIGHT_HEEL:
                if (activeSensorValueSliders == null || activeSensorValueSliders.Length != 4)
                {
                    activeSensorValueSliders = getActiveSensorSliders(RightHeelSensors);
                }
                else
                {
                    activeSensorValueSliders[0].size = convertPressueToSilderValue(soleData.GetlSensorDataList[5].Get_fSensorForce, zeroSoleData.GetlSensorDataList[5].Get_fSensorForce);
                    activeSensorValueSliders[1].size = convertPressueToSilderValue(soleData.GetlSensorDataList[6].Get_fSensorForce, zeroSoleData.GetlSensorDataList[6].Get_fSensorForce);
                    activeSensorValueSliders[2].size = convertPressueToSilderValue(soleData.GetlSensorDataList[7].Get_fSensorForce, zeroSoleData.GetlSensorDataList[7].Get_fSensorForce);
                    activeSensorValueSliders[3].size = convertPressueToSilderValue(soleData.GetlSensorDataList[8].Get_fSensorForce, zeroSoleData.GetlSensorDataList[8].Get_fSensorForce);
                }
                break;
            default:
                break;
        }

        this.RightMark.SetActive(false);
        if (activeSensorValueSliders != null || activeSensorValueSliders.Length != 0)
        {
            foreach (Scrollbar scrollbar in activeSensorValueSliders)
            {
                if (scrollbar.size >= 1.0f)
                {
                    this.RightMark.SetActive(true);
                    break;
                }
            }
        }

        for (int i =0; i< PreValueTexts.Length; i++)
        {
            PreValueTexts[i].text = soleData.GetlSensorDataList[i].Get_fSensorForce.ToString("0.0");
        }
    }

    public void finishSensorDataView()
    {
        LeftForefootSensors.SetActive(false);
        RighForefootSensors.SetActive(false);
        LeftHeelSensors.SetActive(false);
        RightHeelSensors.SetActive(false);
        TargetPreArea.SetActive(false);
        RightMark.SetActive(false);
    }

    private float convertPressueToSilderValue(float pressure, float zeroPre)
    {
        float range = pressure - zeroPre;
        if (range > CalibrationDataSet.MIN_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_HEEL)
        {
            return 1.0f;
        } else if (range < 0)
        {
            return 0.0f;
        } else
        {
            return range / CalibrationDataSet.MIN_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_HEEL;
        }
    }

    private Scrollbar[] getActiveSensorSliders(GameObject footObject)
    {
        if (footObject == null)
        {
            return null;
        }
        return footObject.GetComponentsInChildren<Scrollbar>();        
    }
}
