using System;
using System.Collections.Generic;
using UnityEngine;

public class Navigator : Singleton<Navigator>
{

    public GameObject Navigator_Panel;
    public GameObject Navigator_Trigger;
    public bool navigatorOpened = false;

    private List<Test> tests = new List<Test>();
    private MainGameDataContainer gameDataContainer;

    // Use this for initialization
    void Start()
    {
        Navigator_Panel.SetActive(false);

        try
        {
            gameDataContainer = GameObject.Find("Donotdestroy").GetComponentInChildren<MainGameDataContainer>();
        }
        catch (Exception ex)
        {
            //Debug.LogError("MainGameDataContainer was not found.");

        }
    }

    // Update is called once per frame
    void Update()
    {

    }


    public void setTests(List<Test> tests)
    {
        if (tests != null)
        {
            this.tests = tests;
        }

    }

    public void navigator_open_eventer()
    {
        this.Navigator_Panel.SetActive(!navigatorOpened);
        if (navigatorOpened)
        {
            Navigator_Trigger.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, 180f));
        }
        else
        {
            Navigator_Trigger.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, 0f));
        }
        navigatorOpened = !navigatorOpened;

    }

    public void navigator_to_bfs_eventer()
    {
        MyGUI.instance.GameMenuSelectionInput(MyGUI.BALLOON_TEST);
    }
    public void navigator_to_afs_eventer()
    {
        MyGUI.instance.GameMenuSelectionInput(MyGUI.APPLE_TEST);
    }
    public void navigator_to_fbs_eventer()
    {
        MyGUI.instance.GameMenuSelectionInput(MyGUI.PRESSURE_LEVEL_TEST);
    }
    public void navigator_to_hm_eventer()
    {
        MyGUI.instance.GameMenuSelectionInput(MyGUI.MAIN_MENU);
    }

    public void navigator_eventer(EventID eventid)
    {

        switch (eventid)
        {
            case EventID.NAVIGATOR_TRIGGER:
                this.navigator_open_eventer();
                break;

            case EventID.NAVIGATOR_TO_NEXT_TEST:
                this.gameDataContainer.loadNextTest();
                Navigator_Panel.SetActive(false);
                break;

            case EventID.NAVIGATOT_TO_HM:
                MyGUI.instance.loadTest(0);
                Navigator_Panel.SetActive(false);
                break;

            case EventID.NAVIGATOT_TO_BFS_SHORT:
                Navigator_Panel.SetActive(false);
                gameDataContainer.GameData.setGameLevel(1);
                gameDataContainer.GameData.setWithTutorial(true);
                MyGUI.instance.loadTest(1);
                break;
            case EventID.NAVIGATOT_TO_BFS_MIDDLE:
                Navigator_Panel.SetActive(false);
                gameDataContainer.GameData.setGameLevel(2);
                gameDataContainer.GameData.setWithTutorial(true);
                MyGUI.instance.loadTest(1);
                break;
            case EventID.NAVIGATOT_TO_BFS_LONG:
                Navigator_Panel.SetActive(false);
                gameDataContainer.GameData.setGameLevel(3);
                gameDataContainer.GameData.setWithTutorial(true);
                MyGUI.instance.loadTest(1);
                break;
            case EventID.NAVIGATOT_TO_BFS_EXTRA:
                Navigator_Panel.SetActive(false);
                gameDataContainer.GameData.setGameLevel(4);
                gameDataContainer.GameData.setWithTutorial(true);
                MyGUI.instance.loadTest(1);
                break;

            case EventID.NAVIGATOT_TO_AFS_SHORT:
                Navigator_Panel.SetActive(false);
                gameDataContainer.GameData.setGameLevel(1);
                gameDataContainer.GameData.setWithTutorial(true);
                MyGUI.instance.loadTest(2);
                break;
            case EventID.NAVIGATOT_TO_AFS_MIDDLE:
                Navigator_Panel.SetActive(false);
                gameDataContainer.GameData.setGameLevel(2);
                gameDataContainer.GameData.setWithTutorial(true);
                MyGUI.instance.loadTest(2);
                break;
            case EventID.NAVIGATOT_TO_AFS_LONG:
                Navigator_Panel.SetActive(false);
                gameDataContainer.GameData.setGameLevel(3);
                gameDataContainer.GameData.setWithTutorial(true);
                MyGUI.instance.loadTest(2);
                break;
            case EventID.NAVIGATOT_TO_AFS_EXTRA:
                Navigator_Panel.SetActive(false);
                gameDataContainer.GameData.setGameLevel(4);
                gameDataContainer.GameData.setWithTutorial(true);
                MyGUI.instance.loadTest(2);
                break;

            case EventID.NAVIGATOT_TO_FBS_SHORT:
                Navigator_Panel.SetActive(false);
                gameDataContainer.GameData.setGameLevel(1);
                gameDataContainer.GameData.setWithTutorial(true);
                MyGUI.instance.loadTest(3);
                break;
            case EventID.NAVIGATOT_TO_FBS_MIDDLE:
                Navigator_Panel.SetActive(false);
                gameDataContainer.GameData.setGameLevel(2);
                gameDataContainer.GameData.setWithTutorial(true);
                MyGUI.instance.loadTest(3);
                break;
            case EventID.NAVIGATOT_TO_FBS_LONG:
                Navigator_Panel.SetActive(false);
                gameDataContainer.GameData.setGameLevel(3);
                gameDataContainer.GameData.setWithTutorial(true);
                MyGUI.instance.loadTest(3);
                break;
            case EventID.NAVIGATOT_TO_FBS_EXTRA:
                Navigator_Panel.SetActive(false);
                gameDataContainer.GameData.setGameLevel(4);
                gameDataContainer.GameData.setWithTutorial(true);
                MyGUI.instance.loadTest(3);
                break;
            default: break;
        }

    }

}
