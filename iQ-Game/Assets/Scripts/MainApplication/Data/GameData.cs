using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
    
namespace Game
{
    [Serializable]
    public class BalloonGameSetting
    {
        // Order of the control foot
        private List<Score.FootArea> ControlFootOrder;

        public BalloonGameSetting()
        {
            ControlFootOrder = null;
        }

        public List<Score.FootArea> GetControlFootOrder()
        {
            return ControlFootOrder;
        }

        public void OnControlFootOrderDefined(Score.FootArea first, Score.FootArea second)
        {
            ControlFootOrder = new List<Score.FootArea>();
            ControlFootOrder.Add(first);
            ControlFootOrder.Add(second);
        }


        /// <summary>
        /// A method that will be called when the user played the balloon game with a forefoot (left or right)
        /// </summary>
        /// <returns>true, if the user has played the balloon game twice, one time with left foot, second time with right foot</returns>
        /// <returns>false, if the user has only played the balloon game once, with left or right foot</returns>
        public bool OnBalloonGameFinished()
        {
            if (ControlFootOrder == null)
            {
                Debug.LogError("null ControlFootOrder by OnBalloonGameFinished ...");
                return false;
            } 

            if (ControlFootOrder.Count == 2)
            {
                ControlFootOrder.RemoveAt(0);
                return false;
            }

            if (ControlFootOrder.Count == 1)
            {
                return true;
            }

            return false;
        }

        public bool BothFeetPlayed()
        {
            if (ControlFootOrder != null && ControlFootOrder.Count == 0)
            {
                return true;
            }

            return false;
        }
    }









    [Serializable]
    public class GameData
    {
        public const int DEFAULT_PRESSURE_SMOOTHING_INDEX = 1;
        public const int DEFAULT_PRESSURE_SMOOTHING_INDEX_FBS = 10;
        public const int DEFAULT_PRESSURE_SMOOTHING_INDEX_JUMP_GAME = 1;

        public const int DEFAULT_SENSORS_CALCULATION_INDEX = 1;

        private bool calibrationDataIsAvailable;
        private bool withTutorial { get; set; }
        private bool standardCalibrationEnabled { get; set; }

        private Game.Level gameLevel;

        private int pressureSmoothingIndexBfs;
        private int pressureSmoothingIndexAfs;
        private int pressureSmoothingIndexFbs;
        private int pressureSmoothingIndexJumpGame;

        private int sensorsCalculationIndexBfs;
        private int sensorsCalculationIndexAfs;
        private int sensorsCalculationIndexFbs;

        private GameResultContainer GameResultContainer;

        private GameResultEvaluator GameResultEvaluator;


        private float FingerReaction;

        public float getFingerReaction() { return FingerReaction; }

        public void setFingerReaction(float fingerReaction)
        {
            this.FingerReaction = fingerReaction;
        }


        public GameResultContainer getGameResultContainer() { return this.GameResultContainer; }

        public GameResultEvaluator getGameResultEvaluator() { return this.GameResultEvaluator; }

        public Game.Level getGameLevel() { return gameLevel; }

        public int getGameLevelNumber() {
            switch (gameLevel)
            {
                case Game.Level.shortV:
                    return 1;

                case Game.Level.middleV:
                    return 2;

                case Game.Level.longV:
                    return 3;

                case Game.Level.extraV:
                    return 4;

                default:
                    return 1;
            }

        }


        public void setGameLevel(int gameLevel)
        {
            switch (gameLevel)
            {
                case 1:
                    this.gameLevel = Game.Level.shortV;
                    break;
                case 2:
                    this.gameLevel = Game.Level.middleV;
                    break;
                case 3:
                    this.gameLevel = Game.Level.longV;
                    break;
                case 4:
                    this.gameLevel = Game.Level.extraV;
                    break;
                default: break;
            }
            Debug.Log("set gameLevel to " + gameLevel);

        }


        public bool getWithTutorial() { return withTutorial; }

