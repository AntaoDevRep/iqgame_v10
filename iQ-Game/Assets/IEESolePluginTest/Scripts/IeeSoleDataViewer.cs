using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IeeSoleDataViewer : MonoBehaviour
{
    private const string TAG = "IeeSoleDataViewer";
    [Header("Sensor Sprites")]
    public List<SpriteRenderer> Sensors;
    [Header("Sensor Value Text Meshes")]
    public List<TextMesh> SensorValueTexts;

    [Header("Sampling Number Text Meshes")]
    public TextMesh SamplingNoText;
    [Header("Sole Side")]
    public int Side;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }


    public void ShowData(byte[] dataPackets, string mac)
    {
        if (dataPackets.Length < IeeSoleConsts.INSOLE_PACKET_LENGTH)
        {
            Debug.LogError(TAG + " data packet is invalid, too short");
            return;
        }
        if (dataPackets.Length % IeeSoleConsts.INSOLE_PACKET_LENGTH != 0)
        {
            Debug.LogError(TAG + "data packet is incomplete");
            return;
        }

        int samplesNo = dataPackets[IeeSoleConsts.SAMPLE_NO_INDEX];
        byte[] data = new byte[IeeSoleConsts.SOLE_DATA_LENGTH];
        Sole.IeeSoleData soleData = null;
        for (int i = 0; i < samplesNo; i++)
        {
            for (int j = 3; j < IeeSoleConsts.INSOLE_PACKET_LENGTH; j++)
            {
                data[j - 3] = dataPackets[i * IeeSoleConsts.INSOLE_PACKET_LENGTH + j];
            }
            soleData = new Sole.IeeSoleData(data, mac);
            Debug.Log(TAG + " Device: " + mac + " -> split sole data (" + i + ") from a packet with " + samplesNo + " bytes. ");
            VisualizeSoleData(soleData);
        }
    }

    public void VisualizeSoleData(Sole.IeeSoleData ieeSoleData)
    {
        if ( Sensors == null || SensorValueTexts == null || Sensors.Count != IeeSoleConsts.SENSORS_COUNT || SensorValueTexts.Count != IeeSoleConsts.SENSORS_COUNT)
        {
            Debug.LogError("Invalid Sensors or SensorValueTexts, please check ... ");
        }

        Sensors[0].color = convertColor(ieeSoleData.halluxPre);
        Sensors[1].color = convertColor(ieeSoleData.toesPre);
        Sensors[2].color = convertColor(ieeSoleData.met1Pre);
        Sensors[3].color = convertColor(ieeSoleData.met3Pre);
        Sensors[4].color = convertColor(ieeSoleData.met5Pre);
        Sensors[5].color = convertColor(ieeSoleData.archPre);
        Sensors[6].color = convertColor(ieeSoleData.heelLPre);
        Sensors[7].color = convertColor(ieeSoleData.heelRPre);
      

        SensorValueTexts[0].text =  ieeSoleData.halluxPre.ToString();
        SensorValueTexts[1].text =  ieeSoleData.toesPre.ToString();
        SensorValueTexts[2].text =  ieeSoleData.met1Pre.ToString();
        SensorValueTexts[3].text =  ieeSoleData.met3Pre.ToString();
        SensorValueTexts[4].text =  ieeSoleData.met5Pre.ToString();
        SensorValueTexts[5].text =  ieeSoleData.archPre.ToString();
        SensorValueTexts[6].text =  ieeSoleData.heelLPre.ToString();
        SensorValueTexts[7].text =  ieeSoleData.heelRPre.ToString();

        SamplingNoText.text = ieeSoleData.timeStamp.ToString();

    }

    private Color convertColor(int pressure)
    {
        float PRESSURE_MAX = 4095.0f;
        if (pressure >= PRESSURE_MAX)
        {
            return new Color(1.0f, 1.0f, 1.0f);
        }
        float PRESSURE_MIN = 3000.0f;
        if (pressure <= PRESSURE_MIN)
        {
            return new Color(1.0f, 0.0f, 0.0f);
        }

        float PRESSURE_MEAN = 3547.0f;
        float PRESSURE_HALF_RANGE = 548.0f;
        if (pressure > PRESSURE_MEAN)
        {
            return new Color(1.0f, 1.0f,  (pressure - PRESSURE_MEAN) / PRESSURE_HALF_RANGE);
        }
        else
        {
            return new Color(1.0f,  (pressure - PRESSURE_MIN) / PRESSURE_HALF_RANGE, 0.0f);
        }
    }

}
