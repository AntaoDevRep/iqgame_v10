
using System;
using UnityEngine;

namespace Score
{
    [Serializable]
    public class BfsGameData : IJsonInterface
    {
        private string testId { set; get; }
        public Game.Level version { set; get; }
        public FootArea footArea { set; get; }
        public Skyline skyline { set; get; }
        public int totalTasks { set; get; }
        public int totalRestarts { set; get; }
        public float balloonSpeedX { set; get; }
        public float balloonSpeedY { set; get; }
        //// the max. and min. pressure thresholds from the calibration phase
        public float leftMtkMaxPre { set; get; } // max pressure during pressing on the -left forefoot- with full strength while sitting
        public float leftMtkMinPre { set; get; } // average pressure of the -left forefoot- during balanced sitting
        public float leftCalMaxPre { set; get; }  // max pressure during pressing on the -left heel- with full strength while sitting
        public float leftCalMinPre { set; get; }  // average pressure of the -left heel- during balanced sitting
        public float rightMtkMaxPre { set; get; }  // max pressure during pressing on the -right forefoot- with full strength while sitting
        public float rightMtkMinPre { set; get; }  // average pressure of the -right forefoot- during balanced sitting
        public float rightCalMaxPre { set; get; }  // max pressure during pressing on the -right heel- with full strength while sitting
        public float rightCalMinPre { set; get; }  // average pressure of the -right heel- during balanced sitting

        //public float preMaxScale { set; get; }
        //public float preMinScale { set; get; }

        public BfsGameData()
        {

        }

        public string GetTestId()
        {
            return testId;
        }

        public void BFS_SpielDaten_Init(string spiel, Game.PlayerData userdata, Score.FootArea foot, float balloonHorSpeed, float balloonVerSpeed, Game.Level gamelevel)
        {
            this.testId = userdata.TestId;
            this.version = gamelevel;
            switch (gamelevel)
            {
                case Game.Level.shortV:
                    this.totalTasks = Score.BFS_ConstData.SHORT_VERSION_TASKS_NUM;
                    this.skyline = Skyline.Magdeburg;
                    break;
                case Game.Level.middleV:
                    this.totalTasks = Score.BFS_ConstData.MIDDLE_VERSION_TASKS_NUM;
                    this.skyline = Skyline.Magdeburg;
                    break;
                case Game.Level.longV:
                    this.totalTasks = Score.BFS_ConstData.LONG_VERSION_TASKS_NUM;
                    this.skyline = Skyline.Berlin;
                    break;
                case Game.Level.extraV:
                    this.totalTasks = Score.BFS_ConstData.EXTRA_VERSION_TASKS_NUM;
                    this.skyline = Skyline.Muenchen;
                    break;
                default: break;
            }
            //this.Spieler_Name = userdata.FamilyName;
            //this.Spieler_Vorname = userdata.GivenName;
            //this.Spieler_Geburtstag = userdata.Birthday;
            this.footArea = foot;
            this.totalRestarts = 0; //This parameter will be changed every new start.
            this.balloonSpeedX = balloonHorSpeed;
            this.balloonSpeedY = balloonVerSpeed;
        }

        //public void BFS_SpielDaten_Newstart_Update()
        //{
        //    this.totalRestarts++;
        //}
        public void initBfsCalibationThresholds(float mtkLeftMax, float mtkLeftMin, float calLeftMax, float calLeftMin, float mtkRechtsMax, float mtkRechtsMin, float calRechtsMax, float calRechtsMin)
        {
            this.leftMtkMaxPre = mtkLeftMax;
            this.leftMtkMinPre = mtkLeftMin;
            this.leftCalMaxPre = calLeftMax;
            this.leftCalMinPre = calLeftMin;
            this.rightMtkMaxPre = mtkRechtsMax;
            this.rightMtkMinPre = mtkRechtsMin;
            this.rightCalMaxPre = calRechtsMax;
            this.rightCalMinPre = calRechtsMin;
        }

        //public void initBfsInputThresholds(float max, float min)
        //{
        //    this.preMaxScale = max;
        //    this.preMinScale = min;
        //}

        public string ToJsonString()
        {       
            return JsonUtility.ToJson(this);
        }
    }

}

