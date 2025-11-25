using UnityEngine;
using System;

namespace Score
{
    //[Serializable]
    //public class BfsFrameRecord : IJsonInterface
    //{
    //    private string testId { set; get; }
    //    public int taskId { set; get; }
    //    public float timeStamp { set; get; }
    //    public string balloonStatus { set; get; }                //"Ballonspiel"
    //    public string footArea { set; get; }                //"longV"
    //    public float balloonPositionX { set; get; }
    //    public float balloonPositionY { set; get; }
    //    public float balloonIdealPositionY { set; get; }
    //    public float upperBoundary { set; get; }
    //    public float lowerBoundary { set; get; }

    //    public float leftMtkPre { set; get; }
    //    public float rightMtkPre { set; get; }
    //    public float leftCalPre { set; get; }
    //    public float rightCalPre { set; get; }

    //    public float leftMtk1Pre { set; get; }
    //    public float leftMtk2Pre { set; get; }
    //    public float leftMtk3Pre { set; get; }
    //    public float leftMtk4Pre { set; get; }
    //    public float leftMtk5Pre { set; get; }
    //    public float leftCal1Pre { set; get; }
    //    public float leftCal2Pre { set; get; }
    //    public float leftCal3Pre { set; get; }
    //    public float leftCal4Pre { set; get; }

    //    public float rightMtk1Pre { set; get; }
    //    public float rightMtk2Pre { set; get; }
    //    public float rightMtk3Pre { set; get; }
    //    public float rightMtk4Pre { set; get; }
    //    public float rightMtk5Pre { set; get; }
    //    public float rightCal1Pre { set; get; }
    //    public float rightCal2Pre { set; get; }
    //    public float rightCal3Pre { set; get; }
    //    public float rightCal4Pre { set; get; }

    //    public float leftSoleTemp { set; get; }
    //    public float leftSoleAmbientTemp { set; get; }
    //    public float leftSoleAccelerationX { set; get; }
    //    public float leftSoleAccelerationY { set; get; }
    //    public float leftSoleAccelerationZ { set; get; }

    //    public float rightSoleTemp { set; get; }
    //    public float rightSoleAmbientTemp { set; get; }
    //    public float rightSoleAccelerationX { set; get; }
    //    public float rightSoleAccelerationY { set; get; }
    //    public float rightSoleAccelerationZ { set; get; }


    //    //public List<BFS_Frame_Analysedaten> BFS_Frame_Analysedaten_List = new List<BFS_Frame_Analysedaten>();

    //    public BfsFrameRecord()
    //    {

    //    }


    //    public void BFS_Analysedaten_Init(int task, Game.PlayerData userData, string footSide, string missions_name, float frame, Sole.SoleData Soledata, Vector3 Balloon_Pos, float leftMtk, float leftCal, float rightMtk, float rightCal)
    //    {
    //        if (missions_name == "" || missions_name == null)
    //        {
    //            //Debug.Log("Wrong Input of missions_name");
    //        }
    //        else
    //        {
    //            this.taskId = task;
    //            this.testId = userData.TestId;
    //            this.footArea = footSide;
    //            this.balloonStatus = missions_name;
    //            this.timeStamp = frame;
    //            this.balloonPositionX = Balloon_Pos.x;
    //            this.balloonPositionY = Balloon_Pos.y;

    //            /***"MTK1-Right", "MTK2-Right, ..., "MTK5-Right, "C1-Right",..., "C4-Right"""**/

    //            foreach (Sole.SoleSensorData Solesensordata in Soledata.GetlSensorDataList)
    //            {
    //                if (Solesensordata.Get_sSensorID == "MTK1-Right")
    //                {
    //                    this.rightMtk1Pre = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "MTK2-Right")
    //                {
    //                    this.rightMtk2Pre = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "MTK3-Right")
    //                {
    //                    this.rightMtk3Pre = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "MTK4-Right")
    //                {
    //                    this.rightMtk4Pre = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "MTK5-Right")
    //                {
    //                    this.rightMtk5Pre = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "C1-Right")
    //                {
    //                    this.rightCal1Pre = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "C2-Right")
    //                {
    //                    this.rightCal2Pre = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "C3-Right")
    //                {
    //                    this.rightCal3Pre = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "C4-Right")
    //                {
    //                    this.rightCal4Pre = Solesensordata.Get_fSensorForce;
    //                }

