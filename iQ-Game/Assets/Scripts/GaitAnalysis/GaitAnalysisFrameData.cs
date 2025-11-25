using Score;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// frame data model of the Thorsis insole v1.0
/// </summary>
public class GaitAnalysisFrameData1 : ThorsisInsolesData
{
    public string testId { set; get; }
    public string timeStamp { set; get; }
    public int phaseNo { set; get; }

    //local varieables for the functionality
    private Sole.SoleData cCalibratedSoleData = new Sole.SoleData();

    public GaitAnalysisFrameData1() { }

    public GaitAnalysisFrameData1( float timeFrame, int phase, Sole.SoleData calibratedData)
    {
        this.cCalibratedSoleData = calibratedData;
        this.timeStamp = timeFrame.ToString("0.00");
        this.phaseNo = phase;

        this.leftMtk1Pre = this.cCalibratedSoleData.GetLeftMtk1Pres();
        this.leftMtk2Pre = this.cCalibratedSoleData.GetLeftMtk2Pres();
        this.leftMtk3Pre = this.cCalibratedSoleData.GetLeftMtk3Pres();
        this.leftMtk4Pre = this.cCalibratedSoleData.GetLeftMtk4Pres();
        this.leftMtk5Pre = this.cCalibratedSoleData.GetLeftMtk5Pres();
        this.leftCal1Pre = this.cCalibratedSoleData.GetLeftC1Pres();
        this.leftCal2Pre = this.cCalibratedSoleData.GetLeftC2Pres();
        this.leftCal3Pre = this.cCalibratedSoleData.GetLeftC3Pres();
        this.leftCal4Pre = this.cCalibratedSoleData.GetLeftC4Pres();

        this.rightMtk1Pre = this.cCalibratedSoleData.GetRightMtk1Pres();
        this.rightMtk2Pre = this.cCalibratedSoleData.GetRightMtk2Pres();
        this.rightMtk3Pre = this.cCalibratedSoleData.GetRightMtk3Pres();
        this.rightMtk4Pre = this.cCalibratedSoleData.GetRightMtk4Pres();
        this.rightMtk5Pre = this.cCalibratedSoleData.GetRightMtk5Pres();
        this.rightCal1Pre = this.cCalibratedSoleData.GetRightC1Pres();
        this.rightCal2Pre = this.cCalibratedSoleData.GetRightC2Pres();
        this.rightCal3Pre = this.cCalibratedSoleData.GetRightC3Pres();
        this.rightCal4Pre = this.cCalibratedSoleData.GetRightC4Pres();

        this.leftSoleTemp = this.cCalibratedSoleData.GetfCurrentLeftSoleTemperature;
        this.leftSoleAmbientTemp = this.cCalibratedSoleData.GetfLeftInsoleEnvironmentTemperature;
        this.leftSoleAccelerationX = this.cCalibratedSoleData.GetLeftInsoleAcceX;
        this.leftSoleAccelerationY = this.cCalibratedSoleData.GetLeftInsoleAcceY;
        this.leftSoleAccelerationZ = this.cCalibratedSoleData.GetLeftInsoleAcceZ;

        this.rightSoleTemp = this.cCalibratedSoleData.GetfCurrentRightSoleTemperature;
        this.rightSoleAmbientTemp = this.cCalibratedSoleData.GetfRightInsoleEnvironmentTemperature;
        this.rightSoleAccelerationX = this.cCalibratedSoleData.GetRightInsoleAcceX;
        this.rightSoleAccelerationY = this.cCalibratedSoleData.GetRightInsoleAcceY;
        this.rightSoleAccelerationZ = this.cCalibratedSoleData.GetRightInsoleAcceZ;
    }

    public string ToJsonString()
    {
        return JsonUtility.ToJson(this);
    }
}

/// <summary>
/// frame data model of the IEE insole
/// </summary>
public class GaitAnalysisFrameData2 : IeeInsolesData
{
    public string timeStamp { set; get; }
    public int phaseNo { set; get; }

    //local varieables for the functionality
    private Sole.IeeSoleData left = new Sole.IeeSoleData();
    private Sole.IeeSoleData right = new Sole.IeeSoleData();