        public void setWithTutorial(bool with)
        {
            //Debug.Log("set with tutorial to " + with);
            this.withTutorial = with;
            Debug.Log("setWithTutorial: " + with);
        }

        public bool isCalibrationDataAvailable() { return this.calibrationDataIsAvailable; }

        public void setCalibrationDataAvailable(bool avai) { this.calibrationDataIsAvailable = avai; Debug.Log("setCalibrationDataAvailable: " + avai);}

        public bool isStandardCalibrationEnabled() { return this.standardCalibrationEnabled; }

        public void setStandardCalibrationEnabled(bool value) { 
            this.standardCalibrationEnabled = value;
            Debug.Log("setStandardCalibrationEnabled: " + value);
        }


        public GameData(int gameLevel)
        {
            this.calibrationDataIsAvailable = false;
            this.gameLevel = Game.Level.middleV;
            this.withTutorial = true;
            this.standardCalibrationEnabled = true;
            this.pressureSmoothingIndexBfs = DEFAULT_PRESSURE_SMOOTHING_INDEX;
            this.pressureSmoothingIndexAfs = DEFAULT_PRESSURE_SMOOTHING_INDEX;
            this.pressureSmoothingIndexFbs = DEFAULT_PRESSURE_SMOOTHING_INDEX_FBS;
            this.pressureSmoothingIndexJumpGame = DEFAULT_PRESSURE_SMOOTHING_INDEX_JUMP_GAME;
            this.sensorsCalculationIndexBfs = DEFAULT_SENSORS_CALCULATION_INDEX;
            this.sensorsCalculationIndexAfs = DEFAULT_SENSORS_CALCULATION_INDEX;
            this.sensorsCalculationIndexFbs = DEFAULT_SENSORS_CALCULATION_INDEX;
            this.GameResultContainer = new GameResultContainer();
            this.FingerReaction = 0.0f;
        }

        public void setPressureSmoothingIndex(Scenes test, int index)
        {
            //Debug.Log("set PressureSmoothingIndex of " + test.ToString() + "  to " + index);
            switch (test)
            {
                case Scenes.BALLOON_TEST:
                    this.pressureSmoothingIndexBfs = index;
                    break;
                case Scenes.APPLE_TEST:
                    this.pressureSmoothingIndexAfs = index;
                    break;
                case Scenes.COLOR_TEST:
                    this.pressureSmoothingIndexFbs = index;
                    break;
                case Scenes.JUMP_TEST:
                    this.pressureSmoothingIndexJumpGame = index;
                    break;
                default:
                    //Debug.LogError("Wrong test num during setting the PressureSmoothingIndex!");
                    break;
            }
        }

        public int getPressureSmoothingIndex(Scenes test)
        {
            switch (test)
            {
                case Scenes.BALLOON_TEST:
                    return this.pressureSmoothingIndexBfs;
                case Scenes.APPLE_TEST:
                    return this.pressureSmoothingIndexAfs;
                case Scenes.COLOR_TEST:
                    return this.pressureSmoothingIndexFbs;
                case Scenes.JUMP_TEST:
                    return this.pressureSmoothingIndexJumpGame;
                default:
                    //Debug.LogError("Wrong test num during setting the PressureSmoothingIndex!");
                    return DEFAULT_PRESSURE_SMOOTHING_INDEX;
            }
        }

        public void setSensorsCalculationIndex(Scenes test, int index)
        {
            //Debug.Log("set SensorsCalculationIndex of " + test.ToString() + "  to " + index);
            switch (test)
            {
                case Scenes.BALLOON_TEST:
                    this.sensorsCalculationIndexBfs = index;
                    break;
                case Scenes.APPLE_TEST:
                    this.sensorsCalculationIndexAfs = index;
                    break;
                case Scenes.COLOR_TEST:
                    this.sensorsCalculationIndexFbs = index;
                    break;
                default:
                    //Debug.LogError("Wrong test num during setting the SensorsCalculationIndex!");
                    break;
            }
        }

