using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Score
{
    [Serializable]
    public class ThorsisInsolesDataV2
    {
        public float leftMtk1Pre { set; get; }
        public float leftMtk2Pre { set; get; }
        public float leftMtk3Pre { set; get; }
        public float leftMtk4Pre { set; get; }
        public float leftMtk5Pre { set; get; }
        public float leftMtk6Pre { set; get; }
        public float leftCal1Pre { set; get; }
        public float leftCal2Pre { set; get; }
        public float leftCal3Pre { set; get; }
        public float leftCal4Pre { set; get; }

        public float rightMtk1Pre { set; get; }
        public float rightMtk2Pre { set; get; }
        public float rightMtk3Pre { set; get; }
        public float rightMtk4Pre { set; get; }
        public float rightMtk5Pre { set; get; }
        public float rightMtk6Pre { set; get; }
        public float rightCal1Pre { set; get; }
        public float rightCal2Pre { set; get; }
        public float rightCal3Pre { set; get; }
        public float rightCal4Pre { set; get; }

        public float leftSoleAmbientTemp { set; get; }
        public float leftSoleAccelerationX { set; get; }
        public float leftSoleAccelerationY { set; get; }
        public float leftSoleAccelerationZ { set; get; }

        public float rightSoleAmbientTemp { set; get; }
        public float rightSoleAccelerationX { set; get; }
        public float rightSoleAccelerationY { set; get; }
        public float rightSoleAccelerationZ { set; get; }
    }
}

