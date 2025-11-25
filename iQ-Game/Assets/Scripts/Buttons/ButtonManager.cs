using System;
using System.Collections.Generic;
using UnityEngine;

public class ButtonManager : MonoBehaviour
{
    public Scenes targetScene;
    MainGameDataContainer Gamedatacontainer;
    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void buttonEventer()
    {
        if (targetScene == Scenes.QUIT)
        {
            try
            {
                Gamedatacontainer = GameObject.Find("Donotdestroy").GetComponentInChildren<MainGameDataContainer>();
                Destroy(Gamedatacontainer.gameObject);
                //Debug.Log(this.gameObject.name + " destroy the MainGameDataContainer! ");

            }
            catch (System.Exception MyreceiverException)
            {
                //Debug.Log(this.gameObject.name + " MainGameDataContainer is missing! ");
                //Debug.Log(MyreceiverException);
            }

            MyGUI.instance.App_quit();
        }
        else
        {
            try
            {
                Gamedatacontainer = GameObject.Find("Donotdestroy").GetComponentInChildren<MainGameDataContainer>();
                if (Gamedatacontainer != null)
                {
                    Gamedatacontainer.removeTestFromList(targetScene);
                }
            }
            catch (Exception ex)
            {
                //Debug.LogException(ex, this);
            }

            MyGUI.instance.loadTest((int)targetScene);


            //if (targetScene == Scenes.CALIBRATION || targetScene == Scenes.HOME_MENU || targetScene == Scenes.SCORE)
            //{
            //    MyGUI.instance.loadTest((int)targetScene);
            //}
            //else
            //{
            //    if (Gamedatacontainer.tests.Count > 0)
            //    {
            //        Test nextTest = Gamedatacontainer.tests[0];
            //        MyGUI.instance.loadNextTest(nextTest);
            //    } else
            //    {
            //        MyGUI.instance.loadTest(MyGUI.END_SCENE);
            //    }
            //}
        }
    }





    private bool containsScene(List<Test> tests, Scenes scenes)
    {
        if (tests != null)
        {
            if (scenes == Scenes.BALLOON_TEST)
            {
                return tests.Contains(Test.BALLOON_TEST_SHORT) || tests.Contains(Test.BALLOON_TEST_MIDDLE) || tests.Contains(Test.BALLOON_TEST_LONG) || tests.Contains(Test.BALLOON_TEST_EXTRA);
            }
            else if (scenes == Scenes.APPLE_TEST)
            {
                return tests.Contains(Test.APPLE_TEST_SHORT) || tests.Contains(Test.APPLE_TEST_MIDDLE) || tests.Contains(Test.APPLE_TEST_LONG) || tests.Contains(Test.APPLE_TEST_EXTRA);
            }
            else if (scenes == Scenes.COLOR_TEST)
            {
                return tests.Contains(Test.COLOR_TEST_SHORT) || tests.Contains(Test.COLOR_TEST_MIDDLE) || tests.Contains(Test.COLOR_TEST_LONG) || tests.Contains(Test.COLOR_TEST_EXTRA);
            }
            else if (scenes == Scenes.JUMP_TEST)
            {
                return tests.Contains(Test.JUMP_TEST_SHORT) || tests.Contains(Test.JUMP_TEST_MIDDLE) || tests.Contains(Test.JUMP_TEST_LONG) || tests.Contains(Test.JUMP_TEST_EXTRA);
            }

            return false;
        }
        else
        {
            return false;
        }


    }
}


public enum Scenes
{
    INSOLE_CONTROL = MyGUI.INSOLE_CONTROL,
    HOME_MENU = MyGUI.MAIN_MENU,
    BALLOON_TEST = MyGUI.BALLOON_TEST,
    APPLE_TEST = MyGUI.APPLE_TEST,
    COLOR_TEST = MyGUI.PRESSURE_LEVEL_TEST,
    BALL_TEST = MyGUI.ROLL_A_BALL_TEST_SCENE,
    JUMP_TEST = MyGUI.JUMP_TEST,
    REACTION = MyGUI.REACTION_TEST_SCENE,
    TUTORIAL = MyGUI.TUTORIAL_SCENE,
    CALIBRATION = MyGUI.CALIBRATION_SCENE,
    SCORE = MyGUI.END_SCENE,
    GAIT = MyGUI.GAIT_ANALYSIS_SCENE,
    DATASET_WRAPPER = MyGUI.DATASET_WRAPPER,
    IEE_SOLE_CONNECTION = MyGUI.IEE_SOLE_CONNECTION,
    QUIT = -1

  
}


