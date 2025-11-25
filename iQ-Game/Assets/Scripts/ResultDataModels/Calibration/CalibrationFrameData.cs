

using Score;
using System;
using UnityEngine;

// frame record data of the thorsis insole
[Serializable]
public class CalibrationFrameData1: ThorsisInsolesData
{
    //public variables which will be saved in the csv file

    private string testId { set; get; }
    public string timeStamp { set; get; }
    public string calibration { set; get; }
    private float bodyWeight { set; get; }
    public float leftMtkPre { set; get; }
    public float rightMtkPre{ set; get; }
    public float leftCalPre { set; get; }
    public float rightCalPre { set; get; }

    public CalibrationFrameData1() { }

    public float GetWeight()
    {
        return bodyWeight;
    }

    public CalibrationFrameData1(float timeFrame, Game.PlayerData userData, CalibrationType caTy, float weight, float leftMtk, float leftCal, float rightMtk, float rightCal, Sole.SoleData calibratedData)
    {
        this.testId = userData.TestId;
        this.bodyWeight = weight;
        this.calibration = caTy.ToString();
        this.timeStamp = timeFrame.ToString("0.00");

        this.leftMtkPre = leftMtk;
        this.leftCalPre = leftCal;
        this.rightMtkPre = rightMtk;
        this.rightCalPre = rightCal;

        this.leftMtk1Pre = calibratedData.GetLeftMtk1Pres();
        this.leftMtk2Pre = calibratedData.GetLeftMtk2Pres();
        this.leftMtk3Pre = calibratedData.GetLeftMtk3Pres();
        this.leftMtk4Pre = calibratedData.GetLeftMtk4Pres();
        this.leftMtk5Pre = calibratedData.GetLeftMtk5Pres();
        this.leftCal1Pre = calibratedData.GetLeftC1Pres();
        this.leftCal2Pre = calibratedData.GetLeftC2Pres();
        this.leftCal3Pre = calibratedData.GetLeftC3Pres();
        this.leftCal4Pre = calibratedData.GetLeftC4Pres();

        this.rightMtk1Pre = calibratedData.GetRightMtk1Pres();
        this.rightMtk2Pre = calibratedData.GetRightMtk2Pres();
        this.rightMtk3Pre = calibratedData.GetRightMtk3Pres();
        this.rightMtk4Pre = calibratedData.GetRightMtk4Pres();
        this.rightMtk5Pre = calibratedData.GetRightMtk5Pres();
        this.rightCal1Pre = calibratedData.GetRightC1Pres();
        this.rightCal2Pre = calibratedData.GetRightC2Pres();
        this.rightCal3Pre = calibratedData.GetRightC3Pres();
        this.rightCal4Pre = calibratedData.GetRightC4Pres();

        this.leftSoleTemp = calibratedData.GetfCurrentLeftSoleTemperature;
        this.leftSoleAmbientTemp = calibratedData.GetfLeftInsoleEnvironmentTemperature;
        this.leftSoleAccelerationX = calibratedData.GetLeftInsoleAcceX;
        this.leftSoleAccelerationY = calibratedData.GetLeftInsoleAcceY;
        this.leftSoleAccelerationZ = calibratedData.GetLeftInsoleAcceZ;

       this.rightSoleTemp = calibratedData.GetfCurrentRightSoleTemperature;
       this.rightSoleAmbientTemp = calibratedData.GetfRightInsoleEnvironmentTemperature;
       this.rightSoleAccelerationX = calibratedData.GetRightInsoleAcceX;
       this.rightSoleAccelerationY = calibratedData.GetRightInsoleAcceY;
       this.rightSoleAccelerationZ = calibratedData.GetRightInsoleAcceZ;
    }
}

// frame record data of the IEE insole
[Serializable]
public class CalibrationFrameData2 : IeeInsolesData
{
    //public variables which will be saved in the csv file

    private string testId { set; get; }
    public string timeStamp { set; get; }
    public string calibration { set; get; }
    private float bodyWeight { set; get; }
    public float leftMtkPre { set; get; }
    public float rightMtkPre { set; get; }
    public float leftCalPre { set; get; }
    public float rightCalPre { set; get; }

    public CalibrationFrameData2() { }

    public float GetWeight()
    {
        return bodyWeight;
    }