    //                else if (Solesensordata.Get_sSensorID == "MTK1-Left")
    //                {
    //                    this.leftMtk1Pre = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "MTK2-Left")
    //                {
    //                    this.leftMtk2Pre = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "MTK3-Left")
    //                {
    //                    this.leftMtk3Pre = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "MTK4-Left")
    //                {
    //                    this.leftMtk4Pre = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "MTK5-Left")
    //                {
    //                    this.leftMtk5Pre = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "C1-Left")
    //                {
    //                    this.leftCal1Pre = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "C2-Left")
    //                {
    //                    this.leftCal2Pre = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "C3-Left")
    //                {
    //                    this.leftCal3Pre = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "C4-Left")
    //                {
    //                    this.leftCal4Pre = Solesensordata.Get_fSensorForce;
    //                }
    //            }
    //            this.leftMtkPre = leftMtk;
    //            this.leftCalPre = leftCal;
    //            this.rightMtkPre = rightMtk;
    //            this.rightCalPre = rightCal;

    //            this.leftSoleTemp = Soledata.GetfCurrentLeftSoleTemperature;
    //            this.leftSoleAmbientTemp = Soledata.GetfLeftInsoleEnvironmentTemperature;
    //            this.leftSoleAccelerationX = Soledata.GetLeftInsoleAcceX;
    //            this.leftSoleAccelerationY = Soledata.GetLeftInsoleAcceY;
    //            this.leftSoleAccelerationZ = Soledata.GetLeftInsoleAcceZ;

    //            this.rightSoleTemp = Soledata.GetfCurrentRightSoleTemperature;
    //            this.rightSoleAmbientTemp = Soledata.GetfRightInsoleEnvironmentTemperature;
    //            this.rightSoleAccelerationX = Soledata.GetRightInsoleAcceX;
    //            this.rightSoleAccelerationY = Soledata.GetRightInsoleAcceY;
    //            this.rightSoleAccelerationZ = Soledata.GetRightInsoleAcceZ;
    //        }


    //    }

    //    public string ToJsonString()
    //    {
    //        return JsonUtility.ToJson(this);
    //    }



    //    //public void BFS_Analysedaten_Init(string missions_name)
    //    //{
    //    //    this.Aufgabe = missions_name;
    //    //    BFS_Frame_Analysedaten_List.Clear();
    //    //}

    //    //public void BFS_Analysedaten_Reset()
    //    //{
    //    //    BFS_Frame_Analysedaten_List.Clear();
    //    //}

    //}

    //frame records of the Thorsis insoles
    [Serializable]
    public class BfsFrameRecord1 : ThorsisInsolesData, IJsonInterface
    {
        private string testId { set; get; }
        public int taskId { set; get; }
        public float timeStamp { set; get; }
        public string balloonStatus { set; get; }                //"Ballonspiel"
        public string footArea { set; get; }                //"longV"
        public float balloonPositionX { set; get; }
        public float balloonPositionY { set; get; }
        public float balloonIdealPositionY { set; get; }
        public float upperBoundary { set; get; }
        public float lowerBoundary { set; get; }

        public float leftMtkPre { set; get; }
        public float rightMtkPre { set; get; }
        public float leftCalPre { set; get; }
        public float rightCalPre { set; get; }
        public float pressureScale { set; get; }

        public BfsFrameRecord1()
        {

        }


