using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using UnityEngine;

public class EndSceneModel : EndSceneElement
{
    public string folder;
    MainGameDataContainer Gamedatacontainer;
    Dontdestroy dontdestroy;
    public Dictionary<string, string> ResultDict = new Dictionary<string, string>();
    public Dictionary<WebRequestType, bool> ValidationDict = new Dictionary<WebRequestType, bool>();

    public GameResultEvaluator GameResultEvaluator;

    // Start is called before the first frame update
    void Start()
    {
        folder = Application.persistentDataPath;
    }


    public void LoadGameData()
    {
        try
        {
            Gamedatacontainer = GameObject.Find("Donotdestroy").GetComponentInChildren<MainGameDataContainer>();
            dontdestroy = GameObject.Find("Donotdestroy").GetComponentInChildren<Dontdestroy>();

            if (Gamedatacontainer != null)
            {
                Gamedatacontainer.setTestLoaded();

                if (dontdestroy.LastScene == MyGUI.DATASET_WRAPPER)
                {
                    this.folder = Gamedatacontainer.Userdata.SavedFolder;
                    Debug.Log("Last scene is DATASET_WRAPPER, skip to save the result again!");
                } else
                {
                    GameResultEvaluator = new GameResultEvaluator();
                    GameResultEvaluator.calculateScore(
                        Gamedatacontainer.bfsDataLeft,
                        Gamedatacontainer.bfsDataRight,
                        Gamedatacontainer.afsData,
                        Gamedatacontainer.fbsData,
                        Gamedatacontainer.jpsData,
                        Gamedatacontainer.CalibrationDataSet);
                    GameResultEvaluator.saveToXml(Gamedatacontainer.Userdata);

                    Gamedatacontainer.GameData.getGameResultContainer().updateScore(Gamedatacontainer.Userdata, GameResultEvaluator);

                    this.folder = Gamedatacontainer.Userdata.SavedFolder;
                    Debug.Log("JSON file path: " + this.folder);

                    string path = System.IO.Path.Combine(Gamedatacontainer.Userdata.SavedFolder, "Ergebnisurkunde.png");

                    ScreenCapture.CaptureScreenshot(path);
                    //Debug.Log("Ergebnisurkunde.png was saved to " + path);
                    Gamedatacontainer.GameData.getGameResultContainer().save(Gamedatacontainer.Userdata);
                    EndSceneApp.viewPresenter.updateRadarChart(Gamedatacontainer.GameData);
                    EndSceneApp.viewPresenter.SetUpGameScoreLevels();
                }         
            } else
            {
                Debug.LogError("Gamedatacontainer was not found in EndScene !!! ");
            }
        }
        catch (Exception ex)
        {
            Debug.LogError(ex);
        }
    }

    public void loadJson()
    {
        ResultDict = new Dictionary<string, string>();
        if (Directory.Exists(this.folder))
        {
            DirectoryInfo direction = new DirectoryInfo(this.folder);
            FileInfo[] files = direction.GetFiles("*", SearchOption.AllDirectories);
            
            for ( int i = 0; i < files.Length; i++)
            {
                string fileName = files[i].Name;
                if (fileName.EndsWith(Const.TXTFILE))
                {
                    ResultDict.Add(fileName, JsonIO.read(this.folder + fileName));

                    //Debug.Log("found text file: " + files[i].Name);
                    //if (fileName.Contains(Const.TESTPROTOCOLFILENAME))
                    //{
                    //    ResultDict.Add(WebRequestType.UPLOAD_TEST_PROTOCOL, JsonIO.read(this.folder + fileName));
                    //}
                    //else if(fileName.Contains(Const.CALIBRATIONSFILENAME))
                    //{
                    //    ResultDict.Add(WebRequestType.UPLOAD_CALIBRATION, JsonIO.read(this.folder + fileName));
                    //}
                    //else if (fileName.Contains(Const.GAITANALYSISFILENAME))
                    //{
                    //    ResultDict.Add(WebRequestType.UPLOAD_GAIT_ANALYSIS, JsonIO.read(this.folder + fileName));
                    //}
                    //else if (fileName.Contains(Const.REACTIONSFILENAME))
                    //{
                    //    ResultDict.Add(WebRequestType.UPLOAD_REACTION, JsonIO.read(this.folder + fileName));
                    //}
                    //else if (fileName.Contains(Const.BALLOONGAMEFILENAME))
                    //{
                    //    ResultDict.Add(WebRequestType.UPLOAD_BALLOON_GAME, JsonIO.read(this.folder + fileName));
                    //}
                    //else if (fileName.Contains(Const.APPLEGAMEFILENAME))
                    //{
                    //    ResultDict.Add(WebRequestType.UPLOAD_APPLE_GAME, JsonIO.read(this.folder + fileName));
                    //}
                    //else if (fileName.Contains(Const.COLORGAMEFILENAME))
                    //{
                    //    ResultDict.Add(WebRequestType.UPLOAD_COLOR_GAME, JsonIO.read(this.folder + fileName));
                    //}
                    //else if (fileName.Contains(Const.JUMPGAMEFILENAME))
                    //{
                    //    ResultDict.Add(WebRequestType.UPLOAD_JUMP_GAME, JsonIO.read(this.folder + fileName));
                    //}
                    //else if (fileName.Contains(Const.RESULTSFILENAME))
                    //{
                    //    ResultDict.Add(WebRequestType.UPLOAD_RESULT_CERTIFICATE, JsonIO.read(this.folder + fileName));
                    //}
                }
            }
        }
    }

