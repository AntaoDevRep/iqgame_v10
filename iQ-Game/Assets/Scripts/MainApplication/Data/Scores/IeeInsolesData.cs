using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Score
{
    [Serializable]
    public class IeeInsolesData
    {
        //public string leftMac { get; set; }
        public int leftHalluxPre { get; set; }
        public int leftToesPre { get; set; }
        public int leftMet1Pre { get; set; }
        public int leftMet3Pre { get; set; }
        public int leftMet5Pre { get; set; }
        public int leftArchPre { get; set; }
        public int leftHeelLPre { get; set; }
        public int leftHeelRPre { get; set; }
        public int leftAccX { get; set; }
        public int leftAccY { get; set; }
        public int leftAccZ { get; set; }
        public int leftGyroX { get; set; }
        public int leftGyroY { get; set; }
        public int leftGyroZ { get; set; }
        public int leftMagX { get; set; }
        public int leftMagY { get; set; }
        public int leftMagZ { get; set; }
        public int leftTemp { get; set; }


        //public string rightMac { get; set; }
        public int rightHalluxPre { get; set; }
        public int rightToesPre { get; set; }
        public int rightMet1Pre { get; set; }
        public int rightMet3Pre { get; set; }
        public int rightMet5Pre { get; set; }
        public int rightArchPre { get; set; }
        public int rightHeelLPre { get; set; }
        public int rightHeelRPre { get; set; }
        public int rightAccX { get; set; }
        public int rightAccY { get; set; }
        public int rightAccZ { get; set; }
        public int rightGyroX { get; set; }
        public int rightGyroY { get; set; }
        public int rightGyroZ { get; set; }
        public int rightMagX { get; set; }
        public int rightMagY { get; set; }
        public int rightMagZ { get; set; }
        public int rightTemp { get; set; }

        public void Init(Sole.IeeSoleData ieeSoleDataLeft, Sole.IeeSoleData ieeSoleDataRight)
        {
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


}