        public int getSensorsCalculationIndex(Scenes test)
        {
            switch (test)
            {
                case Scenes.BALLOON_TEST:
                    return this.sensorsCalculationIndexBfs;
                case Scenes.APPLE_TEST:
                    return this.sensorsCalculationIndexAfs;
                case Scenes.COLOR_TEST:
                    return this.sensorsCalculationIndexFbs;
                default:
                    //Debug.LogError("Wrong test num during setting the SensorsCalculationIndex!");
                    return DEFAULT_SENSORS_CALCULATION_INDEX;
            }
        }
    }

    [Serializable]
    public class PlayerData
    {
        public string ProbandId { get; set; }
        public string FamilyName { get; set; }
        public string GivenName { get; set; }
        public string LogininTime { get; set; }
        public string SavedFolder { get; set; }
        public string TestId { get; set; }
        public string TestDeviceId { get; set; }
        public string Study { get; set; }
        public string TesterId { get; set; }
        public string Gender { get; set; }
        public string Age { get; set; }
        public string Weight { get; set; }
        public string Height { get; set; }
        public string Shoesize { get; set; }
        public string Info { get; set; }

        public PlayerData()
        {
            ProbandId = "New Created";
            FamilyName = "New Created";
            GivenName = "New Created";
            LogininTime= "New Created";
            SavedFolder = "New Created";
            TestId = "New Created";
            TestDeviceId = "New Created";
            Study = "New Created";
            TesterId = "New Created";
            Gender = "New Created";
            Age = "New Created";
            Weight = "New Created";
            Height = "New Created";
            Shoesize = "New Created";
            Info = "New Created";
        }

        public PlayerData(string proband,string familyName,string givenName, string study, string testerId) 
        {
            ProbandId = proband ?? throw new ArgumentNullException(nameof(proband));
            FamilyName = familyName ?? throw new ArgumentNullException(nameof(familyName));
            GivenName = givenName ?? throw new ArgumentNullException(nameof(givenName));
            Study = study ?? throw new ArgumentNullException(nameof(study));
            TesterId = testerId ?? throw new ArgumentNullException(nameof(testerId));

            LogininTime = System.DateTime.Now.ToString(Const.DEFAULT_DATE_FORMAT);
            TestId = this.ProbandId + System.DateTime.Now.ToString(Const.TEST_ID_FORMART);
            TestDeviceId = SystemInfo.deviceUniqueIdentifier;

            SavedFolder = "Not Set";
            Gender = "Not Set";
            Age = "Not Set";
            Weight = "Not Set";
            Height = "Not Set";
            Shoesize = "Not Set";
            Info = "Not Set";
        }
    }

    public class CalibrationData
    {
        //public variables which will be saved in the csv file
        public string Zeitrahmen { set; get; }
        public string Kalibrierung { set; get; }
        public float DruckMtkLinks { set; get; }
        public float DruckMtkRechts { set; get; }
        public float DruckCalLinks { set; get; }
        public float DruckCalRechts { set; get; }

        public float Druck_L_MTK1 { set; get; }
        public float Druck_L_MTK2 { set; get; }
        public float Druck_L_MTK3 { set; get; }
        public float Druck_L_MTK4 { set; get; }
        public float Druck_L_MTK5 { set; get; }
        public float Druck_L_C1 { set; get; }
        public float Druck_L_C2 { set; get; }
        public float Druck_L_C3 { set; get; }
        public float Druck_L_C4 { set; get; }

        public float Druck_R_MTK1 { set; get; }
        public float Druck_R_MTK2 { set; get; }
        public float Druck_R_MTK3 { set; get; }
        public float Druck_R_MTK4 { set; get; }
        public float Druck_R_MTK5 { set; get; }
        public float Druck_R_C1 { set; get; }
        public float Druck_R_C2 { set; get; }
        public float Druck_R_C3 { set; get; }
        public float Druck_R_C4 { set; get; }