    public void CheckJson()
    {
        ValidationDict = new Dictionary<WebRequestType, bool>();
        ValidationDict.Add(WebRequestType.UPLOAD_TEST_PROTOCOL, false);
        ValidationDict.Add(WebRequestType.UPLOAD_CALIBRATION, false);
        ValidationDict.Add(WebRequestType.UPLOAD_GAIT_ANALYSIS, false);
        ValidationDict.Add(WebRequestType.UPLOAD_REACTION, false);
        ValidationDict.Add(WebRequestType.UPLOAD_BALLOON_GAME, false);
        ValidationDict.Add(WebRequestType.UPLOAD_APPLE_GAME, false);
        ValidationDict.Add(WebRequestType.UPLOAD_COLOR_GAME, false);
        ValidationDict.Add(WebRequestType.UPLOAD_JUMP_GAME, false);
        ValidationDict.Add(WebRequestType.UPLOAD_RESULT_CERTIFICATE, false);

        if (ResultDict != null && ResultDict.Count > 0)
        {
            var enumerator = ResultDict.GetEnumerator();
            WebRequestType lastType = WebRequestType.SERVER_CHECK;
            while (enumerator.MoveNext())
            {
                WebRequestType type = GetRequestTypeFromFileName(enumerator.Current.Key) ;
                string value = enumerator.Current.Value;

                if (lastType != type)
                {
                    ValidationDict[type] = ResultValidator.IsDataValid(type, value);
                    lastType = type;
                }
                else
                {
                    ValidationDict[type] = ValidationDict[type] && ResultValidator.IsDataValid(type, value);
                }
            }
        }
    }

    public WebRequestType GetRequestTypeFromFileName(string fileName)
    {
        if (fileName.Contains(Const.TESTPROTOCOLFILENAME))
        {
            return WebRequestType.UPLOAD_TEST_PROTOCOL;
        }
        else if (fileName.Contains(Const.CALIBRATIONSFILENAME))
        {
            return WebRequestType.UPLOAD_CALIBRATION;
        }
        else if (fileName.Contains(Const.GAITANALYSISFILENAME))
        {
            return WebRequestType.UPLOAD_GAIT_ANALYSIS;
        }
        else if (fileName.Contains(Const.REACTIONSFILENAME))
        {
            return WebRequestType.UPLOAD_REACTION;
        }
        else if (fileName.Contains(Const.BALLOONGAMEFILENAME))
        {
            return WebRequestType.UPLOAD_BALLOON_GAME;
        }
        else if (fileName.Contains(Const.APPLEGAMEFILENAME))
        {
            return WebRequestType.UPLOAD_APPLE_GAME;
        }
        else if (fileName.Contains(Const.COLORGAMEFILENAME))
        {
            return WebRequestType.UPLOAD_COLOR_GAME;
        }
        else if (fileName.Contains(Const.JUMPGAMEFILENAME))
        {
            return WebRequestType.UPLOAD_JUMP_GAME;
        }
        else if (fileName.Contains(Const.RESULTSFILENAME))
        {
            return WebRequestType.UPLOAD_RESULT_CERTIFICATE;
        }
        return WebRequestType.SERVER_CHECK;
    }




























}
