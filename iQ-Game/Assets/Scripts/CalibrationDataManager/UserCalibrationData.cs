using System;
using System.Collections.Generic;
using UnityEngine;

namespace Calibration
{
    [Serializable]
    public class UserCalibrationData
    {
        [SerializeField]
        public string sUserID { get; set; }
        public DateTime date { get; set; }
        public float leftMtkMax { get; set; }
        public float leftMtkMin { get; set; }
        public float leftCalMax { get; set; }
        public float leftCalMin { get; set; }
        public float rightMtkMax { get; set; }
        public float rightMtkMin { get; set; }
        public float rightCalMax { get; set; }
        public float rightCalMin { get; set; }

        public UserCalibrationData()
        {

        }

        public UserCalibrationData(string id, DateTime updatedDate, float leftMtkMax, float leftMtkMin, float leftCalMax, float leftCalMin, float rightMtkMax, float rightMtkMin, float rightCalMax, float rightCalMin)
        {
            this.sUserID = id;
            this.date = updatedDate;
            this.leftMtkMax = leftMtkMax;
            this.leftMtkMin = leftMtkMin;
            this.leftCalMax = leftCalMax;
            this.leftCalMin = leftCalMin;
            this.rightMtkMax = rightMtkMax;
            this.rightMtkMin = rightMtkMin;
            this.rightCalMax = rightCalMax;
            this.rightCalMin = rightCalMin;
        }
    }

    public class UsersCalibrationData
    {
        public List<UserCalibrationData> data = new List<UserCalibrationData>();

        public UsersCalibrationData()
        {

        }

        public void update(UserCalibrationData ucd)
        {
            data.Add(ucd);
        }
    }
}


