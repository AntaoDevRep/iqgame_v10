using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class IeeSoleSettingData 
{
    private const string FILE_NAME = "/iee_sole_setting.xml";
    
    // insole version: 0 (V1.0), 1 (V1.1)
    public int SoleVersion = 0; 
    // insole measuring frequence: 0 (25Hz), 1 (100Hz), 2 (200Hz), 3 (500Hz)
    public int SoleSamplingRate = 2;
    // insole connection mode: true (automatic), false (manuall)
    public bool SoleAutoConnectActivated = true;

       public IeeSoleSettingData()
    {
    }

    public void save()
    {
        try
        {
            var path1 = System.IO.Path.Combine(Application.persistentDataPath, "UserSettingData");
            XmlIO.Save<IeeSoleSettingData>(path1 + FILE_NAME, this);
            Debug.Log("save IeeSoleSettingData to file: " + path1 + FILE_NAME);
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }
    }

    public static IeeSoleSettingData reload()
    {
        try
        {
            var path1 = System.IO.Path.Combine(Application.persistentDataPath, "UserSettingData");
            Debug.Log("load IeeSoleSettingData from file: " + path1 + FILE_NAME);
            return XmlIO.LoadFromPath<IeeSoleSettingData>(path1 + FILE_NAME);
        }
        catch (Exception e)
        {
            Debug.LogError(e);
            return null;
        }
    }
}
