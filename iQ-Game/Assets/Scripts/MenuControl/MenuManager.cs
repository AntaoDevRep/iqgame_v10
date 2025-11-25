using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MainapplicationElement
{
    [Header("Target scene index")]
    public Scenes HomeScene;
    public Scenes LastScene;
    public Scenes CurrentScene;
    public Scenes NextScene;
    [Header("Menu panel contains navigation buttons")]
    public GameObject MenuPanel;
    [Header("Small panel contains only open menu and pause buttons")]
    public GameObject ZoomPanel;
    [Header("Panel presents the loading scene effects")]
    public GameObject LoadingEffectPanel;
    public Animator MenuControlAnimator;
    public Text LoadingSceneText;
    [Header("Panel presents the pausing effects")]
    public GameObject PausedEffectPanel;
    [Header("Panel to debug the connections to the insoles")]
    public SoleDebugger SoleDebugger;

    [Header("Global flag shows whether the game was paused or not")]
    public bool WasPaused;
    [Header("Global variables controls the music volume")]
    public float MusicVolume;
    public Slider MusicVolumeSlider;
    public MusicSetting MyMusicSetting;
    [Header("Global object alive among scenes")]
    Dontdestroy dontdestroy = null;


    private IMenuManagerMusicControlCallback musicControlCallback;

    private bool debuggingSole;
    private bool normalizePre;

    void Awake()
    {
        AudioListener.pause = false;
        WasPaused = false;
        debuggingSole = false;
        normalizePre = true; 
    }


    // Start is called before the first frame update
    void Start()
    {
        if ( MainApp == null)
        {
            MainApp = GameObject.FindObjectOfType<MainApplication>();
        }

        WasPaused = false;
        if (MenuControlAnimator != null)
        {
            MenuControlAnimator.SetBool("Load", false);
        } else
        {
            Debug.LogError( this.gameObject.name + " no animator was not found on Menu Manager !");
        }

        if (MenuPanel != null)
        {
            MenuPanel.SetActive(false);
        }
        else
        {
            Debug.LogError(this.gameObject.name + " MenuPanel was not found on Menu Manager !");
        }

        if (LoadingEffectPanel != null)
        {
            LoadingEffectPanel.SetActive(false);
        }
        else
        {
            Debug.LogError(this.gameObject.name + " LoadingEffectPanel was not found on Menu Manager !");
        }

        if ( MyMusicSetting == null)
        {
            MyMusicSetting = GameObject.FindObjectOfType<MusicSetting>();
        }
        if (MyMusicSetting != null)
        {
            MusicVolumeSlider.value = MyMusicSetting.GetBackgroundMusicVolume();
        }
        else
        {
            MusicVolumeSlider.value = GameBackgroundMusicManager.MUSIC_DEFAULT_VOLUME;
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            OpenMainMenu();
        }

        if (debuggingSole)
        {
            SoleDebugger.showData(MainApp.MyPressuresManager.CurrentPressuresInput, MainApp.MyPressuresManager.InsoleDataV1, MainApp.MyPressuresManager.leftIeeSoleData, MainApp.MyPressuresManager.rightIeeSoleData);

            if (normalizePre)
            {
                SoleDebugger.showNormalizedPre(MainApp.MyPressuresManager.NormalizedLeftMtkPre, MainApp.MyPressuresManager.NormalizedLeftCalPre, MainApp.MyPressuresManager.NormalizedRightMtkPre, MainApp.MyPressuresManager.NormalizedRightCalPre);
            } else
            {
                SoleDebugger.showAbsolutePre(MainApp.MyPressuresManager.AbsoluteLeftMtkPre, MainApp.MyPressuresManager.AbsoluteLeftCalPre, MainApp.MyPressuresManager.AbsoluteRightMtkPre, MainApp.MyPressuresManager.AbsoluteRightCalPre);
            }

        }
    }

    /// <summary>
    /// Set the callback function to the music volume slider change event
    /// </summary>
    /// <param name="callback"></param>
    public void SetMusicControlCallback(IMenuManagerMusicControlCallback callback)
    {
        musicControlCallback = callback;
    }

    /// <summary>
    /// Event function of the open menu button
    /// </summary>
    public void OnOpenMenuButtonClicked()
    {
        OpenMainMenu();
    }


    /// <summary>
    /// subfunction to enable the main menu 
    /// </summary>
    private void OpenMainMenu()
    {
        if (!MenuPanel.activeSelf)
        {
            MenuPanel.SetActive(true);
            ZoomPanel.SetActive(false);
            SoleDebugger.gameObject.SetActive(false);
            Time.timeScale = 0.0f;

            if (!AudioListener.pause)
            {
                AudioListener.pause = true;
            }
            WasPaused = true;
        }
    }

    /// <summary>
    /// Event function of the pause button
    /// </summary>
    public void OnPauseButtonClicked()
    {
        if (!AudioListener.pause)
        {
            AudioListener.pause = true;
        }

        Time.timeScale = 0.0f;

        if (!PausedEffectPanel.activeSelf)
        {
            PausedEffectPanel.SetActive(true);
            ZoomPanel.SetActive(false);
            SoleDebugger.gameObject.SetActive(false);
        }

        WasPaused = true;

        Debug.Log("pause  ... ");
    }

    /// <summary>
    /// Event function of the resume button
    /// </summary>
    public void OnResumeButtonClicked()
    {
        if (AudioListener.pause)
        {
            AudioListener.pause = false;
        }

        Time.timeScale = 1.0f;

        if (PausedEffectPanel.activeSelf)
        {
            PausedEffectPanel.SetActive(false);
            ZoomPanel.SetActive(true);
            SoleDebugger.gameObject.SetActive(false);
        }

        WasPaused = false;

        Debug.Log("resume  ... ");
    }

    /// <summary>
    /// Event function of the home menu button
    /// </summary>
    public void OnHomeMenuButtonClicked()
    {
        Time.timeScale = 1.0f;
        LoadingEffectPanel.SetActive(true);
        MenuControlAnimator.SetBool("Load", true);
        LoadingSceneText.text = GetSceneName(HomeScene) + " wird geladen ... ";
        Debug.Log("load home menu ... ");
        StartCoroutine(loadScene(HomeScene));
    }

    /// <summary>
    /// Event function of the restart scene button
    /// </summary>
    public void OnRestartSceneButtonClicked()
    {
        Time.timeScale = 1.0f;
        LoadingEffectPanel.SetActive(true);
        MenuPanel.SetActive(false);
        MenuControlAnimator.SetBool("Load", true);
        LoadingSceneText.text = GetSceneName(CurrentScene) + " wird geladen ... ";
        Debug.Log("load the same scene again ... ");
        StartCoroutine(loadScene(CurrentScene));
    }

    /// <summary>
    /// Event function of the load last scene button
    /// </summary>
    public void OnLoadLastSceneButtonClicked()
    {
        Time.timeScale = 1.0f;
        LoadingEffectPanel.SetActive(true);
        MenuPanel.SetActive(false);
        MenuControlAnimator.SetBool("Load", true);
        LoadingSceneText.text = GetSceneName(LastScene) + " wird geladen ... ";
        Debug.Log("load the last scene  ... ");
        StartCoroutine(loadScene(LastScene));
    }

    /// <summary>
    /// Event function of the load next scene button
    /// </summary>
    public void OnLoadNextSceneButtonClicked()
    {
        Time.timeScale = 1.0f;
        LoadingEffectPanel.SetActive(true);
        MenuPanel.SetActive(false);
        MenuControlAnimator.SetBool("Load", true);
        LoadingSceneText.text = GetSceneName(NextScene) + " wird geladen ... ";
        Debug.Log("load the NEXT scene  ... ");
        StartCoroutine(loadScene(NextScene));
    }


    /// <summary>
    /// Event function of the close menu button
    /// </summary>
    public void OnCloseMenuPanelButtonClicked()
    {
        Time.timeScale = 1.0f;
        if (AudioListener.pause)
        {
            AudioListener.pause = false;
        }
        LoadingEffectPanel.SetActive(false);
        MenuPanel.SetActive(false);
        ZoomPanel.SetActive(true);
        SoleDebugger.gameObject.SetActive(false);
        WasPaused = false;

        Debug.Log(" close menu panel ...");
    }

    /// <summary>
    /// Event function of the close app button
    /// </summary>
    public void OnCloseAppButtonClicked()
    {
        Application.Quit();
    }

    /// <summary>
    /// Event function of the balloon game button
    /// </summary>
    public void OnBalloonGameButtonClicked()
    {
        Time.timeScale = 1.0f;
        LoadingEffectPanel.SetActive(true);
        MenuPanel.SetActive(false);
        MenuControlAnimator.SetBool("Load", true);
        LoadingSceneText.text = GetSceneName(Scenes.BALLOON_TEST) + " wird geladen ... ";
        Debug.Log("load the balloon game scene  ... ");
        StartCoroutine(loadScene(Scenes.BALLOON_TEST));
    }

    /// <summary>
    /// Event function of the apple game button
    /// </summary>
    public void OnAppleGameButtonClicked()
    {
        Time.timeScale = 1.0f;
        LoadingEffectPanel.SetActive(true);
        MenuPanel.SetActive(false);
        MenuControlAnimator.SetBool("Load", true);
        LoadingSceneText.text = GetSceneName(Scenes.APPLE_TEST) + " wird geladen ... ";
        Debug.Log("load the apple game scene  ... ");
        StartCoroutine(loadScene(Scenes.APPLE_TEST));
    }

    /// <summary>
    /// Event function of the color game button
    /// </summary>
    public void OnColorGameButtonClicked()
    {
        Time.timeScale = 1.0f;
        LoadingEffectPanel.SetActive(true);
        MenuPanel.SetActive(false);
        MenuControlAnimator.SetBool("Load", true);
        LoadingSceneText.text = GetSceneName(Scenes.COLOR_TEST) + " wird geladen ... ";
        Debug.Log("load the color game scene  ... ");
        StartCoroutine(loadScene(Scenes.COLOR_TEST));
    }

    /// <summary>
    /// Event function of the jump game button
    /// </summary>
    public void OnJumpGameButtonClicked()
    {
        Time.timeScale = 1.0f;
        LoadingEffectPanel.SetActive(true);
        MenuPanel.SetActive(false);
        MenuControlAnimator.SetBool("Load", true);
        LoadingSceneText.text = GetSceneName(Scenes.JUMP_TEST) + " wird geladen ... ";
        Debug.Log("load the jump game scene  ... ");
        StartCoroutine(loadScene(Scenes.JUMP_TEST));
    }

    /// <summary>
    /// Event function of opening the sole debugger button
    /// </summary>
    public void OnSoleDebuggerClicked()
    {
        //Debug.Log(SceneManager.GetActiveScene().name);
        //Debug.Log(SceneManager.GetActiveScene().buildIndex);

        //if (SceneManager.GetActiveScene().buildIndex == MyGUI.MAIN_MENU ||
        //    SceneManager.GetActiveScene().buildIndex == MyGUI.REACTION_TEST_SCENE ||
        //    SceneManager.GetActiveScene().buildIndex == MyGUI.JUMP_TEST ||
        //    SceneManager.GetActiveScene().buildIndex == MyGUI.END_SCENE ||
        //    SceneManager.GetActiveScene().buildIndex == MyGUI.IEE_SOLE_CONNECTION
        //    )
        //{
        //    Debug.Log("sole debugger is not support in this scene ");
        //    return;
        //}

        //Time.timeScale = 1.0f;
        //LoadingEffectPanel.SetActive(false);
        //MenuPanel.SetActive(false);
        //ZoomPanel.SetActive(false);
        ////SoleDebugger.gameObject.SetActive(true);
        ////WasPaused = false;
        //debuggingSole = true;

        //SoleDebugger.setCalibrationThreshold(MainApp.MyPressuresManager.LeftMtkMaxPre, MainApp.MyPressuresManager.LeftMtkMinPre, MainApp.MyPressuresManager.LeftHeelMaxPre, MainApp.MyPressuresManager.LeftHeelMinPre,
        //    MainApp.MyPressuresManager.RightMtkMaxPre, MainApp.MyPressuresManager.RightMtkMinPre, MainApp.MyPressuresManager.RightHeelMaxPre, MainApp.MyPressuresManager.RightHeelMinPre);


        try
        {
            dontdestroy = GameObject.Find("Donotdestroy").GetComponentInChildren<Dontdestroy>();
        }
        catch (Exception e)
        {
            Debug.LogError("unable to find object Donotdestroy: " + e);
            return;
        }

        if (dontdestroy != null)
        {
            dontdestroy.LastScene = SceneManager.GetActiveScene().buildIndex;
        }

        Time.timeScale = 1.0f;
        LoadingEffectPanel.SetActive(true);
        MenuPanel.SetActive(false);
        MenuControlAnimator.SetBool("Load", true);
        LoadingSceneText.text = GetSceneName(Scenes.INSOLE_CONTROL) + " wird geladen ... ";
        Debug.Log("load the INSOLE_CONTROL scene  ... ");
        StartCoroutine(loadScene(Scenes.INSOLE_CONTROL));


    }

    /// <summary>
    /// Event function of closing the sole debugger button
    /// </summary>
    public void OnSoleDebuggerStopped()
    {

        debuggingSole = false;

        OnCloseMenuPanelButtonClicked();
    }


    /// <summary>
    /// Event function of the dataset wrapper button
    /// </summary>
    public void OnDatasetWrapperButtonClicked()
    {

        StartScene(MyGUI.DATASET_WRAPPER);
    }

    public void OnShowNormalizedPressuresToggleChanged()
    {
        normalizePre = !normalizePre;
    }

    /// <summary>
    /// Event function of the music volume slider
    /// </summary>
    public void OnMusicSliderValueChanged()
    {
        if (AudioListener.pause)
        {
            AudioListener.pause = false;
        }

        if (MusicVolumeSlider.value >= 0 && MusicVolumeSlider.value <= 1.0f)
        {
            MusicVolume = MusicVolumeSlider.value;

            if (MyMusicSetting != null)
            {
                MyMusicSetting.SetBackgroundMusicVolume(MusicVolume);
            }

            if (musicControlCallback != null)
            {
                musicControlCallback.OnVolumeChanged(MusicVolume);
            }
            else
            {
                Debug.Log(this.gameObject.name + " no music control callback was attached to the menu manager ... ");
            }
        }
        else
        {
            Debug.Log(this.gameObject.name + " music slider value out of normal range ...");
        }
    }

    /// <summary>
    /// start a new scene with a IEnumerator function
    /// </summary>
    /// <param name="scene"></param>
    public void StartScene(int scene)
    {
        Time.timeScale = 1.0f;
        LoadingEffectPanel.SetActive(true);
        MenuPanel.SetActive(false);
        MenuControlAnimator.SetBool("Load", true);
        LoadingSceneText.text = GetSceneName((Scenes)scene) + " wird geladen ... ";
        Debug.Log("load the next scene  ... ");
        StartCoroutine(loadScene(scene));
    }

    /// <summary>
    /// async funtion to load a game scene 
    /// </summary>
    /// <param name="scene"></param>
    /// <returns></returns>
    private IEnumerator loadScene(Scenes scene)
    {
        yield return new WaitForSeconds(2.0f);
        SceneManager.LoadSceneAsync((int)scene);
    }

    /// <summary>
    /// async funtion to load a game scene 
    /// </summary>
    /// <param name="scene"></param>
    /// <returns></returns>
    private IEnumerator loadScene(int scene)
    {
        yield return new WaitForSeconds(2.0f);
        SceneManager.LoadSceneAsync(scene);
    }


    private string GetSceneName(Scenes scene)
    {
        switch (scene)
        {
            case Scenes.APPLE_TEST:
                return "Apfelspiel";
            case Scenes.BALLOON_TEST:
                return "Ballonspiel";
            case Scenes.BALL_TEST:
                return "Ballspiel";
            case Scenes.CALIBRATION:
                return "Kalibrierung";
            case Scenes.COLOR_TEST:
                return "Belastungsspiel";
            case Scenes.HOME_MENU:
                return "Hauptmenü";
            case Scenes.JUMP_TEST:
                return "Sprungspiel";
            case Scenes.QUIT:
                return "";
            case Scenes.REACTION:
                return "Reaktionspiel";
            case Scenes.SCORE:
                return "Ergebnis";
            case Scenes.TUTORIAL:
                return "Tutorial";
            case Scenes.IEE_SOLE_CONNECTION:
                return "IEE Sohle Verbindung";
            case Scenes.INSOLE_CONTROL:
                return "Sohlen-Manager";
            case Scenes.GAIT:
                return "Ganganalyse";
            case Scenes.DATASET_WRAPPER:
                return "Dataset-Wrapper";
            default:
                return "";
        }
    }

}

public interface IMenuManagerMusicControlCallback
{
    void OnVolumeChanged(float volume);
}