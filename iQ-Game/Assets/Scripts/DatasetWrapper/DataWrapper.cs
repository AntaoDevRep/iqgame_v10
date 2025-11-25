using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using System.IO;
using System.Text;
using System;

public class DataWrapper : MainapplicationElement
{
    public InputField NewProbandIdInputField;
    public InputField NewTestIdInputField;
    public Text DataFilesText;
    public Text ProbandIDText;
    public Text TestIDText;

    public string path;
    string[] files = { };
    public string currentTestID;
    public string currentProbandID;
    public string currentTesterID;
    MainGameDataContainer Gamedatacontainer;
    Dontdestroy dontdestroy;

    // CSV file names
    string testProtocolCSVFileName = "TesterData.csv";
    string calibrationCSVFileName = "Calibrations.csv";
    string appleGameSettingCSVFileName = "AFS-Sd.csv";
    string appleTaskSummaryCSVFileName = "AFS-Zf.csv";
    string appleFrameRecordCSVFileName = "AFS-Ad.csv";
    string balloonRightGameSettingCSVFileName = "BalloonGameSettingRM.csv";
    string balloonRightTaskSummaryCSVFileName = "BalloonGameTaskSummariesRM.csv";
    string balloonRightFrameRecordCSVFileName = "BalloonGameFrameRecordsRM.csv";
    string balloonLeftGameSettingCSVFileName = "BalloonGameSettingLM.csv";
    string balloonLeftTaskSummaryCSVFileName = "BalloonGameTaskSummariesLM.csv";
    string balloonLeftFrameRecordCSVFileName = "BalloonGameFrameRecordsLM.csv";
    string colorGameSettingCSVFileName = "FBS-Sd.csv";
    string colorTaskSummaryCSVFileName = "FBS-Zf.csv";
    string colorFrameRecordCSVFileName = "FBS-Ad.csv";
    string jumpGameSettingCSVFileName = "JUMP-Sd.csv";
    string jumpTaskSummaryCSVFileName = "JUMP-Zf.csv";
    string jumpFrameRecordCSVFileName = "JUMP-Ad.csv";
    string resultRecordCSVFileName = "Ergebnisurkunde.csv";
    string reaction1CSVFileName = "Reactions1.csv"; //optional
    string reaction2CSVFileName = "Reactions2.csv"; //optional
    string gaitAnalysis1CSVFileName = "GaitAnalysis1.csv"; //optional
    string gaitAnalysis2CSVFileName = "GaitAnalysis2.csv"; //optional

    // JSON text names
    string testProtocolJSONFileName = "TestProtocol.txt";
    string calibrationJSONFileName = "Calibrations.txt";
    string appleGameJSONFileName = "AppleGame.txt";
    string balloonRightGameJSONFileName = "BalloonGameRM.txt";
    string balloonLeftGameJSONFileName = "BalloonGameLM.txt";
    string colorGameJSONFileName = "ColorGame.txt";
    string jumpGameJSONFileName = "JumpGame.txt";
    string resultJSONFileName = "ResultCertificate.txt"; //optional
    string reactionJSONFileName = "Reactions1.txt"; //optional
    string gaitAnalysisJSONFileName = "GaitAnalysis1.txt"; //optional


    // Start is called before the first frame update
    void Start()
    {
        try
        {
            Gamedatacontainer = GameObject.Find("Donotdestroy").GetComponentInChildren<MainGameDataContainer>();
            dontdestroy = GameObject.Find("Donotdestroy").GetComponentInChildren<Dontdestroy>();

            if (dontdestroy != null)
            {
                dontdestroy.LastScene = MyGUI.DATASET_WRAPPER;
            }
            else
            {
                Debug.LogError("Unable to set last sence to DATASET_WRAPPER on Donotdestroy!");
            }

            if (Gamedatacontainer != null)
            {
                currentTesterID = Gamedatacontainer.Userdata.TesterId;
            }
            else
            {
                currentTesterID = "No tester provided";
                Debug.LogError("Gamedatacontainer is null, so unable to find tester ID from Gamedatacontainer!");
            }

        }
        catch (Exception e)
        {
            Debug.Log(e);
        }

        path = reloadLastPath();
    }

