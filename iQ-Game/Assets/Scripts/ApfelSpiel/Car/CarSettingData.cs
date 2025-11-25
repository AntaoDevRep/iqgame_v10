using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CarSettingData 
{
    private const string FILE_NAME = "/apple_game_setting.xml";

    public int WheelMaxMotorSpeed = 1500;
    public float WheelSpeedChangeFactor = 2.0f;

    public CarSettingData()
    {
    }

    public void save()
    {
        try
        {
            var path1 = System.IO.Path.Combine(Application.persistentDataPath, "UserSettingData");
            XmlIO.Save<CarSettingData>(path1 + FILE_NAME, this);
            Debug.Log("save CarSettingData to file: " + path1 + FILE_NAME);
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }
    }

    public static CarSettingData reload()
    {
        try
        {
            var path1 = System.IO.Path.Combine(Application.persistentDataPath, "UserSettingData");
            Debug.Log("load CarSettingData from file: " + path1 + FILE_NAME);
            return XmlIO.LoadFromPath<CarSettingData>(path1 + FILE_NAME);
        }
        catch (Exception e)
        {
            Debug.LogError(e);
            return null;
        }
    }
}