    public GaitAnalysisFrameData2() { }

    public GaitAnalysisFrameData2(float timeFrame, int phase, Sole.IeeSoleData ieeSoleDataLeft, Sole.IeeSoleData ieeSoleDataRight)
    {
        this.left = ieeSoleDataLeft;
        this.right = ieeSoleDataRight;
        this.timeStamp = timeFrame.ToString("0.00");
        this.phaseNo = phase;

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

    public string ToJsonString()
    {
        return JsonUtility.ToJson(this);
    }
}

/// <summary>
/// frame data model of the Thorsis insole v2.0
/// </summary>
public class GaitAnalysisFrameData3 : ThorsisInsolesDataV2
{
    public string timeStamp { set; get; }
    public int phaseNo { set; get; }

    //local varieables for the functionality
    private Sole.SoleData2 cCalibratedSoleData = new Sole.SoleData2();

    public GaitAnalysisFrameData3() { }

    public GaitAnalysisFrameData3(float timeFrame, int phase, Sole.SoleData2 calibratedData)
    {
        this.cCalibratedSoleData = calibratedData;
        this.timeStamp = timeFrame.ToString("0.00");
        this.phaseNo = phase;

        this.leftMtk1Pre = this.cCalibratedSoleData.GetLeftMtk1Pres();
        this.leftMtk2Pre = this.cCalibratedSoleData.GetLeftMtk2Pres();
        this.leftMtk3Pre = this.cCalibratedSoleData.GetLeftMtk3Pres();
        this.leftMtk4Pre = this.cCalibratedSoleData.GetLeftMtk4Pres();
        this.leftMtk5Pre = this.cCalibratedSoleData.GetLeftMtk5Pres();
        this.leftMtk6Pre = this.cCalibratedSoleData.GetLeftMtk6Pres();
        this.leftCal1Pre = this.cCalibratedSoleData.GetLeftC1Pres();
        this.leftCal2Pre = this.cCalibratedSoleData.GetLeftC2Pres();
        this.leftCal3Pre = this.cCalibratedSoleData.GetLeftC3Pres();
        this.leftCal4Pre = this.cCalibratedSoleData.GetLeftC4Pres();

        this.rightMtk1Pre = this.cCalibratedSoleData.GetRightMtk1Pres();
        this.rightMtk2Pre = this.cCalibratedSoleData.GetRightMtk2Pres();
        this.rightMtk3Pre = this.cCalibratedSoleData.GetRightMtk3Pres();
        this.rightMtk4Pre = this.cCalibratedSoleData.GetRightMtk4Pres();
        this.rightMtk5Pre = this.cCalibratedSoleData.GetRightMtk5Pres();
        this.rightMtk6Pre = this.cCalibratedSoleData.GetRightMtk6Pres();
        this.rightCal1Pre = this.cCalibratedSoleData.GetRightC1Pres();
        this.rightCal2Pre = this.cCalibratedSoleData.GetRightC2Pres();
        this.rightCal3Pre = this.cCalibratedSoleData.GetRightC3Pres();
        this.rightCal4Pre = this.cCalibratedSoleData.GetRightC4Pres();

        this.leftSoleAmbientTemp = this.cCalibratedSoleData.GetfLeftInsoleEnvironmentTemperature;
        this.leftSoleAccelerationX = this.cCalibratedSoleData.GetLeftInsoleAcceX;
        this.leftSoleAccelerationY = this.cCalibratedSoleData.GetLeftInsoleAcceY;
        this.leftSoleAccelerationZ = this.cCalibratedSoleData.GetLeftInsoleAcceZ;

        this.rightSoleAmbientTemp = this.cCalibratedSoleData.GetfRightInsoleEnvironmentTemperature;
        this.rightSoleAccelerationX = this.cCalibratedSoleData.GetRightInsoleAcceX;
        this.rightSoleAccelerationY = this.cCalibratedSoleData.GetRightInsoleAcceY;
        this.rightSoleAccelerationZ = this.cCalibratedSoleData.GetRightInsoleAcceZ;
    }

    public string ToJsonString()
    {
        return JsonUtility.ToJson(this);
    }
}

