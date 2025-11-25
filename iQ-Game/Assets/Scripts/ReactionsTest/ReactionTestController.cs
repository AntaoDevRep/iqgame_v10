using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public partial class ReactionTestController : MainApplication
{
    public GameObject Canvas;
    public GameObject reminderPanel;
    public GameObject testPanel;
    public GameObject finishPanel;
    public GameObject ScoreLine;
    public Text ScoreText;
    public Image signalRect;
    public GameObject rectCover;
    public Image CorrectFlagImage;

    public List<float> whiteDelay = new List<float>();
    private float reminderDelay = 10.6f;
    private float greenDelay = 2.0f;
    private float finishDelay = 5.0f;
    private float waitedTime = 0.0f;
    public ReactionTestSteps step;
    public string testID = "";
    public int testSectionNo = 0;

    private ReactionDataArray reactionDataArray;
    MainGameDataContainer Gamedatacontainer;
    private float averReactionTime;

    private bool showCorrectFlag = false;
    private float correctFlagShowedTime = 0.0f;
    private float correctFlagShowingDuration = 2.0f;

    // Use this for initialization
    void Start()
    {
        //initUI();
        My_Data_Receiver.DataReceiver_Initialization();
        try
        {
            Gamedatacontainer = GameObject.Find("Donotdestroy").GetComponentInChildren<MainGameDataContainer>();
            testID = Gamedatacontainer.Userdata.TestId;
            reactionDataArray = new ReactionDataArray();
        }
        catch (Exception ex)
        {
            testID = "Test_ID";
            //Debug.LogException(ex, this);
        }
        testInit();


    }

    // Update is called once per frame
    void Update()
    {
        //if (step != ReactionTestSteps.FINISH)
        //{
        //    dataUpdate();
        //}
        testUpdate();

    }

    private void testInit()
    {
        testSectionNo++;
        reactionDataArray = new ReactionDataArray(Gamedatacontainer.Userdata.TestId, testSectionNo);
        reminderPanel.SetActive(true);
        testPanel.SetActive(false);
        rectCover.SetActive(true);
        finishPanel.SetActive(false);
        CorrectFlagImage.gameObject.SetActive(false);
        signalRect.color = Color.white;
        step = ReactionTestSteps.RELAX;
        waitedTime = 0.0f;
        averReactionTime = 0.0f;
        showCorrectFlag = false;
        correctFlagShowedTime = 0.0f;
    }


    private void testUpdate()
    {
        if (showCorrectFlag)
        {
            if (correctFlagShowedTime < correctFlagShowingDuration)
            {
                correctFlagShowedTime += Time.deltaTime;
            }
            else
            {
                showCorrectFlag = false;
                correctFlagShowedTime = 0;
                CorrectFlagImage.gameObject.SetActive(false);
            }
        }

        switch (step)
        {
            case ReactionTestSteps.RELAX:
                if (waitedTime < reminderDelay)
                {
                    waitedTime += Time.deltaTime;
                }
                else
                {
                    waitedTime -= reminderDelay;

                    step = ReactionTestSteps.WHITE_1;
                    reminderPanel.SetActive(false);
                    testPanel.SetActive(true);
                    rectCover.SetActive(true);
                    finishPanel.SetActive(false);
                    signalRect.color = Color.white;
                }
                break;
            case ReactionTestSteps.WHITE_1:
                if (waitedTime < whiteDelay[0])
                {
                    waitedTime += Time.deltaTime;
                }
                else
                {
                    waitedTime -= whiteDelay[0];

                    step = ReactionTestSteps.GREEN_1;
                    signalRect.color = Color.green;
                    rectCover.SetActive(false);
                }
                break;
            case ReactionTestSteps.GREEN_1:
                if (waitedTime < greenDelay)
                {
                    waitedTime += Time.deltaTime;
                }
                else
                {
                    waitedTime -= greenDelay;

                    step = ReactionTestSteps.WHITE_2;
                    signalRect.color = Color.white;
                    rectCover.SetActive(true);
                }
                break;
            case ReactionTestSteps.WHITE_2:
                if (waitedTime < whiteDelay[1])
                {
                    waitedTime += Time.deltaTime;
                }
                else
                {
                    waitedTime -= whiteDelay[1];

                    step = ReactionTestSteps.GREEN_2;
                    signalRect.color = Color.green;
                    rectCover.SetActive(false);
                }
                break;
            case ReactionTestSteps.GREEN_2:
                if (waitedTime < greenDelay)
                {
                    waitedTime += Time.deltaTime;
                }
                else
                {
                    waitedTime -= greenDelay;

                    step = ReactionTestSteps.WHITE_3;
                    signalRect.color = Color.white;
                    rectCover.SetActive(true);
                }
                break;
            case ReactionTestSteps.WHITE_3:
                if (waitedTime < whiteDelay[2])
                {
                    waitedTime += Time.deltaTime;
                }
                else
                {
                    waitedTime -= whiteDelay[2];

                    step = ReactionTestSteps.GREEN_3;
                    signalRect.color = Color.green;
                    rectCover.SetActive(false);
                }
                break;
            case ReactionTestSteps.GREEN_3:
                if (waitedTime < greenDelay)
                {
                    waitedTime += Time.deltaTime;
                }
                else
                {
                    waitedTime -= greenDelay;

                    step = ReactionTestSteps.WHITE_4;
                    signalRect.color = Color.white;
                    rectCover.SetActive(true);
                }
                break;
            case ReactionTestSteps.WHITE_4:
                if (waitedTime < whiteDelay[3])
                {
                    waitedTime += Time.deltaTime;
                }
                else
                {
                    waitedTime -= whiteDelay[3];

                    step = ReactionTestSteps.GREEN_4;
                    signalRect.color = Color.green;
                    rectCover.SetActive(false);
                }
                break;
            case ReactionTestSteps.GREEN_4:
                if (waitedTime < greenDelay)
                {
                    waitedTime += Time.deltaTime;
                }
                else
                {
                    waitedTime -= greenDelay;

                    step = ReactionTestSteps.FINISH;
                    signalRect.color = Color.white;
                    //save the test data
                    //saveTestData();
                    reminderPanel.SetActive(false);
                    testPanel.SetActive(false);
                    finishPanel.SetActive(true);
                    rectCover.SetActive(true);
                    averReactionTime = reactionDataArray.calculateReactionTime(testID, testSectionNo);
                    if (averReactionTime == 0.0f)
                    {
                        noReactionDataUI();
                    }
                    else
                    {
                        adjustScoreLineOnBar(averReactionTime);
                    }

                    if (Gamedatacontainer != null)
                    {
                        //addReactionData(reactionDataArray);
                        saveReactionDataToCsv(Gamedatacontainer.Userdata.SavedFolder, reactionDataArray, testSectionNo);
                        saveReactionDataInJsonForm(Gamedatacontainer.Userdata.SavedFolder, testSectionNo);
                        Gamedatacontainer.GameData.setFingerReaction(averReactionTime);
                    }
                }
                break;
            case ReactionTestSteps.FINISH:
                if (waitedTime < finishDelay)
                {
                    waitedTime += Time.deltaTime;
                }
                else
                {
                    //if (Gamedatacontainer != null)
                    //{
                    //    Gamedatacontainer.loadNextTest();
                    //}
                }
                break;
        }
    }

    private void adjustScoreLineOnBar(float averReaTime)
    {
        ScoreLine.GetComponentInChildren<Text>().text = averReaTime.ToString("0.00"); ;

        Vector3 scoreLinePos = ScoreLine.gameObject.transform.localPosition;
        float x = (averReaTime - 0.0f) / 1.5f * 1500.0f - 770.0f;
        scoreLinePos.x = x;
        ScoreLine.gameObject.transform.localPosition = scoreLinePos;

        ScoreText.text = "Jetzt können Sie Ihr Ergebnis sehen. Falls Sie einen neuen Versuch starten möchten, tippen Sie auf „nochmal versuchen“. Oder Sie beginnen mit dem nächsten Spiel und tippen auf „Weiter“.";
        //ScoreText.text += "Sie erzielte " + averReaTime.ToString("0.00") + " Sek. Sie befinden sich derzeit in den oberen " + ((averReaTime - 0.2f) * 100.0f / 1.5f).ToString("0.0") + " Prozent für diesen Test!";
    }

    private void noReactionDataUI()
    {
        ScoreLine.GetComponentInChildren<Text>().text = "0"; ;
        ScoreText.text = "Während des Tests wurde keine Reaktion festgestellt. Bitte versuchen Sie es erneut!";

    }


    private Sole.SoleData simulateSoleData()
    {
        Sole.SoleData simuSoleData = new Sole.SoleData();

        Sole.SoleSensorData oSensorMTK1Right = new Sole.SoleSensorData("MTK1-Right", 1, 0.0f, 1, 0.0f);
        Sole.SoleSensorData oSensorMTK2Right = new Sole.SoleSensorData("MTK2-Right", 2, 0.0f, 2, 0.0f);
        Sole.SoleSensorData oSensorMTK3Right = new Sole.SoleSensorData("MTK3-Right", 3, 0.0f, 3, 0.0f);
        Sole.SoleSensorData oSensorMTK4Right = new Sole.SoleSensorData("MTK4-Right", 4, 0.0f, 4, 0.0f);
        Sole.SoleSensorData oSensorMTK5Right = new Sole.SoleSensorData("MTK5-Right", 5, 0.0f, 5, 0.0f);
        Sole.SoleSensorData oSensorC1Right = new Sole.SoleSensorData("C1-Right", 9, 0.0f, 6, 0.0f);
        Sole.SoleSensorData oSensorC2Right = new Sole.SoleSensorData("C2-Right", 8, 0.0f, 7, 0.0f);
        Sole.SoleSensorData oSensorC3Right = new Sole.SoleSensorData("C3-Right", 7, 0.0f, 8, 0.0f);
        Sole.SoleSensorData oSensorC4Right = new Sole.SoleSensorData("C4-Right", 6, 0.0f, 9, 0.0f);

        Sole.SoleSensorData oSensorMTK1Left = new Sole.SoleSensorData("MTK1-Left", 1, 0.0f, 1, 0.0f);
        Sole.SoleSensorData oSensorMTK2Left = new Sole.SoleSensorData("MTK2-Left", 2, 0.0f, 2, 0.0f);
        Sole.SoleSensorData oSensorMTK3Left = new Sole.SoleSensorData("MTK3-Left", 3, 0.0f, 3, 0.0f);
        Sole.SoleSensorData oSensorMTK4Left = new Sole.SoleSensorData("MTK4-Left", 4, 0.0f, 4, 0.0f);
        Sole.SoleSensorData oSensorMTK5Left = new Sole.SoleSensorData("MTK5-Left", 5, 0.0f, 5, 0.0f);
        Sole.SoleSensorData oSensorC1Left = new Sole.SoleSensorData("C1-Left", 9, 0.0f, 6, 0.0f);
        Sole.SoleSensorData oSensorC2Left = new Sole.SoleSensorData("C2-Left", 8, 0.0f, 7, 0.0f);
        Sole.SoleSensorData oSensorC3Left = new Sole.SoleSensorData("C3-Left", 7, 0.0f, 8, 0.0f);
        Sole.SoleSensorData oSensorC4Left = new Sole.SoleSensorData("C4-Left", 6, 0.0f, 9, 0.0f);

        if (oSensorC1Left != null
            && oSensorC2Left != null
            && oSensorC3Left != null
            && oSensorC4Left != null
            && oSensorMTK1Left != null
            && oSensorMTK2Left != null
            && oSensorMTK3Left != null
            && oSensorMTK4Left != null
            && oSensorMTK5Left != null
            && oSensorC1Right != null
            && oSensorC2Right != null
            && oSensorC3Right != null
            && oSensorC4Right != null
            && oSensorMTK1Right != null
            && oSensorMTK2Right != null
            && oSensorMTK3Right != null
            && oSensorMTK4Right != null
            && oSensorMTK5Right != null)
        {
            List<Sole.SoleSensorData> listSensor = new List<Sole.SoleSensorData>();

            listSensor.Add(oSensorMTK1Right);
            listSensor.Add(oSensorMTK2Right);
            listSensor.Add(oSensorMTK3Right);
            listSensor.Add(oSensorMTK4Right);
            listSensor.Add(oSensorMTK5Right);

            listSensor.Add(oSensorC1Right);
            listSensor.Add(oSensorC2Right);
            listSensor.Add(oSensorC3Right);
            listSensor.Add(oSensorC4Right);

            listSensor.Add(oSensorMTK1Left);
            listSensor.Add(oSensorMTK2Left);
            listSensor.Add(oSensorMTK3Left);
            listSensor.Add(oSensorMTK4Left);
            listSensor.Add(oSensorMTK5Left);

            listSensor.Add(oSensorC1Left);
            listSensor.Add(oSensorC2Left);
            listSensor.Add(oSensorC3Left);
            listSensor.Add(oSensorC4Left);

            simuSoleData = new Sole.SoleData(listSensor, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, "", "", "", "");
        }
        return simuSoleData;
    }

    public void saveReactionDataToCsv(string testDataFolder, ReactionDataArray dataArray, int testSection)
    {
        if (dataArray.signal1 == 0 && dataArray.signal2 == 0 && dataArray.signal3 == 0 && dataArray.signal4 == 0)
        {
            Debug.LogError("reactionDataArray is null!");
        }
        else
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            int index = 0;
            foreach (System.Reflection.PropertyInfo info in dataArray.GetType().GetProperties())
            {
                sb.Append(info.Name);
                index++;
                if (index < dataArray.GetType().GetProperties().Length)
                {
                    sb.Append(",");
                }
                else if (index == dataArray.GetType().GetProperties().Length)
                {
                    sb.AppendLine();
                }
            }
            index = 0;
            foreach (System.Reflection.PropertyInfo info in dataArray.GetType().GetProperties())
            {
                index++;
                object value = info.GetValue(dataArray, null);
                sb.Append(value);
                if (index < dataArray.GetType().GetProperties().Length)
                {
                    sb.Append(",");
                }
            }

            //then save data to file
            try
            {
                Csv_IO.Save<String>(testDataFolder + Const.REACTIONSFILENAME + testSectionNo + Const.CSVFILE, sb.ToString());
            }
            catch (System.Exception MyreceiverException)
            {
                Debug.Log(MyreceiverException);
            }
        }
    }

    private void saveReactionDataInJsonForm(string testDataFolder, int section)
    {
        this.reactionDataArray.save(testDataFolder, section);
    }
}