        //local varieables for the functionality
        private CalibrationType caliType;
        private Sole.SoleData cCalibratedSoleData = new Sole.SoleData();


        public CalibrationData() { }

        public CalibrationData(CalibrationType caTy, Sole.SoleData calibratedData)
        {
            this.caliType = caTy;
            this.cCalibratedSoleData = calibratedData;
            this.Kalibrierung = this.caliType.ToString();
            this.Zeitrahmen = System.DateTime.Now.ToString(Const.DEFAULT_DATE_FORMAT);

            this.DruckMtkLinks = this.cCalibratedSoleData.GetLeftFrontAverageValue;
            this.DruckMtkRechts = this.cCalibratedSoleData.GetRightFrontAverageValue;
            this.DruckCalLinks = this.cCalibratedSoleData.GetLeftBackAverageValue;
            this.DruckCalRechts = this.cCalibratedSoleData.GetRightBackAverageValue;

            this.Druck_L_MTK1 = this.cCalibratedSoleData.GetLeftMtk1Pres();
            this.Druck_L_MTK2 = this.cCalibratedSoleData.GetLeftMtk2Pres();
            this.Druck_L_MTK3 = this.cCalibratedSoleData.GetLeftMtk3Pres();
            this.Druck_L_MTK4 = this.cCalibratedSoleData.GetLeftMtk4Pres();
            this.Druck_L_MTK5 = this.cCalibratedSoleData.GetLeftMtk5Pres();
            this.Druck_L_C1 = this.cCalibratedSoleData.GetLeftC1Pres();
            this.Druck_L_C2 = this.cCalibratedSoleData.GetLeftC2Pres();
            this.Druck_L_C3 = this.cCalibratedSoleData.GetLeftC3Pres();
            this.Druck_L_C4 = this.cCalibratedSoleData.GetLeftC4Pres();

            this.Druck_R_MTK1 = this.cCalibratedSoleData.GetRightMtk1Pres();
            this.Druck_R_MTK2 = this.cCalibratedSoleData.GetRightMtk2Pres();
            this.Druck_R_MTK3 = this.cCalibratedSoleData.GetRightMtk3Pres();
            this.Druck_R_MTK4 = this.cCalibratedSoleData.GetRightMtk4Pres();
            this.Druck_R_MTK5 = this.cCalibratedSoleData.GetRightMtk5Pres();
            this.Druck_R_C1 = this.cCalibratedSoleData.GetRightC1Pres();
            this.Druck_R_C2 = this.cCalibratedSoleData.GetRightC2Pres();
            this.Druck_R_C3 = this.cCalibratedSoleData.GetRightC3Pres();
            this.Druck_R_C4 = this.cCalibratedSoleData.GetRightC4Pres();
        }

        public float getLimitedRegionalPre(FootRegion fFootRegion, float fMax, float fMin)
        {
            float pre = 0.0f;


            switch (fFootRegion)
            {
                case FootRegion.LEFT_MTK:
                    pre = cCalibratedSoleData.GetLeftFrontAverageValue;
                    break;

                case FootRegion.LEFT_HEEL:
                    pre = cCalibratedSoleData.GetLeftBackAverageValue;
                    break;

                case FootRegion.RIGHT_MTK:
                    pre = cCalibratedSoleData.GetRightFrontAverageValue;
                    break;

                case FootRegion.RIGHT_HEEL:
                    pre = cCalibratedSoleData.GetRightBackAverageValue;
                    break;
            }

            if (pre > fMax)
            {
                return fMax;
            }
            else if (pre < fMin)
            {
                return fMin;
            }
            else
            {
                return pre;
            }
        }

        public Sole.SoleData GetCalibratedSoleData()
        {
            return this.cCalibratedSoleData;
        }
    }

    public class BfsScoreData
    {
        private Level testLevel;
        private Score.FootArea controlFoot;
        private int collectedSmileys;
        private int totalSmileys;


