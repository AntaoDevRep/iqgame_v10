using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// partical class for the functions of versions editor
public partial class TestsManager : MonoBehaviour
{
    public GameObject testsManagerPanel;
    public Button clearAllButton;
    public List<Toggle> testToggles;
    public List<Toggle> versionToggles;
    private MainGameDataContainer Gamedatacontainer;
    // Use this for initialization
    void Start()
    {
        getGameDataContainerInstance();
        resetTestToggles();
        setTestTogglesWithGamedatacontainer();
        resetVersionToggles();
        initThresholdsEditor();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void getGameDataContainerInstance()
    {
        try
        {
            Gamedatacontainer = GameObject.Find("Donotdestroy").GetComponentInChildren<MainGameDataContainer>();
            if (Gamedatacontainer != null)
            {

            }
        }
        catch (Exception ex)
        {
            //Debug.LogError("MainGameDataContainer was not found.");

        }
    }

    private void resetTestToggles()
    {
        if (testToggles != null && testToggles.Count > 0)
        {
            foreach (Toggle toggle in testToggles)
            {
                toggle.isOn = false;
            }

        }
    }

    private void resetVersionToggles()
    {
        if (versionToggles != null && versionToggles.Count > 0)
        {
            foreach (Toggle toggle in versionToggles)
            {
                toggle.isOn = false;
            }

        }
    }

    private void resetTestsArraryInGameDataContainer()
    {
        if (Gamedatacontainer != null)
        {
            Gamedatacontainer.tests.Clear();
        }

    }

    private void setTestTogglesWithGamedatacontainer()
    {
        if (Gamedatacontainer != null)
        {
            foreach (Test test in Gamedatacontainer.tests)
            {
                switch (test)
                {
                    case Test.BALLOON_TEST_SHORT:
                        testToggles[0].isOn = true;
                        break;
                    case Test.BALLOON_TEST_MIDDLE:
                        testToggles[1].isOn = true;
                        break;
                    case Test.BALLOON_TEST_LONG:
                        testToggles[2].isOn = true;
                        break;
                    case Test.BALLOON_TEST_EXTRA:
                        testToggles[3].isOn = true;
                        break;

                    case Test.APPLE_TEST_SHORT:
                        testToggles[4].isOn = true;
                        break;
                    case Test.APPLE_TEST_MIDDLE:
                        testToggles[5].isOn = true;
                        break;
                    case Test.APPLE_TEST_LONG:
                        testToggles[6].isOn = true;
                        break;
                    case Test.APPLE_TEST_EXTRA:
                        testToggles[7].isOn = true;
                        break;

                    case Test.COLOR_TEST_SHORT:
                        testToggles[8].isOn = true;
                        break;
                    case Test.COLOR_TEST_MIDDLE:
                        testToggles[9].isOn = true;
                        break;
                    case Test.COLOR_TEST_LONG:
                        testToggles[10].isOn = true;
                        break;
                    case Test.COLOR_TEST_EXTRA:
                        testToggles[11].isOn = true;
                        break;
                }
            }


        }
    }

    private void setVersionTogglesWithGamedatacontainer()
    {
        if (Gamedatacontainer != null)
        {
            if (Gamedatacontainer.tests.Contains(Test.BALLOON_TEST_SHORT) && Gamedatacontainer.tests.Contains(Test.APPLE_TEST_SHORT) && Gamedatacontainer.tests.Contains(Test.COLOR_TEST_SHORT))
            {
                versionToggles[0].isOn = true;
            }
            else
            {
                versionToggles[0].isOn = false;
            }

            if (Gamedatacontainer.tests.Contains(Test.BALLOON_TEST_MIDDLE) && Gamedatacontainer.tests.Contains(Test.APPLE_TEST_MIDDLE) && Gamedatacontainer.tests.Contains(Test.COLOR_TEST_MIDDLE))
            {
                versionToggles[1].isOn = true;
            }
            else
            {
                versionToggles[1].isOn = false;
            }

            if (Gamedatacontainer.tests.Contains(Test.BALLOON_TEST_LONG) && Gamedatacontainer.tests.Contains(Test.APPLE_TEST_LONG) && Gamedatacontainer.tests.Contains(Test.COLOR_TEST_LONG))
            {
                versionToggles[2].isOn = true;
            }
            else
            {
                versionToggles[2].isOn = false;
            }

            if (Gamedatacontainer.tests.Contains(Test.BALLOON_TEST_EXTRA) && Gamedatacontainer.tests.Contains(Test.APPLE_TEST_EXTRA) && Gamedatacontainer.tests.Contains(Test.COLOR_TEST_EXTRA))
            {
                versionToggles[3].isOn = true;
            }
            else
            {
                versionToggles[3].isOn = false;
            }
        }

    }


    public void finishSettingButtonEventer()
    {
        testsManagerPanel.SetActive(false);

        if (Gamedatacontainer != null)
        {
            Gamedatacontainer.tests.Clear();

            if (testToggles != null && testToggles.Count > 0)
            {
                foreach (Toggle toggle in testToggles)
                {
                    if (toggle.isOn)
                    {
                        switch (testToggles.IndexOf(toggle))
                        {
                            case 0:
                                Gamedatacontainer.tests.Add(Test.BALLOON_TEST_SHORT);
                                //Debug.Log("add a new test: " + "BALLOON_TEST_SHORT");
                                break;
                            case 1:
                                Gamedatacontainer.tests.Add(Test.BALLOON_TEST_MIDDLE);
                                //Debug.Log("add a new test: " + "BALLOON_TEST_MIDDLE");
                                break;
                            case 2:
                                Gamedatacontainer.tests.Add(Test.BALLOON_TEST_LONG);
                                //Debug.Log("add a new test: " + "BALLOON_TEST_LONG");
                                break;
                            case 3:
                                Gamedatacontainer.tests.Add(Test.BALLOON_TEST_EXTRA);
                                //Debug.Log("add a new test: " + "BALLOON_TEST_EXTRA");
                                break;

                            case 4:
                                Gamedatacontainer.tests.Add(Test.APPLE_TEST_SHORT);
                                //Debug.Log("add a new test: " + "APPLE_TEST_SHORT");
                                break;
                            case 5:
                                Gamedatacontainer.tests.Add(Test.APPLE_TEST_MIDDLE);
                                //Debug.Log("add a new test: " + "APPLE_TEST_SHORT");
                                break;
                            case 6:
                                Gamedatacontainer.tests.Add(Test.APPLE_TEST_LONG);
                                //Debug.Log("add a new test: " + "APPLE_TEST_SHORT");
                                break;
                            case 7:
                                Gamedatacontainer.tests.Add(Test.APPLE_TEST_EXTRA);
                                //Debug.Log("add a new test: " + "APPLE_TEST_SHORT");
                                break;


                            case 8:
                                Gamedatacontainer.tests.Add(Test.COLOR_TEST_SHORT);
                                //Debug.Log("add a new test: " + "COLOR_TEST_SHORT");
                                break;
                            case 9:
                                Gamedatacontainer.tests.Add(Test.COLOR_TEST_MIDDLE);
                                //Debug.Log("add a new test: " + "COLOR_TEST_SHORT");
                                break;
                            case 10:
                                Gamedatacontainer.tests.Add(Test.COLOR_TEST_LONG);
                                //Debug.Log("add a new test: " + "COLOR_TEST_SHORT");
                                break;
                            case 11:
                                Gamedatacontainer.tests.Add(Test.COLOR_TEST_EXTRA);
                                //Debug.Log("add a new test: " + "COLOR_TEST_SHORT");
                                break;
                        }
                    }
                }

            }
        }


    }

    public void clearAllButtonEventer()
    {
        resetTestToggles();
        resetTestsArraryInGameDataContainer();

        resetVersionToggles();

    }

    public void openTestsManagerButtonEventer()
    {
        if (testsManagerPanel != null)
        {
            testsManagerPanel.SetActive(true);
            setTestTogglesWithGamedatacontainer();

            resetVersionToggles();
            setVersionTogglesWithGamedatacontainer();
        }
    }

    public void closeTestManagerButtonEventer()
    {
        if (testsManagerPanel != null)
        {
            testsManagerPanel.SetActive(false);
        }
    }

    public void chooseVersionToggle(int toggleNum)
    {

        switch (toggleNum)
        {
            case 1://add all short version tests
                if (versionToggles[0].isOn)
                {
                    if (testToggles != null)
                    {
                        testToggles[0].isOn = true;
                        testToggles[4].isOn = true;
                        testToggles[8].isOn = true;
                    }
                }
                else
                {
                    if (testToggles != null)
                    {
                        testToggles[0].isOn = false;
                        testToggles[4].isOn = false;
                        testToggles[8].isOn = false;
                    }
                }


                break;
            case 2://add all middle version tests
                if (versionToggles[1].isOn)
                {
                    if (testToggles != null)
                    {
                        testToggles[1].isOn = true;
                        testToggles[5].isOn = true;
                        testToggles[9].isOn = true;
                    }
                }
                else
                {
                    if (testToggles != null)
                    {
                        testToggles[1].isOn = false;
                        testToggles[5].isOn = false;
                        testToggles[9].isOn = false;
                    }
                }

                break;
            case 3://add all long version tests
                if (versionToggles[2].isOn)
                {
                    if (testToggles != null)
                    {
                        testToggles[2].isOn = true;
                        testToggles[6].isOn = true;
                        testToggles[10].isOn = true;
                    }
                }
                else
                {
                    if (testToggles != null)
                    {
                        testToggles[2].isOn = false;
                        testToggles[6].isOn = false;
                        testToggles[10].isOn = false;
                    }
                }
                break;
            case 4://add all extra version tests
                if (versionToggles[3].isOn)
                {
                    if (testToggles != null)
                    {
                        testToggles[3].isOn = true;
                        testToggles[7].isOn = true;
                        testToggles[11].isOn = true;
                    }
                }
                else
                {
                    if (testToggles != null)
                    {
                        testToggles[3].isOn = false;
                        testToggles[7].isOn = false;
                        testToggles[11].isOn = false;
                    }
                }
                break;
            default:
                break;
        }

    }
}

// partical class for the functions of thresholds editor
public partial class TestsManager : MonoBehaviour
{
    public Slider PressureSmoothingIndexBfsSlider;
    public Slider PressureSmoothingIndexAfsSlider;
    public Slider PressureSmoothingIndexFbsSlider;
    public Text PressureSmoothingIndexBfsText;
    public Text PressureSmoothingIndexAfsText;
    public Text PressureSmoothingIndexFbsText;

