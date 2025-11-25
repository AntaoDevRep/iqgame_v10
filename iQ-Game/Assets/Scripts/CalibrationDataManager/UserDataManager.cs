using System.Collections.Generic;
using UnityEngine;

public class UserDataManager : MonoBehaviour
{
    private Calibration.UserCalibrationData ucd;
    // Use this for initialization
    void Start()
    {
        System.DateTime date = System.DateTime.Now;
        ucd = new Calibration.UserCalibrationData("tester ID ", date, 32.0f, 33.0f, 123.0f, 21.0f, 199.0f, 21.98f, 12.0f, 22.0f);
        var path1 = System.IO.Path.Combine(Application.persistentDataPath, "PlayerData");
        string fileName = "/" + "testUser.xml";
        XmlIO.Save<Calibration.UserCalibrationData>(path1 + fileName, ucd);
        //Debug.Log(path1 + fileName);

        Calibration.UserCalibrationData loadedCalibrationData = XmlIO.LoadFromPath<Calibration.UserCalibrationData>(path1 + fileName);
        //Debug.Log(loadedCalibrationData.date);


        List<Calibration.UserCalibrationData> data = new List<Calibration.UserCalibrationData>();
        data.Add(loadedCalibrationData);
        data.Add(loadedCalibrationData);
        data.Add(loadedCalibrationData);
        data.Add(loadedCalibrationData);
        fileName = "/" + "testUser2.xml";
        XmlIO.Save<List<Calibration.UserCalibrationData>>(path1 + fileName, data);

    }

    // Update is called once per frame
    void Update()
    {

    }
}