        public void BFS_Analysedaten_Init(int task, Game.PlayerData userData, string footSide, string missions_name, float frame, Sole.SoleData Soledata, Vector3 Balloon_Pos, float leftMtk, float leftCal, float rightMtk, float rightCal, float preScale)
        {
            if (missions_name == "" || missions_name == null)
            {
                //Debug.Log("Wrong Input of missions_name");
            }
            else
            {
                this.taskId = task;
                this.testId = userData.TestId;
                this.footArea = footSide;
                this.balloonStatus = missions_name;
                this.timeStamp = frame;
                this.balloonPositionX = Balloon_Pos.x;
                this.balloonPositionY = Balloon_Pos.y;

                this.leftMtk1Pre = Soledata.GetLeftMtk1Pres();
                this.leftMtk2Pre = Soledata.GetLeftMtk2Pres();
                this.leftMtk3Pre = Soledata.GetLeftMtk3Pres();
                this.leftMtk4Pre = Soledata.GetLeftMtk4Pres();
                this.leftMtk5Pre = Soledata.GetLeftMtk5Pres();
                this.leftCal1Pre = Soledata.GetLeftC1Pres();
                this.leftCal2Pre = Soledata.GetLeftC2Pres();
                this.leftCal3Pre = Soledata.GetLeftC3Pres();
                this.leftCal4Pre = Soledata.GetLeftC4Pres();

                this.rightMtk1Pre = Soledata.GetRightMtk1Pres();
                this.rightMtk2Pre = Soledata.GetRightMtk2Pres();
                this.rightMtk3Pre = Soledata.GetRightMtk3Pres();
                this.rightMtk4Pre = Soledata.GetRightMtk4Pres();
                this.rightMtk5Pre = Soledata.GetRightMtk5Pres();
                this.rightCal1Pre = Soledata.GetRightC1Pres();
                this.rightCal2Pre = Soledata.GetRightC2Pres();
                this.rightCal3Pre = Soledata.GetRightC3Pres();
                this.rightCal4Pre = Soledata.GetRightC4Pres();

                this.leftMtkPre = leftMtk;
                this.leftCalPre = leftCal;
                this.rightMtkPre = rightMtk;
                this.rightCalPre = rightCal;
                this.pressureScale = preScale;

                this.leftSoleTemp = Soledata.GetfCurrentLeftSoleTemperature;
                this.leftSoleAmbientTemp = Soledata.GetfLeftInsoleEnvironmentTemperature;
                this.leftSoleAccelerationX = Soledata.GetLeftInsoleAcceX;
                this.leftSoleAccelerationY = Soledata.GetLeftInsoleAcceY;
                this.leftSoleAccelerationZ = Soledata.GetLeftInsoleAcceZ;

                this.rightSoleTemp = Soledata.GetfCurrentRightSoleTemperature;
                this.rightSoleAmbientTemp = Soledata.GetfRightInsoleEnvironmentTemperature;
                this.rightSoleAccelerationX = Soledata.GetRightInsoleAcceX;
                this.rightSoleAccelerationY = Soledata.GetRightInsoleAcceY;
                this.rightSoleAccelerationZ = Soledata.GetRightInsoleAcceZ;
            }


        }

        public string ToJsonString()
        {
            return JsonUtility.ToJson(this);
        }
    }

    //frame records of the IEE insoles
    [Serializable]
    public class BfsFrameRecord2 : IeeInsolesData, IJsonInterface
    {
        private string testId { set; get; }
        public int taskId { set; get; }
        public float timeStamp { set; get; }
        public string balloonStatus { set; get; }                //"Ballonspiel"
        public string footArea { set; get; }                //"longV"
        public float balloonPositionX { set; get; }
        public float balloonPositionY { set; get; }
        public float balloonIdealPositionY { set; get; }
        public float upperBoundary { set; get; }
        public float lowerBoundary { set; get; }

        public float leftMtkPre { set; get; }
        public float rightMtkPre { set; get; }
        public float leftCalPre { set; get; }
        public float rightCalPre { set; get; }
        public float pressureScale { set; get; }

        public BfsFrameRecord2()
        {

        }