    // Update is called once per frame
    void Update()
    {

    }

    /// <summary>
    /// reload the dataset path that was saved last time
    /// </summary>
    /// <returns></returns>
    private string reloadLastPath()
    {
        var path1 = System.IO.Path.Combine(Application.persistentDataPath, Const.USER_DATA_FOLDER);
        string fileName = "/data_wrapper_path.txt";
        string pathSavePath = path1 + fileName;
        return (JsonIO.read(pathSavePath));
    }

    /// <summary>
    /// save/update the dataset path 
    /// </summary>
    /// <param name="path_string"></param>
    private void savePath(string path_string)
    {
        var path1 = System.IO.Path.Combine(Application.persistentDataPath, Const.USER_DATA_FOLDER);
        string fileName = "/data_wrapper_path.txt";
        string pathSavePath = path1 + fileName;
        JsonIO.save(pathSavePath, path_string);
    }

    /// <summary>
    /// open a file explorer to navigate to the game dataset
    /// </summary>
    private void OpenExplorer()
    {
        if (path == null || path == "")
        {
#if UNITY_EDITOR_WIN
            path = EditorUtility.OpenFolderPanel("Select Directory", "", "");
            return;
#elif UNITY_ANDROID
            return;
#endif
        }
        else
        {
#if UNITY_EDITOR_WIN
            path = EditorUtility.OpenFolderPanel("Select Directory", path, "");
            return;
#elif UNITY_ANDROID
            return;
#endif
        }
        savePath(path);

    }

    /// <summary>
    /// event function of button "Load Dataset"
    /// </summary>
    public void OnLoadDatasetButtonClicked()
    {
        DataFilesText.text = "";
        OpenExplorer();
        Debug.Log("Open path: " + path);
        if (path == null || path == "" || !path.Contains("IQGame"))
        {
#if UNITY_EDITOR_WIN
            EditorUtility.DisplayDialog("Invaid Dataset Path", path + " is not a valid data path.", "OK");
            return;
#elif UNITY_ANDROID
            return;
#endif
        }

        // display all files in this dataset
        files = Directory.GetFiles(path);
        StringBuilder filenames = new StringBuilder();
        int index = 1;
        foreach (string file in files)
        {
            filenames.Append(index + ": ");
            filenames.Append(file);
            filenames.AppendLine();
            index++;

            if (file.Contains(testProtocolJSONFileName))
            {
                // get the current directory name (game dataset folder name) from the current path
                string testProtocolStr = JsonIO.read(file);
                TestProtocol testProtocolJson = JsonUtility.FromJson<TestProtocol>(testProtocolStr);
                currentTestID = testProtocolJson.testId;
                currentProbandID = testProtocolJson.playerId;
                ProbandIDText.text = currentProbandID;
                TestIDText.text = currentTestID;

                string testerID = testProtocolJson.tester;
                if (testerID == "-offline")
                {
                    testProtocolJson.tester = currentTesterID; //  "62554ff41f2d016af909059f";
                    updateTesterInTXT(file, currentTesterID, path);
                    filenames.Append("** Warning: change testerID from " + testerID + " to " + currentTesterID);
                    filenames.AppendLine();
                }

            }
        }
        DataFilesText.text = filenames.ToString();
    }

    /// <summary>
    /// Event function of the button "Change Proband-ID"
    /// </summary>
    public void OnChangeProbandIDButtonClicked()
    {
        string newProbandId = NewProbandIdInputField.text;
        if (newProbandId == null || newProbandId == "" || !newProbandId.Contains("P"))
        {
#if UNITY_EDITOR_WIN
            EditorUtility.DisplayDialog("Invaid Proband-ID", newProbandId + " is not a valid porband ID. A proband ID should include P and follow with number, e.g. P001.", "OK");
            return;
#elif UNITY_ANDROID
            return;
#endif
        }

        string newDataSetfolder = path + "Edited";
        Debug.Log("Edited dataset will be saved in" + newDataSetfolder);

        string[] csvFiles = Directory.GetFiles(path, "*.csv");
        foreach (string csvFile in csvFiles)
        {
            updateCSV(csvFile, currentProbandID, newProbandId, newDataSetfolder);
        }

        string[] txtFiles = Directory.GetFiles(path, "*.txt");
        foreach (string txtFile in txtFiles)
        {
            updateTXT(txtFile, currentProbandID, newProbandId, newDataSetfolder);
        }
    }

