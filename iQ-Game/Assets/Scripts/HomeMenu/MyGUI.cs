using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MyGUI : Singleton<MyGUI>
{
    public const int INSOLE_CONTROL = 0;
    public const int MAIN_MENU = 1;
    public const int BALLOON_TEST = 2;
    public const int APPLE_TEST = 3;
    public const int PRESSURE_LEVEL_TEST = 4;
    public const int END_SCENE = 5;
    public const int TUTORIAL_SCENE = 6;
    public const int CALIBRATION_SCENE = 7;
    public const int REACTION_TEST_SCENE = 8;
    public const int ROLL_A_BALL_TEST_SCENE = 9;
    public const int JUMP_TEST = 10;
    public const int GAIT_ANALYSIS_SCENE = 11;
    public const int IEE_SOLE_CONNECTION = 12;
    public const int DATASET_WRAPPER = 13;

    public const int BFS_UbungSceneNum = 4;
    public const int BFS_Level1_SceneNum = 5;
    public const int BFS_Level2_SceneNum = 6;
    public const int BFS_Level3_SceneNum = 7;

    //----------Constance--------------------------//
    public const string Game_Setting = "Setting";

    public const string F_Game_Tutorial = "FarbspielTut";
    public const string F_Game_Easy = "FarbspielAnf";
    public const string F_Game_Normal = "FarbspielFor";
    public const string F_Game_Expert = "FarbspielExp";

    public const string B_Game_Tutorial = "Ballonfahrt-Tut";
    public const string B_Game_Easy = "Ballonfahrt-Magdeburg";
    public const string B_Game_Normal = "Ballonfahrt-Berlin";
    public const string B_Game_Expert = "Ballonfahrt-München";

    public const string A_Game_Tutorial = "TutorialApple"; //remember to change it after add the apple game
    public const string A_Game_Easy = "----";
    public const string A_Game_Normal = "---";
    public const string A_Game_Expert = "----";

    public const string Game_Analysis = "StepTest";

    //----------Varieable--------------------------//
    public bool loadScene = false;
    [SerializeField]
    private int scene;
    [SerializeField]
    private Text loadingText;
    public GameObject Loading;
    //public GameObject buttons;
    public int _INavigation;
    public Sprite mainmenuLogo;
    public Sprite afsLogo;
    public Sprite bfsLogo;
    public Sprite fbsLogo;
    public Sprite tutorialLogo;
    public Sprite calibrationLogo;

    public Image loadingTestLogo;

    void Start()
    {
        _INavigation = 0;
        //loadScene = false;
        //Loading.SetActive(false);
    }

    void Update()
    {
        // If the new scene has started loading...
        if (loadScene == true)
        {
            updateLoadingView(scene);
        }
    }


    private void updateLoadingView(int sceneNum)
    {
        Loading.SetActive(true);
        if (loadingTestLogo != null && loadingText != null)
        {
            switch (sceneNum)
            {
                case INSOLE_CONTROL:
                    loadingText.text = "Verbindungsmanager wird geladen...";
                    loadingTestLogo.sprite = mainmenuLogo;
                    break;

                case MAIN_MENU:
                    loadingText.text = "Hauptmenü wird geladen...";
                    loadingTestLogo.sprite = mainmenuLogo;
                    break;

                case BALLOON_TEST:
                    loadingText.text = "Ballonfahrtest wird geladen...";
                    loadingTestLogo.sprite = bfsLogo;
                    //Debug.Log("Ballonfahrtest wird geladen...");
                    break;

                case APPLE_TEST:
                    loadingText.text = "Apfelfangentest wird geladen...";
                    loadingTestLogo.sprite = afsLogo;
                    break;

                case PRESSURE_LEVEL_TEST:
                    loadingText.text = "Belastungstest wird geladen...";
                    loadingTestLogo.sprite = fbsLogo;
                    break;

                case TUTORIAL_SCENE:
                    loadingText.text = "Tutorial wird geladen...";
                    loadingTestLogo.sprite = tutorialLogo;
                    break;

                case CALIBRATION_SCENE:
                    loadingText.text = "Kalibrierung wird geladen...";
                    loadingTestLogo.sprite = calibrationLogo;
                    break;

                case REACTION_TEST_SCENE:
                    loadingText.text = "Reaktionstest wird geladen...";
                    loadingTestLogo.sprite = null;
                    break;

                case JUMP_TEST:
                    loadingText.text = "Springen Spiel wird geladen...";
                    loadingTestLogo.sprite = null;
                    break;

                case END_SCENE:
                    loadingText.text = "Ergebnis wird geladen...";
                    loadingTestLogo.sprite = null;
                    break;

                case ROLL_A_BALL_TEST_SCENE:
                    loadingText.text = "Ballspiel wird geladen...";
                    loadingTestLogo.sprite = null;
                    break;

                default:
                    loadingText.text = "laden...";
                    loadingTestLogo.sprite = null;
                    //Debug.Log("no name scene is loading...");
                    break;
            }

            loadingText.color = new Color(loadingText.color.r, loadingText.color.g, loadingText.color.b, Mathf.PingPong(Time.time, 1));
        }
    }

    //provide a access to initialize the related scene depending on the buttons´ input of home menu, and load the right scene
    public void GameMenuSelectionInput(int ScenenumInput)
    {
        InitNewScene(ScenenumInput);
    }
    //provide a access for the different game to jump back to the home menu
    public void HomeMenuNavigationInput(int sInput) //input equal to 1, then jump back
    {
        // //Debug.Log("Click on " + sInput);
        InitHomeMenu(sInput);

    }
    //provide a access for the different game to jump to the setting menu
    public void SettingMenuNavigationInput(int sInput) //input equal to 1, then jump back
    {
        // //Debug.Log("Click on " + sInput);
        InitSettingMenu(sInput);

    }

    public void loadNextTest(Test nextTest)
    {
        switch (nextTest)
        {
            case Test.BALLOON_TEST_EXTRA:
            case Test.BALLOON_TEST_LONG:
            case Test.BALLOON_TEST_MIDDLE:
            case Test.BALLOON_TEST_SHORT:
                InitNewScene(MyGUI.BALLOON_TEST);
                break;
            case Test.APPLE_TEST_EXTRA:
            case Test.APPLE_TEST_LONG:
            case Test.APPLE_TEST_MIDDLE:
            case Test.APPLE_TEST_SHORT:
                InitNewScene(MyGUI.APPLE_TEST);
                break;
            case Test.COLOR_TEST_EXTRA:
            case Test.COLOR_TEST_LONG:
            case Test.COLOR_TEST_MIDDLE:
            case Test.COLOR_TEST_SHORT:
                InitNewScene(MyGUI.PRESSURE_LEVEL_TEST);
                break;

            case Test.BALL_TEST_EXTRA:
            case Test.BALL_TEST_LONG:
            case Test.BALL_TEST_MIDDLE:
            case Test.BALL_TEST_SHORT:
                InitNewScene(MyGUI.ROLL_A_BALL_TEST_SCENE);
                break;

            case Test.JUMP_TEST_EXTRA:
            case Test.JUMP_TEST_LONG:
            case Test.JUMP_TEST_MIDDLE:
            case Test.JUMP_TEST_SHORT:
                InitNewScene(MyGUI.JUMP_TEST);
                break;
            default: break;
        }
    }

    public void loadTest(int Scenenum)
    {
        InitNewScene(Scenenum);

    }

    private void InitNewScene(int Scenenum)
    {
        //Debug.Log(Scenenum);
        loadScene = true;
        scene = Scenenum;
        // ...and start a coroutine that will load the desired scene.
        StartCoroutine(LoadNewScene());
    }

    private void InitHomeMenu(int iButton)
    {
        _INavigation += iButton;

        if (_INavigation == -1)
        {
            loadScene = true;

            // ...and start a coroutine that will load the desired scene.
            StartCoroutine(LoadNewScene());
            scene = 0;
        }
    }
    private void InitSettingMenu(int iButton)
    {
        _INavigation += iButton;

        if (_INavigation == -1)
        {
            loadScene = true;

            // ...and start a coroutine that will load the desired scene.
            StartCoroutine(LoadNewScene());
            scene = 2;
        }
    }
    // The coroutine runs on its own at the same time as Update() and takes an integer indicating which scene to load.
    IEnumerator LoadNewScene()
    {

        // This line waits for 3 seconds before executing the next line in the coroutine.
        // This line is only necessary for this demo. The scenes are so simple that they load too fast to read the "Loading..." text.
        yield return new WaitForSeconds(1);

        // Start an asynchronous operation to load the scene that was passed to the LoadNewScene coroutine.
        AsyncOperation async = SceneManager.LoadSceneAsync(scene);

        // While the asynchronous operation to load the new scene is not yet complete, continue waiting until it's done.
        while (!async.isDone)
        {
            yield return null;
        }
        //Debug.Log("Loading complete!");
    }


    public void App_quit()
    {
        Application.Quit();
    }
}