        public void BFS_Analysedaten_Init(int task, Game.PlayerData userData, string footSide, string missions_name, float frame, Sole.IeeSoleData ieeSoleDataLeft, Sole.IeeSoleData ieeSoleDataRight, Vector3 Balloon_Pos, float leftMtk, float leftCal, float rightMtk, float rightCal, float preScale)
        {
            if (missions_name == "" || missions_name == null)
            {
                //Debug.Log("Wrong Input of missions_name");
            }
            else
            {
                this.taskId = task;
                this.testId = userData.TestId;
                this.footArea = footSide;
                this.balloonStatus = missions_name;
                this.timeStamp = frame;
                this.balloonPositionX = Balloon_Pos.x;
                this.balloonPositionY = Balloon_Pos.y;

                this.leftMtkPre = leftMtk;
                this.leftCalPre = leftCal;
                this.rightMtkPre = rightMtk;
                this.rightCalPre = rightCal;
                this.pressureScale = preScale;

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

        public string ToJsonString()
        {
            return JsonUtility.ToJson(this);
        }
    }

    [Serializable]
    public class BfsFrameRecord3 : ThorsisInsolesDataV2, IJsonInterface
    {
        private string testId { set; get; }
        public int taskId { set; get; }
        public float timeStamp { set; get; }
        public string balloonStatus { set; get; }                //"Ballonspiel"
        public string footArea { set; get; }                //"longV"
        public float balloonPositionX { set; get; }
        public float balloonPositionY { set; get; }
        public float balloonIdealPositionY { set; get; }
        public float upperBoundary { set; get; }
        public float lowerBoundary { set; get; }

        public float leftMtkPre { set; get; }
        public float rightMtkPre { set; get; }
        public float leftCalPre { set; get; }
        public float rightCalPre { set; get; }
        public float pressureScale { set; get; }

        public BfsFrameRecord3()
        {

        }


        public void BFS_Analysedaten_Init(int task, Game.PlayerData userData, string footSide, string missions_name, float frame, Sole.SoleData2 Soledata, Vector3 Balloon_Pos, float leftMtk, float leftCal, float rightMtk, float rightCal, float preScale)
        {
            if (missions_name == "" || missions_name == null)
            {
                //Debug.Log("Wrong Input of missions_name");
            }
            else
            {
                this.taskId = task;
                this.testId = userData.TestId;
                this.footArea = footSide;
                this.balloonStatus = missions_name;
                this.timeStamp = frame;
                this.balloonPositionX = Balloon_Pos.x;
                this.balloonPositionY = Balloon_Pos.y;

                this.leftMtk1Pre = Soledata.GetLeftMtk1Pres();
                this.leftMtk2Pre = Soledata.GetLeftMtk2Pres();
                this.leftMtk3Pre = Soledata.GetLeftMtk3Pres();
                this.leftMtk4Pre = Soledata.GetLeftMtk4Pres();
                this.leftMtk5Pre = Soledata.GetLeftMtk5Pres();
                this.leftMtk6Pre = Soledata.GetLeftMtk6Pres();
                this.leftCal1Pre = Soledata.GetLeftC1Pres();
                this.leftCal2Pre = Soledata.GetLeftC2Pres();
                this.leftCal3Pre = Soledata.GetLeftC3Pres();
                this.leftCal4Pre = Soledata.GetLeftC4Pres();

                this.rightMtk1Pre = Soledata.GetRightMtk1Pres();
                this.rightMtk2Pre = Soledata.GetRightMtk2Pres();
                this.rightMtk3Pre = Soledata.GetRightMtk3Pres();
                this.rightMtk4Pre = Soledata.GetRightMtk4Pres();
                this.rightMtk5Pre = Soledata.GetRightMtk5Pres();
                this.rightMtk6Pre = Soledata.GetRightMtk6Pres();
                this.rightCal1Pre = Soledata.GetRightC1Pres();
                this.rightCal2Pre = Soledata.GetRightC2Pres();
                this.rightCal3Pre = Soledata.GetRightC3Pres();
                this.rightCal4Pre = Soledata.GetRightC4Pres();

                this.leftMtkPre = leftMtk;
                this.leftCalPre = leftCal;
                this.rightMtkPre = rightMtk;
                this.rightCalPre = rightCal;
                this.pressureScale = preScale;

                this.leftSoleAmbientTemp = Soledata.GetfLeftInsoleEnvironmentTemperature;
                this.leftSoleAccelerationX = Soledata.GetLeftInsoleAcceX;
                this.leftSoleAccelerationY = Soledata.GetLeftInsoleAcceY;
                this.leftSoleAccelerationZ = Soledata.GetLeftInsoleAcceZ;

                this.rightSoleAmbientTemp = Soledata.GetfRightInsoleEnvironmentTemperature;
                this.rightSoleAccelerationX = Soledata.GetRightInsoleAcceX;
                this.rightSoleAccelerationY = Soledata.GetRightInsoleAcceY;
                this.rightSoleAccelerationZ = Soledata.GetRightInsoleAcceZ;
            }


        }

        public string ToJsonString()
        {
            return JsonUtility.ToJson(this);
        }
    }


}