    /// <summary>
    /// Event function of the button "Change Test ID"
    /// </summary>
    public void OnChangeTestIDButtonClicked()
    {
        string newTestId = NewTestIdInputField.text;
        if (newTestId == null || newTestId == "" || !newTestId.Contains("P"))
        {
#if UNITY_EDITOR_WIN
            EditorUtility.DisplayDialog("Invaid Test-ID", newTestId + " is not a valid porband ID. A Test ID should include P and follow with number, e.g. P079D030820T100520.", "OK");
            return;
#elif UNITY_ANDROID
            return;
#endif
        }

        string newDataSetfolder = path + "Edited";
        Debug.Log("Edited dataset will be saved in" + newDataSetfolder);

        string[] csvFiles = Directory.GetFiles(path, "*.csv");
        foreach (string csvFile in csvFiles)
        {
            updateCSV(csvFile, currentTestID, newTestId, newDataSetfolder);
        }

        string[] txtFiles = Directory.GetFiles(path, "*.txt");
        foreach (string txtFile in txtFiles)
        {
            updateTXT(txtFile, currentTestID, newTestId, newDataSetfolder);
        }

    }


    public void OnUploadDatasetButtonClicked()
    {
        try
        {
            Gamedatacontainer = GameObject.Find("Donotdestroy").GetComponentInChildren<MainGameDataContainer>();
            if (Gamedatacontainer != null)
            {
                Gamedatacontainer.Userdata.SavedFolder = this.path + "/";
                Debug.Log("The opened dataset was loaded to Gamedatacontainer:" + Gamedatacontainer.Userdata.SavedFolder);

                //go to end scene
                MainApp.MyMenuManager.StartScene(MyGUI.END_SCENE);
            }
            else
            {
                Debug.LogError("Gamedatacontainer was not found in DatasetWrapper !!! ");
            }
        }
        catch (Exception ex)
        {
            Debug.LogError(ex);
        }
    }


    private void updateCSV(string csvFilePath, string oldId, string newId, string newFolder)
    {
        if (!File.Exists(csvFilePath))
        {
            Debug.LogError(csvFilePath + " does not exist!");
            return;
        }

        string csvFileName = Path.GetFileName(csvFilePath);
        string csvFileNewPath = Path.Combine(newFolder, csvFileName);

        // read CSV file 
        string old = Csv_IO.Read(csvFilePath);
        Debug.Log(old);
        // update
        String newdata = old.Replace(oldId, newId);
        Debug.Log(newdata);
        // save again
        Csv_IO.Save<String>(csvFileNewPath, newdata);
    }

    private void updateTXT(string csvFilePath, string oldId, string newId, string newFolder)
    {
        if (!File.Exists(csvFilePath))
        {
            Debug.LogError(csvFilePath + " does not exist!");
            return;
        }

        string csvFileName = Path.GetFileName(csvFilePath);
        string csvFileNewPath = Path.Combine(newFolder, csvFileName);

        // read CSV file 
        string old = JsonIO.read(csvFilePath);
        Debug.Log(old);
        // update
        String newdata = old.Replace(oldId, newId);
        Debug.Log(newdata);
        // save again
        JsonIO.saveNotAppend(csvFileNewPath, newdata);
    }

    private void updateTesterInTXT(string csvFilePath, string newTesterId, string newFolder)
    {
        if (!File.Exists(csvFilePath))
        {
            Debug.LogError(csvFilePath + " does not exist!");
            return;
        }

        string csvFileName = Path.GetFileName(csvFilePath);
        string csvFileNewPath = Path.Combine(newFolder, csvFileName);

        // read CSV file 
        string old = JsonIO.read(csvFilePath);
        Debug.Log(old);
        // update
        String newdata = old.Replace("-offline", newTesterId);
        Debug.Log(newdata);
        // save again
        JsonIO.saveNotAppend(csvFileNewPath, newdata);
    }

}