    public CalibrationFrameData2(float timeFrame, Game.PlayerData userData, CalibrationType caTy, float weight, float leftMtk, float leftCal, float rightMtk, float rightCal, Sole.IeeSoleData ieeSoleDataLeft, Sole.IeeSoleData ieeSoleDataRight)
    {
        this.testId = userData.TestId;
        this.bodyWeight = weight;
        this.calibration = caTy.ToString();
        this.timeStamp = timeFrame.ToString("0.00");

        this.leftMtkPre = leftMtk;
        this.leftCalPre = leftCal;
        this.rightMtkPre = rightMtk;
        this.rightCalPre = rightCal;

        //this.leftMac = ieeSoleDataLeft.mac;
        this.leftHalluxPre = ieeSoleDataLeft.halluxPre;
        this.leftToesPre = ieeSoleDataLeft.toesPre;
        this.leftMet1Pre = ieeSoleDataLeft.met1Pre;
        this.leftMet3Pre = ieeSoleDataLeft.met3Pre;
        this.leftMet5Pre = ieeSoleDataLeft.met5Pre;
        this.leftArchPre = ieeSoleDataLeft.archPre;
        this.leftHeelLPre = ieeSoleDataLeft.heelLPre;
        this.leftHeelRPre = ieeSoleDataLeft.heelRPre;
        this.leftAccX = ieeSoleDataLeft.accX;
        this.leftAccY = ieeSoleDataLeft.accY;
        this.leftAccZ = ieeSoleDataLeft.accZ;
        this.leftMagX = ieeSoleDataLeft.magX;
        this.leftMagY = ieeSoleDataLeft.magY;
        this.leftMagZ = ieeSoleDataLeft.magZ;
        this.leftGyroX = ieeSoleDataLeft.gyroX;
        this.leftGyroY = ieeSoleDataLeft.gyroY;
        this.leftGyroZ = ieeSoleDataLeft.gyroZ;
        this.leftTemp = ieeSoleDataLeft.temp;

        //this.rightMac = ieeSoleDataRight.mac;
        this.rightHalluxPre = ieeSoleDataRight.halluxPre;
        this.rightToesPre = ieeSoleDataRight.toesPre;
        this.rightMet1Pre = ieeSoleDataRight.met1Pre;
        this.rightMet3Pre = ieeSoleDataRight.met3Pre;
        this.rightMet5Pre = ieeSoleDataRight.met5Pre;
        this.rightArchPre = ieeSoleDataRight.archPre;
        this.rightHeelLPre = ieeSoleDataRight.heelLPre;
        this.rightHeelRPre = ieeSoleDataRight.heelRPre;
        this.rightAccX = ieeSoleDataRight.accX;
        this.rightAccY = ieeSoleDataRight.accY;
        this.rightAccZ = ieeSoleDataRight.accZ;
        this.rightMagX = ieeSoleDataRight.magX;
        this.rightMagY = ieeSoleDataRight.magY;
        this.rightMagZ = ieeSoleDataRight.magZ;
        this.rightGyroX = ieeSoleDataRight.gyroX;
        this.rightGyroY = ieeSoleDataRight.gyroY;
        this.rightGyroZ = ieeSoleDataRight.gyroZ;
        this.rightTemp = ieeSoleDataRight.temp;
    }
}



// frame record data of the thorsis insole v2
[Serializable]
public class CalibrationFrameData3 : ThorsisInsolesDataV2
{
    //public variables which will be saved in the csv file

    private string testId { set; get; }
    public string timeStamp { set; get; }
    public string calibration { set; get; }
    private float bodyWeight { set; get; }
    public float leftMtkPre { set; get; }
    public float rightMtkPre { set; get; }
    public float leftCalPre { set; get; }
    public float rightCalPre { set; get; }

    public CalibrationFrameData3() { }

    public float GetWeight()
    {
        return bodyWeight;
    }

    public CalibrationFrameData3(float timeFrame, Game.PlayerData userData, CalibrationType caTy, float weight, float leftMtk, float leftCal, float rightMtk, float rightCal, Sole.SoleData2 calibratedData)
    {
        this.testId = userData.TestId;
        this.bodyWeight = weight;
        this.calibration = caTy.ToString();
        this.timeStamp = timeFrame.ToString("0.00");

        this.leftMtkPre = leftMtk;
        this.leftCalPre = leftCal;
        this.rightMtkPre = rightMtk;
        this.rightCalPre = rightCal;

        this.leftMtk1Pre = calibratedData.GetLeftMtk1Pres();
        this.leftMtk2Pre = calibratedData.GetLeftMtk2Pres();
        this.leftMtk3Pre = calibratedData.GetLeftMtk3Pres();
        this.leftMtk4Pre = calibratedData.GetLeftMtk4Pres();
        this.leftMtk5Pre = calibratedData.GetLeftMtk5Pres();
        this.leftMtk6Pre = calibratedData.GetLeftMtk6Pres();
        this.leftCal1Pre = calibratedData.GetLeftC1Pres();
        this.leftCal2Pre = calibratedData.GetLeftC2Pres();
        this.leftCal3Pre = calibratedData.GetLeftC3Pres();
        this.leftCal4Pre = calibratedData.GetLeftC4Pres();

        this.rightMtk1Pre = calibratedData.GetRightMtk1Pres();
        this.rightMtk2Pre = calibratedData.GetRightMtk2Pres();
        this.rightMtk3Pre = calibratedData.GetRightMtk3Pres();
        this.rightMtk4Pre = calibratedData.GetRightMtk4Pres();
        this.rightMtk5Pre = calibratedData.GetRightMtk5Pres();
        this.rightMtk6Pre = calibratedData.GetRightMtk6Pres();
        this.rightCal1Pre = calibratedData.GetRightC1Pres();
        this.rightCal2Pre = calibratedData.GetRightC2Pres();
        this.rightCal3Pre = calibratedData.GetRightC3Pres();
        this.rightCal4Pre = calibratedData.GetRightC4Pres();

        this.leftSoleAmbientTemp = calibratedData.GetfLeftInsoleEnvironmentTemperature;
        this.leftSoleAccelerationX = calibratedData.GetLeftInsoleAcceX;
        this.leftSoleAccelerationY = calibratedData.GetLeftInsoleAcceY;
        this.leftSoleAccelerationZ = calibratedData.GetLeftInsoleAcceZ;

        this.rightSoleAmbientTemp = calibratedData.GetfRightInsoleEnvironmentTemperature;
        this.rightSoleAccelerationX = calibratedData.GetRightInsoleAcceX;
        this.rightSoleAccelerationY = calibratedData.GetRightInsoleAcceY;
        this.rightSoleAccelerationZ = calibratedData.GetRightInsoleAcceZ;
    }
}
