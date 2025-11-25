using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Main class to manage all the  usrer data, game data( include results )
/// </summary>
public class MainGameDataContainer : Singleton<MainGameDataContainer>
{
    [Header("This is general object that will not be destroyed among scene navigations")]
    public Game.GameData GameData = new Game.GameData(1);
    public Game.PlayerData Userdata = new Game.PlayerData();

    public CalibrationDataSet CalibrationDataSet = new CalibrationDataSet();

    public Game.CalibrationData SittingCalibrationData = new Game.CalibrationData();
    public Game.CalibrationData StandingCalibrationData = new Game.CalibrationData();
    public Game.TestsScoreData tTestsScoreData = new Game.TestsScoreData();

    public Score.BFS_Data bfsDataLeft;
    public Score.BFS_Data bfsDataRight;
    public Score.AFS_Data afsData;
    public Score.FBS_Data fbsData;
    public Score.JumpScoreData jpsData;

    public string firstInsoleMac { get; set; }
    public string secondInsoleMac { get; set; }
    public string firstInsoleName { get; set; }
    public string secondInsoleName { get; set; }

    public List<Test> tests = new List<Test>();

    private bool testIsLoading = false;
    private Test nextTest = Test.BALLOON_TEST_SHORT;



    public Game.BalloonGameSetting BalloonGameSetting;
 
    public MainGameDataContainer()
    {
        BalloonGameSetting = new Game.BalloonGameSetting();

        GameData = new Game.GameData(1);
        Userdata = new Game.PlayerData();
        CalibrationDataSet = new CalibrationDataSet();

        SittingCalibrationData = new Game.CalibrationData();
        StandingCalibrationData = new Game.CalibrationData();
        tTestsScoreData = new Game.TestsScoreData();

        //balloonTestFootOrder = 0; //1: right -> left, 2: left -> right , 0: not set yet

        setDefaultTests();

        testIsLoading = false;
        nextTest = Test.BALLOON_TEST_SHORT;

    }

