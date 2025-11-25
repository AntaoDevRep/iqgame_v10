using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EndSceneViewPresenter : EndSceneElement
{
    [Header("Elements in the score panel")]
    public UnityEngine.UI.Extensions.RadarPolygon RadarChart;
    public Text skillText;
    public Text reactionText;
    public Text sensationText;
    public Text strengthText;
    public Text balanceText;
    public Text enduranceText;

    [Header("Elements in the upload data panel")]
    public GameObject UploadPanel;
    [Header("A list of toggles that indicating the validation of the game results")]
    public List<Toggle> ResultUploadingToggles;

    public Text SucceedConsoleText;
    public Text FailedConsoleText;
    public Text OpenUploadPanelButtonTxt;

    [Header("Texts to show the level of every game performance")]
    public GameObject ScoreLevelPanel;
    public Text BalloonGameLevelText;
    public Text AppleGameLevelText;
    public Text ColorGameLevelText;
    public Text JumpGameLevelText;


    private string sLevel1 = "Experte";
    private string sLevel2 = "Könner";
    private string sLevel3 = "Fortgeschrittener";
    private string sLevel4 = "Anfänger";

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void updateRadarChart(Game.GameData gameData)
    {
        if (RadarChart != null)
        {
            RadarChart.value = gameData.getGameResultContainer().getScoreArray();
            skillText.text = gameData.getGameResultContainer().skill.ToString();
            reactionText.text = gameData.getGameResultContainer().reaction.ToString();
            sensationText.text = gameData.getGameResultContainer().sensation.ToString();
            strengthText.text = gameData.getGameResultContainer().strength.ToString();
            balanceText.text = gameData.getGameResultContainer().balance.ToString();
            enduranceText.text = gameData.getGameResultContainer().endurance.ToString();
        }
    }

    public void InitResultUploadingToggles()
    {
        if (ResultUploadingToggles == null || ResultUploadingToggles.Count != 9)
        {
            Debug.LogError("ResultUploadingToggles is null in EndScene!");
        }
        else
        {
            foreach (Toggle element in ResultUploadingToggles)
            {
                element.isOn = false;
            }
            SucceedConsoleText.text = " Folgende Daten wurden erfolgreich hochgeladen: " + "\r\n" ;
            FailedConsoleText.text = "";
        }
    }

    public void InitResultUploadingToggles(List<WebRequestType> itemsToUpload)
    {
        foreach(WebRequestType type in itemsToUpload)
        {
            switch (type)
            {
                case WebRequestType.UPLOAD_TEST_PROTOCOL:
                    ResultUploadingToggles[0].isOn = true;
                    break;
                case WebRequestType.UPLOAD_CALIBRATION:
                    ResultUploadingToggles[1].isOn = true;
                    break;
                case WebRequestType.UPLOAD_GAIT_ANALYSIS:
                    ResultUploadingToggles[2].isOn = true;
                    break;
                case WebRequestType.UPLOAD_REACTION:
                    ResultUploadingToggles[3].isOn = true;
                    break;
                case WebRequestType.UPLOAD_BALLOON_GAME:
                    ResultUploadingToggles[4].isOn = true;
                    break;
                case WebRequestType.UPLOAD_APPLE_GAME:
                    ResultUploadingToggles[5].isOn = true;
                    break;
                case WebRequestType.UPLOAD_COLOR_GAME:
                    ResultUploadingToggles[6].isOn = true;
                    break;
                case WebRequestType.UPLOAD_JUMP_GAME:
                    ResultUploadingToggles[7].isOn = true;
                    break;
                case WebRequestType.UPLOAD_RESULT_CERTIFICATE:
                    ResultUploadingToggles[8].isOn = true;
                    break;
            }
        }
    }

    public void SetResultUploadingToggles(Dictionary<WebRequestType, bool> validators)
    {
        if (ResultUploadingToggles == null || ResultUploadingToggles.Count != 9)
        {
            Debug.LogError("ResultUploadingToggles is null in EndScene!");
        }
        else
        {
            var enumerator = validators.GetEnumerator();
            string succeedType = "";
            string failedType = "";
            while (enumerator.MoveNext())
            {
                WebRequestType type = enumerator.Current.Key;
                bool value = enumerator.Current.Value;
                switch (type)
                {
                    case WebRequestType.UPLOAD_TEST_PROTOCOL:
                        ResultUploadingToggles[0].isOn = value;
                        if (value)
                        {
                            succeedType += getDataType(0) + "\r\n";
                        } else
                        {
                            failedType += getDataType(0) + "\r\n";
                        }
                        break;

                    case WebRequestType.UPLOAD_CALIBRATION:
                        ResultUploadingToggles[1].isOn = value;
                        if (value)
                        {
                            succeedType += getDataType(1) + "\r\n";
                        }
                        else
                        {
                            failedType += getDataType(1) + "\r\n";
                        }
                        break;

                    case WebRequestType.UPLOAD_GAIT_ANALYSIS:
                        ResultUploadingToggles[2].isOn = value;
                        if (value)
                        {
                            succeedType += getDataType(2) + "\r\n";
                        }
                        else
                        {
                            failedType += getDataType(2) + "\r\n";
                        }
                        break;

                    case WebRequestType.UPLOAD_REACTION:
                        ResultUploadingToggles[3].isOn = value;
                        if (value)
                        {
                            succeedType += getDataType(3) + "\r\n";
                        }
                        else
                        {
                            failedType += getDataType(3) + "\r\n";
                        }
                        break;

                    case WebRequestType.UPLOAD_BALLOON_GAME:
                        ResultUploadingToggles[4].isOn = value;
                        if (value)
                        {
                            succeedType += getDataType(4) + "\r\n";
                        }
                        else
                        {
                            failedType += getDataType(4) + "\r\n";
                        }
                        break;

                    case WebRequestType.UPLOAD_APPLE_GAME:
                        ResultUploadingToggles[5].isOn = value;
                        if (value)
                        {
                            succeedType += getDataType(5) + "\r\n";
                        }
                        else
                        {
                            failedType += getDataType(5) + "\r\n";
                        }
                        break;

                    case WebRequestType.UPLOAD_COLOR_GAME:
                        ResultUploadingToggles[6].isOn = value;
                        if (value)
                        {
                            succeedType += getDataType(6) + "\r\n";
                        }
                        else
                        {
                            failedType += getDataType(6) + "\r\n";
                        }
                        break;

                    case WebRequestType.UPLOAD_JUMP_GAME:
                        ResultUploadingToggles[7].isOn = value;
                        if (value)
                        {
                            succeedType += getDataType(7) + "\r\n";
                        }
                        else
                        {
                            failedType += getDataType(7) + "\r\n";
                        }
                        break;

                    case WebRequestType.UPLOAD_RESULT_CERTIFICATE:
                        ResultUploadingToggles[8].isOn = value;
                        if (value)
                        {
                            succeedType += getDataType(8) + "\r\n";
                        }
                        else
                        {
                            failedType += getDataType(8) + "\r\n";
                        }
                        break;
                }
            }

            SucceedConsoleText.text = "";
            FailedConsoleText.text = "";

            SucceedConsoleText.text = "Folgende Daten wurden erfolgreich geladen: " + "\r\n" + succeedType  + "\r\n";
            FailedConsoleText.text = "Folgende Daten sind für die Übertragung ungültig: " + "\r\n" + failedType  + "\r\n";
        }
    }


    public void SetResultUploadingToggleByType(WebRequestType type, bool success, string error, string message)
    {
        if (ResultUploadingToggles == null || ResultUploadingToggles.Count != 9)
        {
            Debug.LogError("ResultUploadingToggles is null in EndScene!");
        }
        else
        {
            switch (type)
            {
                case WebRequestType.UPLOAD_TEST_PROTOCOL:
                    ResultUploadingToggles[0].isOn = ResultUploadingToggles[0].isOn && success;
                    if (success)
                    {
                        SucceedConsoleText.text += getDataType(0) + "\r\n";
                    } else
                    {
                        FailedConsoleText.text += getDataType(0) + " konnte nicht übertragt werden wegen Fehler: " + error  + "\r\n";
                    }
                    break;

                case WebRequestType.UPLOAD_CALIBRATION:
                    ResultUploadingToggles[1].isOn = ResultUploadingToggles[1].isOn && success;
                    if (success)
                    {
                        SucceedConsoleText.text += getDataType(1) + "\r\n";
                    }
                    else
                    {
                        FailedConsoleText.text += getDataType(1) + " konnte nicht übertragt werden wegen Fehler: " + error  + "\r\n";
                    }
                    break;

                case WebRequestType.UPLOAD_GAIT_ANALYSIS:
                    ResultUploadingToggles[2].isOn = ResultUploadingToggles[2].isOn && success;
                    if (success)
                    {
                        SucceedConsoleText.text += getDataType(2) + "\r\n";
                    }
                    else
                    {
                        FailedConsoleText.text += getDataType(2) + " konnte nicht übertragt werden wegen Fehler: " + error + "\r\n";
                    }
                    break;

                case WebRequestType.UPLOAD_REACTION:
                    ResultUploadingToggles[3].isOn = ResultUploadingToggles[3].isOn && success;
                    if (success)
                    {
                        SucceedConsoleText.text += getDataType(3) + "\r\n";
                    }
                    else
                    {
                        FailedConsoleText.text += getDataType(3) + " konnte nicht übertragt werden wegen Fehler: " + error  + "\r\n";
                    }
                    break;

                case WebRequestType.UPLOAD_BALLOON_GAME:
                    ResultUploadingToggles[4].isOn = ResultUploadingToggles[4].isOn && success;
                    if (success)
                    {
                        SucceedConsoleText.text += getDataType(4) + "\r\n";
                    }
                    else
                    {
                        FailedConsoleText.text += getDataType(4) + " konnte nicht übertragt werden wegen Fehler: " + error  + "\r\n";
                    }
                    break;

                case WebRequestType.UPLOAD_APPLE_GAME:
                    ResultUploadingToggles[5].isOn = ResultUploadingToggles[5].isOn && success;
                    if (success)
                    {
                        SucceedConsoleText.text += getDataType(5) + "\r\n";
                    }
                    else
                    {
                        FailedConsoleText.text += getDataType(5) + " konnte nicht übertragt werden wegen Fehler: " + error + "\r\n";
                    }
                    break;

                case WebRequestType.UPLOAD_COLOR_GAME:
                    ResultUploadingToggles[6].isOn = ResultUploadingToggles[6] && success;
                    if (success)
                    {
                        SucceedConsoleText.text += getDataType(6) + "\r\n";
                    }
                    else
                    {
                        FailedConsoleText.text += getDataType(6) + " konnte nicht übertragt werden wegen Fehler: " + error + "\r\n";
                    }
                    break;

                case WebRequestType.UPLOAD_JUMP_GAME:
                    ResultUploadingToggles[7].isOn = ResultUploadingToggles[7].isOn && success;
                    if (success)
                    {
                        SucceedConsoleText.text += getDataType( 7) + "\r\n";
                    }
                    else
                    {
                        FailedConsoleText.text += getDataType(7) + " konnte nicht übertragt werden wegen Fehler: " + error + "\r\n";
                    }
                    break;

                case WebRequestType.UPLOAD_RESULT_CERTIFICATE:
                    ResultUploadingToggles[8].isOn = ResultUploadingToggles[8].isOn  && success;
                    if (success)
                    {
                        SucceedConsoleText.text += getDataType(8) + "\r\n";
                    }
                    else
                    {
                        FailedConsoleText.text += getDataType(8) + " konnte nicht übertragt werden wegen Fehler: " + error + "\r\n";
                    }
                    break;
            }
        }
    }

    private string getDataType(int validatorNo)
    {
        if (validatorNo == 0)
        {
            return "Testprotokoll";
        } else if (validatorNo == 1)
        {
            return "SensorKalibrierung";
        }
        else if (validatorNo == 2)
        {
            return "Ganganalyse";
        }
        else if (validatorNo == 3)
        {
            return "Reaktionstest";
        }
        else if (validatorNo == 4)
        {
            return "Ballonspiel";
        }
        else if (validatorNo == 5)
        {
            return "Apfelspiel";
        }
        else if (validatorNo == 6)
        {
            return "Belastungsspiel";
        }
        else if (validatorNo == 7)
        {
            return "Sprungspiel";
        }
        else if (validatorNo == 8)
        {
            return "Auswertung (Spieler)";
        }
        else 
        {
            return "";
        }
    }


    public void SetUpGameScoreLevels()
    {
       MainGameDataContainer  Gamedatacontainer = GameObject.Find("Donotdestroy").GetComponentInChildren<MainGameDataContainer>();
        if (Gamedatacontainer != null)
        {
            if (Gamedatacontainer.tTestsScoreData.GetBfsTestsScoreDataList() != null)
            {
                if (Gamedatacontainer.tTestsScoreData.GetBfsTestsScoreDataList().Count > 0 && Gamedatacontainer.tTestsScoreData.GetBfsTestsScoreDataList().Count < 8)
                {
                    BalloonGameLevelText.text = getScoreLevel(Gamedatacontainer.tTestsScoreData.GetBfsTestsScoreDataList()[0].GetScorePercent());
                }

                if (Gamedatacontainer.tTestsScoreData.GetAfsTestsScoreDataList().Count > 0 && Gamedatacontainer.tTestsScoreData.GetAfsTestsScoreDataList().Count < 4)
                {
                    AppleGameLevelText.text = getScoreLevel(Gamedatacontainer.tTestsScoreData.GetAfsTestsScoreDataList()[0].GetScorePercent());
                }

                if (Gamedatacontainer.tTestsScoreData.GetFbsTestsScoreDataList().Count > 0 && Gamedatacontainer.tTestsScoreData.GetFbsTestsScoreDataList().Count < 4)
                {
                    ColorGameLevelText.text = getScoreLevel(Gamedatacontainer.tTestsScoreData.GetFbsTestsScoreDataList()[0].GetScorePercent());
                }

                if (Gamedatacontainer.tTestsScoreData.GetJpsTestsScoreDataList().Count > 0 && Gamedatacontainer.tTestsScoreData.GetJpsTestsScoreDataList().Count < 4)
                {
                    JumpGameLevelText.text = getScoreLevel(Gamedatacontainer.tTestsScoreData.GetJpsTestsScoreDataList()[0].GetScorePercent());
                }
            }
        }



    }

    private string getScoreLevel(float percent)
    {
        if (percent > 0.75f)
        {
            return sLevel1;
        }
        else if (percent > 0.50f)
        {
            return sLevel2;
        }
        else if (percent > 0.25f)
        {
            return sLevel3;
        }
        else
        {
            return sLevel4;
        }
    }
}