/**
 * For the events function in the reaction test.
 * **/
public partial class ReactionTestController : MainApplication
{
    public void buttonsEventHandler(string bt)
    {
        switch (bt)
        {
            case "HOME":
                this.MyMenuManager.OnHomeMenuButtonClicked();
                break;
            case "SKIP":
                if (Canvas != null)
                {
                    AudioSource[] audios = Canvas.gameObject.GetComponentsInChildren<AudioSource>();
                    if (audios.Length > 0)
                    {
                        foreach(AudioSource audio in audios)
                        {
                            audio.Stop();
                        }
                    }
                }

                this.MyMenuManager.OnLoadNextSceneButtonClicked();
                break;
            case "RETRY":
                this.MyMenuManager.OnRestartSceneButtonClicked();
                break;
            case "NEXT":
                this.MyMenuManager.OnLoadNextSceneButtonClicked();
                finishPanel.SetActive(false);
                break;
            default:
                //Debug.LogError("Wrong button key string in Reaction Test");
                break;
        }
    }

    public void clickRectAngleEventHandler()
    {
        //Debug.Log("click on the rectangle...");

        //reactionVector2.Add(new Vector2((int)step, waitedTime));
        reactionDataArray.updateReactionDataArray(testID, testSectionNo, step, waitedTime);
        rectCover.SetActive(true);
        CorrectFlagImage.gameObject.SetActive(true);
        showCorrectFlag = true;
    }
}

public enum ReactionTestSteps
{
    RELAX,
    WHITE_1,
    GREEN_1,
    WHITE_2,
    GREEN_2,
    WHITE_3,
    GREEN_3,
    WHITE_4,
    GREEN_4,
    AVERAGE,
    FINISH
}