    // Use this for initialization
    void Start()
    {
        int sceneLoaded = SceneManager.GetActiveScene().buildIndex;
        if (sceneLoaded == 0)
        {
            setDefaultTests();

            GameData.setWithTutorial(true);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }


    public void restartMainGameDataContainer()
    {
        Debug.Log(this.gameObject.name + " re-initialize the MainGameDataContainer ... ");
        GameData = new Game.GameData(1);
        Userdata = new Game.PlayerData();
        CalibrationDataSet = new CalibrationDataSet();

        SittingCalibrationData = new Game.CalibrationData();
        StandingCalibrationData = new Game.CalibrationData();
        tTestsScoreData = new Game.TestsScoreData();

        //balloonTestFootOrder = 0; //1: right -> left, 2: left -> right , 0: not set yet

        tests = new List<Test>();
        testIsLoading = false;
        nextTest = Test.BALLOON_TEST_MIDDLE;

        int sceneLoaded = SceneManager.GetActiveScene().buildIndex;
        if (sceneLoaded == 0)
        {
            setDefaultTests();
            GameData.setWithTutorial(true);
        }

    }

    public void setDefaultTests()
    {
        tests = new List<Test>();
        tests.Add(Test.BALLOON_TEST_MIDDLE);
        tests.Add(Test.APPLE_TEST_MIDDLE);
        tests.Add(Test.COLOR_TEST_MIDDLE);
        tests.Add(Test.JUMP_TEST_MIDDLE);

    }

    public void initTestOrderList(int gameLevel)
    {
        bool containsBalloonGame = false;
        bool containsAppleGame = false;
        bool containsColorGame = false;
        bool containsJumpGame = false;
        if (tests != null)
        {
            if (tests.Contains(Test.BALLOON_TEST_SHORT) || tests.Contains(Test.BALLOON_TEST_MIDDLE) || tests.Contains(Test.BALLOON_TEST_LONG))
            {
                containsBalloonGame = true;
            }
            if (tests.Contains(Test.APPLE_TEST_SHORT) || tests.Contains(Test.APPLE_TEST_MIDDLE) || tests.Contains(Test.APPLE_TEST_LONG))
            {
                containsAppleGame = true;
            }
            if (tests.Contains(Test.COLOR_TEST_SHORT) || tests.Contains(Test.COLOR_TEST_MIDDLE) || tests.Contains(Test.COLOR_TEST_LONG))
            {
                containsColorGame = true;
            }

            containsJumpGame = true;
        }

        tests = new List<Test>();
        switch (gameLevel)
        {
            case 1:
                if (containsBalloonGame)
                {
                    tests.Add(Test.BALLOON_TEST_SHORT);
                }
                if (containsAppleGame)
                {
                    tests.Add(Test.APPLE_TEST_SHORT);
                }
                if (containsColorGame)
                {
                    tests.Add(Test.COLOR_TEST_SHORT);
                }
                if (containsJumpGame)
                {
                    tests.Add(Test.JUMP_TEST_SHORT);
                }
                break;
            case 2:
                if (containsBalloonGame)
                {
                    tests.Add(Test.BALLOON_TEST_MIDDLE);
                }
                if (containsAppleGame)
                {
                    tests.Add(Test.APPLE_TEST_MIDDLE);
                }
                if (containsColorGame)
                {
                    tests.Add(Test.COLOR_TEST_MIDDLE);
                }
                if (containsJumpGame)
                {
                    tests.Add(Test.JUMP_TEST_MIDDLE);
                }
                break;
            case 3:
                if (containsBalloonGame)
                {
                    tests.Add(Test.BALLOON_TEST_LONG);
                }
                if (containsAppleGame)
                {
                    tests.Add(Test.APPLE_TEST_LONG);
                }
                if (containsColorGame)
                {
                    tests.Add(Test.COLOR_TEST_LONG);
                }
                if (containsJumpGame)
                {
                    tests.Add(Test.JUMP_TEST_LONG);
                }
                break;
            default:
                break;
        }

        //Navigator.instance.setTests(tests);
    }

    public void removeTestFromList(Scenes sc)
    {
        switch (sc)
        {
            case Scenes.BALLOON_TEST:
                if (this.tests.Contains(Test.BALLOON_TEST_SHORT))
                {
                    this.tests.Remove(Test.BALLOON_TEST_SHORT);
                }
                if (this.tests.Contains(Test.BALLOON_TEST_MIDDLE))
                {
                    this.tests.Remove(Test.BALLOON_TEST_MIDDLE);
                }
                if (this.tests.Contains(Test.BALLOON_TEST_LONG))
                {
                    this.tests.Remove(Test.BALLOON_TEST_LONG);
                }
                if (this.tests.Contains(Test.BALLOON_TEST_EXTRA))
                {
                    this.tests.Remove(Test.BALLOON_TEST_EXTRA);
                }
                break;
            case Scenes.APPLE_TEST:
                if (this.tests.Contains(Test.APPLE_TEST_SHORT))
                {
                    this.tests.Remove(Test.APPLE_TEST_SHORT);
                }
                if (this.tests.Contains(Test.APPLE_TEST_MIDDLE))
                {
                    this.tests.Remove(Test.APPLE_TEST_MIDDLE);
                }
                if (this.tests.Contains(Test.APPLE_TEST_LONG))
                {
                    this.tests.Remove(Test.APPLE_TEST_LONG);
                }
                if (this.tests.Contains(Test.APPLE_TEST_EXTRA))
                {
                    this.tests.Remove(Test.APPLE_TEST_EXTRA);
                }
                break;
            case Scenes.COLOR_TEST:
                if (this.tests.Contains(Test.COLOR_TEST_SHORT))
                {
                    this.tests.Remove(Test.COLOR_TEST_SHORT);
                }
                if (this.tests.Contains(Test.COLOR_TEST_MIDDLE))
                {
                    this.tests.Remove(Test.COLOR_TEST_MIDDLE);
                }
                if (this.tests.Contains(Test.COLOR_TEST_LONG))
                {
                    this.tests.Remove(Test.COLOR_TEST_LONG);
                }
                if (this.tests.Contains(Test.COLOR_TEST_EXTRA))
                {
                    this.tests.Remove(Test.COLOR_TEST_EXTRA);
                }
                break;
            case Scenes.BALL_TEST:
                if (this.tests.Contains(Test.BALL_TEST_SHORT))
                {
                    this.tests.Remove(Test.BALL_TEST_SHORT);
                }
                if (this.tests.Contains(Test.BALL_TEST_MIDDLE))
                {
                    this.tests.Remove(Test.BALL_TEST_MIDDLE);
                }
                if (this.tests.Contains(Test.BALL_TEST_LONG))
                {
                    this.tests.Remove(Test.BALL_TEST_LONG);
                }
                if (this.tests.Contains(Test.BALL_TEST_EXTRA))
                {
                    this.tests.Remove(Test.BALL_TEST_EXTRA);
                }
                break;
            case Scenes.JUMP_TEST:
                if (this.tests.Contains(Test.JUMP_TEST_SHORT))
                {
                    this.tests.Remove(Test.JUMP_TEST_SHORT);
                }
                if (this.tests.Contains(Test.JUMP_TEST_MIDDLE))
                {
                    this.tests.Remove(Test.JUMP_TEST_MIDDLE);
                }
                if (this.tests.Contains(Test.JUMP_TEST_LONG))
                {
                    this.tests.Remove(Test.JUMP_TEST_LONG);
                }
                if (this.tests.Contains(Test.JUMP_TEST_EXTRA))
                {
                    this.tests.Remove(Test.JUMP_TEST_EXTRA);
                }
                break;
            default:break;
        }
    }

    public void loadNextTest()
    {
        if (tests == null)
        {
            //Debug.Log("Tests in MainGameDataContainer was not initialized...");
        }
        else if (tests.Count == 0)
        {
            if (testIsLoading)
            {
                //Debug.Log("Acknowledge scene is loading...");
            }
            else
            {
                MyGUI.instance.loadTest(4);
                testIsLoading = true;
            }
        }
        else
        {
            if (testIsLoading)
            {
                //Debug.Log(nextTest + " is loading...");
            }
            else
            {
                try
                {
                    nextTest = tests[0];
                    tests.RemoveAt(0);

                    switch (nextTest)
                    {
                        case Test.BALLOON_TEST_EXTRA:
                            GameData.setGameLevel(4);
                            MyGUI.instance.loadTest(1);
                            break;
                        case Test.BALLOON_TEST_LONG:
                            GameData.setGameLevel(3);
                            MyGUI.instance.loadTest(1);
                            break;
                        case Test.BALLOON_TEST_MIDDLE:
                            GameData.setGameLevel(2);
                            MyGUI.instance.loadTest(1);
                            break;
                        case Test.BALLOON_TEST_SHORT:
                            GameData.setGameLevel(1);
                            MyGUI.instance.loadTest(1);
                            break;
                        case Test.APPLE_TEST_EXTRA:
                            GameData.setGameLevel(4);
                            MyGUI.instance.loadTest(2);
                            break;
                        case Test.APPLE_TEST_LONG:
                            GameData.setGameLevel(3);
                            MyGUI.instance.loadTest(2);
                            break;
                        case Test.APPLE_TEST_MIDDLE:
                            GameData.setGameLevel(2);
                            MyGUI.instance.loadTest(2);
                            break;
                        case Test.APPLE_TEST_SHORT:
                            GameData.setGameLevel(1);
                            MyGUI.instance.loadTest(2);
                            break;
                        case Test.COLOR_TEST_EXTRA:
                            GameData.setGameLevel(4);
                            MyGUI.instance.loadTest(3);
                            break;
                        case Test.COLOR_TEST_LONG:
                            GameData.setGameLevel(3);
                            MyGUI.instance.loadTest(3);
                            break;
                        case Test.COLOR_TEST_MIDDLE:
                            GameData.setGameLevel(2);
                            MyGUI.instance.loadTest(3);
                            break;
                        case Test.COLOR_TEST_SHORT:
                            GameData.setGameLevel(1);
                            MyGUI.instance.loadTest(3);
                            break;

                        case Test.BALL_TEST_EXTRA:
                            GameData.setGameLevel(4);
                            MyGUI.instance.loadTest(MyGUI.ROLL_A_BALL_TEST_SCENE);
                            break;
                        case Test.BALL_TEST_LONG:
                            GameData.setGameLevel(3);
                            MyGUI.instance.loadTest(MyGUI.ROLL_A_BALL_TEST_SCENE);
                            break;
                        case Test.BALL_TEST_MIDDLE:
                            GameData.setGameLevel(2);
                            MyGUI.instance.loadTest(MyGUI.ROLL_A_BALL_TEST_SCENE);
                            break;
                        case Test.BALL_TEST_SHORT:
                            GameData.setGameLevel(1);
                            MyGUI.instance.loadTest(MyGUI.ROLL_A_BALL_TEST_SCENE);
                            break;

                        case Test.JUMP_TEST_EXTRA:
                            GameData.setGameLevel(4);
                            MyGUI.instance.loadTest(MyGUI.JUMP_TEST);
                            break;
                        case Test.JUMP_TEST_LONG:
                            GameData.setGameLevel(3);
                            MyGUI.instance.loadTest(MyGUI.JUMP_TEST);
                            break;
                        case Test.JUMP_TEST_MIDDLE:
                            GameData.setGameLevel(2);
                            MyGUI.instance.loadTest(MyGUI.JUMP_TEST);
                            break;
                        case Test.JUMP_TEST_SHORT:
                            GameData.setGameLevel(1);
                            MyGUI.instance.loadTest(MyGUI.JUMP_TEST);
                            break;
                        default: break;
                    }
                    //MyGUI.instance.loadTest((int)(nextTest));
                    //if (navigaterViewer != null)
                    //{
                    //    navigaterViewer.startLoadingView(tests[0]);
                    //}

                    testIsLoading = true;
                }
                catch (Exception ex)
                {
                    //Debug.LogError("An error occurs during navigating to the next test: " + ex);
                }
            }



        }
    }

    public void setTestLoaded() { this.testIsLoading = false; }
}


public enum Test
{
    BALLOON_TEST_SHORT = 1,
    BALLOON_TEST_MIDDLE = 2,
    BALLOON_TEST_LONG = 3,
    BALLOON_TEST_EXTRA = 4,

    APPLE_TEST_SHORT = 5,
    APPLE_TEST_MIDDLE = 6,
    APPLE_TEST_LONG = 7,
    APPLE_TEST_EXTRA = 8,

    COLOR_TEST_SHORT = 9,
    COLOR_TEST_MIDDLE = 10,
    COLOR_TEST_LONG = 11,
    COLOR_TEST_EXTRA = 12,

    BALL_TEST_SHORT = 13,
    BALL_TEST_MIDDLE = 14,
    BALL_TEST_LONG = 15,
    BALL_TEST_EXTRA = 16,

    JUMP_TEST_SHORT = 17,
    JUMP_TEST_MIDDLE = 18,
    JUMP_TEST_LONG = 19,
    JUMP_TEST_EXTRA = 20,
}