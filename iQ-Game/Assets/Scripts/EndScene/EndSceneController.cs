using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class EndSceneController : EndSceneElement, IWebRequestCallback, IMyDialogCallback
{
    [Header("Game background music controller")]
    public GameBackgroundMusicManager BackgroundMusicManager;

    private const int REPEAT_UPLOAD_ID = 12134;

    private bool resultUploaded = false;

    private ArrayList itemsUploaded = new ArrayList();

    // Start is called before the first frame update
    void Start()
    {
        // recheck the instance of the PressuresManager
        if (!MainApp.PressuresManagerInitialized())
        {
            return;
        }

        EndSceneApp.model.LoadGameData();
    }

    // Update is called once per frame
    void Update()
    {

    }


    public void LoadAndCheckGameResult()
    {
        this.EndSceneApp.viewPresenter.InitResultUploadingToggles();
        this.EndSceneApp.model.loadJson();
        this.EndSceneApp.model.CheckJson();
        this.EndSceneApp.viewPresenter.SetResultUploadingToggles(this.EndSceneApp.model.ValidationDict);
    }

    public void SendResultsToServer()
    {
        if (resultUploaded)
        {
            MainApp.MyDialogManager.ShowDialog(REPEAT_UPLOAD_ID, "Hinweis", "Sie haben bereits den Upload-Knopf gedrückt. Wollen Sie den Upload-Prozess erneut starten?", "Ja", "Nein", this);
            return;
        }

        uploadData();

    }


    private void uploadData()
    {
        this.EndSceneApp.viewPresenter.InitResultUploadingToggles();
        if (this.EndSceneApp.webRequestManager != null)
        {
            this.EndSceneApp.webRequestManager.CheckIfServerIsReachable();
        }
        resultUploaded = true;
    }


    public void OnRequestFinished(WebRequestType requestType, long responseCode, string error, string downloadText)
    {
        Debug.Log("OnRequestFinished: " + requestType.ToString() + (responseCode == 200 ? " succeed (200)! " : " failed! Response code: " + responseCode + " error: " + error + " download: " + downloadText));

        itemsUploaded.Add(requestType);
        uploadNextItem();

        // update the toggle indicator
        this.EndSceneApp.viewPresenter.SetResultUploadingToggleByType(requestType, responseCode == 200, error, downloadText);
    }

    private void uploadNextItem()
    {
        // test protocol was uploaded successfully, now upload other objects
        if (this.EndSceneApp.webRequestManager != null)
        {
            if (this.EndSceneApp.model.ResultDict != null && this.EndSceneApp.model.ResultDict.Count > 0)
            {
                //List<WebRequestType> itemsToUpload = new List<WebRequestType>();
                var enumerator1 = this.EndSceneApp.model.ResultDict.GetEnumerator();
                while (enumerator1.MoveNext())
                {
                    WebRequestType type = this.EndSceneApp.model.GetRequestTypeFromFileName(enumerator1.Current.Key);
                    if (!itemsUploaded.Contains(type))
                    {
                        //foreach(WebRequestType item in itemsUploaded)
                        //{
                        //    Debug.Log(this.gameObject.name + " item " + item + " was uploaded to the iq-Trial server");
                        //}

                        string value = enumerator1.Current.Value;
                        bool isValid = this.EndSceneApp.model.ValidationDict[type];

                        if (isValid)
                        {
                            //Debug.Log(this.gameObject.name + " Upload " + type + " to the iq-Trial server");
                            this.EndSceneApp.webRequestManager.SendRequestToServer(type, UnityWebRequest.kHttpVerbPOST, value);
                        }
                        else
                        {
                            Debug.LogError(type + "is invalid, unable to upload...");
                        }

                        break; // this makes sure that the game items are uploaded one by one in a sequence 
                    }
                }
            }
        }
    }

    public void OnServerReachable()
    {
        if (this.EndSceneApp.webRequestManager != null)
        {
            if (this.EndSceneApp.model.ResultDict != null && this.EndSceneApp.model.ResultDict.Count > 0)
            {
                itemsUploaded = new ArrayList();

                // initially check the test protocol and upload it
                Debug.Log("initially check the test protocol and upload it");
                List<WebRequestType> webRequestTypes = new List<WebRequestType>();
                var enumerator1 = this.EndSceneApp.model.ResultDict.GetEnumerator();
                while (enumerator1.MoveNext())
                {
                    WebRequestType type = this.EndSceneApp.model.GetRequestTypeFromFileName(enumerator1.Current.Key);
                    string value = enumerator1.Current.Value;
                    bool isValid = this.EndSceneApp.model.ValidationDict[type];
                    if (isValid)
                    {
                        if (!webRequestTypes.Contains(type))
                        {
                            webRequestTypes.Add(type);
                        }

                        if (type == WebRequestType.UPLOAD_TEST_PROTOCOL)
                        {
                            this.EndSceneApp.webRequestManager.SendRequestToServer(type, UnityWebRequest.kHttpVerbPOST, value);
                            //print("Start to upload " + type + " to the server...");
                        }

                    }
                    else
                    {
                        Debug.LogError("Test protocol is invalid, unable to upload...");
                    }
                }
                this.EndSceneApp.viewPresenter.InitResultUploadingToggles(webRequestTypes);
            }
        }
    }

    public void OnServerUnreachable(long responseCode, string error)
    {
        Debug.LogError("IQ-Trial server is not reachable. Response code " + responseCode + " Error: " + error);
        EndSceneApp.viewPresenter.FailedConsoleText.text = "IQ-Trial-Server ist nicht erreichbar. Bitte versuchen Sie es später erneut...";
    }

    public void OnDialogPositiveButtonClicked(int dialogId)
    {

        if (dialogId == REPEAT_UPLOAD_ID)
        {
            uploadData();

        }
    }

    public void OnDialogNegativeButtonClicked(int dialogId)
    {
        if (dialogId == REPEAT_UPLOAD_ID)
        {

        }
    }
}