        public BfsScoreData(Level level, Score.FootArea foot, int collectedSmileys, int totalSmileys)
        {
            this.testLevel = level;
            this.controlFoot = foot;
            this.collectedSmileys = collectedSmileys;
            this.totalSmileys = totalSmileys;
        }

        public string GetScore()
        {
            return this.collectedSmileys + "/" + this.totalSmileys;

        }

        public float GetScorePercent()
        {
            return ((float)this.collectedSmileys) / ((float)this.totalSmileys);
        }

        public Score.FootArea GetControlFoot()
        {
            return this.controlFoot;
        }

    }

    public class AfsScoreData
    {
        private Level testLevel;
        private int collectedApples;
        private int totalApples;

        public AfsScoreData(Level level, int collectedApples, int totalApples)
        {
            this.testLevel = level;
            this.collectedApples = collectedApples;
            this.totalApples = totalApples;
        }

        public string GetScore()
        {
            return this.collectedApples + "/" + this.totalApples;
        }

        public float GetScorePercent()
        {
            return ((float)this.collectedApples) / ((float)this.totalApples);
        }
    }

    public class FbsScoreData
    {
        private Level testLevel;
        private int collectedSmileys;
        private int totalSmileys;


        public FbsScoreData(Level level, int collectedSmileys, int totalSmileys)
        {
            this.testLevel = level;
            this.collectedSmileys = collectedSmileys;
            this.totalSmileys = totalSmileys;
        }

        public string GetScore()
        {
            return this.collectedSmileys + "/" + this.totalSmileys;
        }

        public float GetScorePercent()
        {
            return ((float)this.collectedSmileys) / ((float)this.totalSmileys);
        }
    }

    public class JpsScoreData
    {
        private Level testLevel;
        private int jumpCount;
        private int taskCount;


        public JpsScoreData(Level level, int jumps, int tasks)
        {
            this.testLevel = level;
            this.jumpCount = jumps;
            this.taskCount = tasks;
        }

        public string GetScore()
        {
            int dev = jumpCount - taskCount;

            if (dev < 0)
            {
                return "0";
            } else
            {
                return dev + "/" + taskCount;
            }

        }

        public float GetScorePercent()
        {
            Debug.Log("jumps " + jumpCount + "  tasks " + taskCount);
            int dev = jumpCount - taskCount;
            if (dev < 0)
            {
                return 0.0f;
            }
            else if (dev == 0)
            {
                return 1.0f;
            } else if (dev >= taskCount)
            {
                return 0.0f;
            }
            {
                return 1.0f - ((float)dev) / ((float)taskCount);
            }
        }
    }

    public class TestsScoreData
    {
        private List<Game.BfsScoreData> BfsTestsScoreData;
        private List<Game.AfsScoreData> AfsTestsScoreData;
        private List<Game.FbsScoreData> FbsTestsScoreData;
        private List<Game.JpsScoreData> JpsTestsScoreData;

        public TestsScoreData()
        {
            BfsTestsScoreData = new List<Game.BfsScoreData>();
            AfsTestsScoreData = new List<Game.AfsScoreData>();
            FbsTestsScoreData = new List<Game.FbsScoreData>();
            JpsTestsScoreData = new List<Game.JpsScoreData>();
        }

        public List<Game.BfsScoreData> GetBfsTestsScoreDataList()
        {
            return this.BfsTestsScoreData;
        }

        public List<Game.AfsScoreData> GetAfsTestsScoreDataList()
        {
            return this.AfsTestsScoreData;
        }

        public List<Game.FbsScoreData> GetFbsTestsScoreDataList()
        {
            return this.FbsTestsScoreData;
        }

        public List<Game.JpsScoreData> GetJpsTestsScoreDataList()
        {
            return this.JpsTestsScoreData;
        }
    }

    public enum Level
    {
        shortV,
        middleV,
        longV,
        extraV
    }

    public enum ControlFoot
    {
        left,
        right
    }

    public enum ScoreLevel
    {

    }
}


