using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

[Serializable]
public class JumpGameSettingData
{
    private const string DEFAULT_USER_ID = "tester";
    private const float ENERGY_COLLECTION_SPEED_PRESSURE = 0.0008f;
    private const float ENERGY_COLLECTION_SPEED_TOUCH = 0.005f;
    private const float ENERGY_COLLECTION_SPEED_KEYBOARD = 0.005f;

    public float EnergyCollectionSpeedByPressure;
    public float EnergyCollectionSpeedByTouch;
    public float EnergyCollectionSpeedByKeyboard;
    public int ControlModus; // 1: insole, 2: touch, or 3: keyboard

    public JumpGameSettingData()
    {
        EnergyCollectionSpeedByPressure = ENERGY_COLLECTION_SPEED_PRESSURE;
        EnergyCollectionSpeedByTouch = ENERGY_COLLECTION_SPEED_TOUCH;
        EnergyCollectionSpeedByKeyboard = ENERGY_COLLECTION_SPEED_KEYBOARD;
        ControlModus = 1;
    }


    public void SetControlModus(ControlModus modus)
    {
        ControlModus = (int) modus;
    }

    public ControlModus GetControlModus()
    {
        return (ControlModus)ControlModus;
    }

    public void SetEnergyCollectionSpeed(ControlModus modus, float speed)
    {
        switch ((int)modus)
        {
            case 1:
                this.EnergyCollectionSpeedByPressure = speed;
                break;
            case 2:
                this.EnergyCollectionSpeedByTouch = speed;
                break;
            case 3:
                this.EnergyCollectionSpeedByKeyboard = speed;
                break;
            default:
                break;
        }
    }

    public float GetEnergyCollectionSpeed(ControlModus modus)
    {
        switch ((int)modus)
        {
            case 1: //INSOLE = 1
                return this.EnergyCollectionSpeedByPressure ;
            case 2: // TOUCH = 2,
                return this.EnergyCollectionSpeedByTouch;
            case 3: //KEYBOARD_SPACE = 3,
                return this.EnergyCollectionSpeedByKeyboard;
            default:
                return this.EnergyCollectionSpeedByPressure;
        }
    }


    public void save(string userID)
    {
        try
        {
            if (userID == null)
            {
                userID = DEFAULT_USER_ID;
            }
            var path1 = System.IO.Path.Combine(Application.persistentDataPath, "UserSettingData");
            System.DateTime date = System.DateTime.Now;
            string fileName = "/jump_game_setting_" + userID + ".xml";
            XmlIO.Save<JumpGameSettingData>(path1 + fileName, this);
            Debug.Log("save jump game setting data to file: " + path1 + fileName);
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }
    }

    public static JumpGameSettingData reload(string userID)
    {
        try
        {
            if (userID == null)
            {
                userID = DEFAULT_USER_ID;
            }
            string fileName = "/jump_game_setting_" + userID + ".xml";
            var path1 = System.IO.Path.Combine(Application.persistentDataPath, "UserSettingData");
            Debug.Log("load jump game setting data from file: " + path1 + fileName);
            return XmlIO.LoadFromPath<JumpGameSettingData>(path1 + fileName);
        }
        catch (Exception e)
        {
            Debug.LogError(e);
            return null;
        }
    }

}