    public Slider SensorsCalculationIndexBfsSlider;
    public Slider SensorsCalculationIndexAfsSlider;
    public Slider SensorsCalculationIndexFbsSlider;
    public Text SensorsCalculationIndexBfsText;
    public Text SensorsCalculationIndexAfsText;
    public Text SensorsCalculationIndexFbsText;


    private void initThresholdsEditor()
    {
        if (Gamedatacontainer == null)
        {
            //Debug.LogError("Gamedatacontainer is null when init ThresholdsEditor.");
        }
        else
        {
            PressureSmoothingIndexBfsSlider.value = Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.BALLOON_TEST);
            PressureSmoothingIndexAfsSlider.value = Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.APPLE_TEST);
            PressureSmoothingIndexFbsSlider.value = Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.COLOR_TEST);
            PressureSmoothingIndexBfsText.text = PressureSmoothingIndexBfsSlider.value.ToString();
            PressureSmoothingIndexAfsText.text = PressureSmoothingIndexAfsSlider.value.ToString();
            PressureSmoothingIndexFbsText.text = PressureSmoothingIndexFbsSlider.value.ToString();

            SensorsCalculationIndexBfsSlider.value = Gamedatacontainer.GameData.getSensorsCalculationIndex(Scenes.BALLOON_TEST);
            SensorsCalculationIndexAfsSlider.value = Gamedatacontainer.GameData.getSensorsCalculationIndex(Scenes.APPLE_TEST);
            SensorsCalculationIndexFbsSlider.value = Gamedatacontainer.GameData.getSensorsCalculationIndex(Scenes.COLOR_TEST);
            SensorsCalculationIndexBfsText.text = SensorsCalculationIndexBfsSlider.value.ToString();
            SensorsCalculationIndexAfsText.text = SensorsCalculationIndexAfsSlider.value.ToString();
            SensorsCalculationIndexFbsText.text = SensorsCalculationIndexFbsSlider.value.ToString();
        }
    }

    // event function for sliders
    public void pressureSmoothingIndexSliderEvent(int test)
    {
        switch (test)
        {
            case 1:
                this.PressureSmoothingIndexBfsText.text = ((int)this.PressureSmoothingIndexBfsSlider.value).ToString();
                this.Gamedatacontainer.GameData.setPressureSmoothingIndex(Scenes.BALLOON_TEST, (int)this.PressureSmoothingIndexBfsSlider.value);
                break;
            case 2:
                this.PressureSmoothingIndexAfsText.text = ((int)this.PressureSmoothingIndexAfsSlider.value).ToString();
                this.Gamedatacontainer.GameData.setPressureSmoothingIndex(Scenes.APPLE_TEST, (int)this.PressureSmoothingIndexAfsSlider.value);
                break;
            case 3:
                this.PressureSmoothingIndexFbsText.text = ((int)this.PressureSmoothingIndexFbsSlider.value).ToString();
                this.Gamedatacontainer.GameData.setPressureSmoothingIndex(Scenes.COLOR_TEST, (int)this.PressureSmoothingIndexFbsSlider.value);
                break;
            default:
                //Debug.LogError("Wrong test num during setting the PressureSmoothingIndex!");
                break;
        }
    }

    // event function for sliders
    public void pensorsCalculationIndexSliderEvent(int test)
    {
        switch (test)
        {
            case 1:
                this.SensorsCalculationIndexBfsText.text = ((int)this.SensorsCalculationIndexBfsSlider.value).ToString();
                this.Gamedatacontainer.GameData.setSensorsCalculationIndex(Scenes.BALLOON_TEST, (int)this.SensorsCalculationIndexBfsSlider.value);
                break;
            case 2:
                this.SensorsCalculationIndexAfsText.text = ((int)this.SensorsCalculationIndexAfsSlider.value).ToString();
                this.Gamedatacontainer.GameData.setSensorsCalculationIndex(Scenes.APPLE_TEST, (int)this.SensorsCalculationIndexAfsSlider.value);
                break;
            case 3:
                this.SensorsCalculationIndexFbsText.text = ((int)this.SensorsCalculationIndexFbsSlider.value).ToString();
                this.Gamedatacontainer.GameData.setSensorsCalculationIndex(Scenes.COLOR_TEST, (int)this.SensorsCalculationIndexFbsSlider.value);
                break;
            default:
                //Debug.LogError("Wrong test num during setting the SensorsCalculationIndex!");
                break;
        }
    }
}