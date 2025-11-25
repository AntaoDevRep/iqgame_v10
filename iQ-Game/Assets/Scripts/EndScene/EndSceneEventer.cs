using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class EndSceneEventer : EndSceneElement
{
    private bool uploadPanelIsActive = false;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void onOpenUploadPanelButtonClicked()
    {
        if (uploadPanelIsActive)
        {
            EndSceneApp.viewPresenter.UploadPanel.SetActive(false);
            EndSceneApp.viewPresenter.OpenUploadPanelButtonTxt.text = "Ergebnis hochladen";
            EndSceneApp.viewPresenter.ScoreLevelPanel.SetActive(true);
            uploadPanelIsActive = false;
        }
        else
        {
            EndSceneApp.viewPresenter.UploadPanel.SetActive(true);
            EndSceneApp.viewPresenter.OpenUploadPanelButtonTxt.text = "Zurück";
            EndSceneApp.viewPresenter.ScoreLevelPanel.SetActive(false);
            uploadPanelIsActive = true;
        }

    }

    public void OnLoadResultsButtonClicked()
    {
        this.EndSceneApp.controller.LoadAndCheckGameResult();
    }


    public void OnUploadResultsButtonClicked()
    {
        this.EndSceneApp.controller.SendResultsToServer();
    }
}
