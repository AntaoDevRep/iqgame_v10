using System;
using System.Collections.Generic;
using UnityEngine;

public partial class HomeMenuController : HomemenuApplicationElement
{
    public List<GameObject> Homemenu_Panellist = new List<GameObject>();

    public int Homemenu_PanelNum = PublicConstance.Int_Null;
    
    // Use this for initialization
    void Start()
    {
        Homemenu_Init();
        checkInternet();
    }

    // Update is called once per frame
    void Update()
    {
        //PanelNavigation(Homemenu_PanelNum);
        //Homemenu_MainFun();
        HomemenuApp.ViewPresenter.HomeMenuViewPresenterUpdate();
    }

    private void PanelNavigation(int panelnum)
    {
        for (int i = 0; i < Homemenu_Panellist.Count; i++)
        {
            if (i == panelnum)
            {
                Homemenu_Panellist[i].SetActive(true);
            }
            else
            {
                Homemenu_Panellist[i].SetActive(false);
            }
        }

    }

    public void Homemenu_ButtonNavigation(string sButton)
    {
        switch (sButton)
        {
            //home panel
            case PublicConstance.FSbutton_HomePanel:
                Homemenu_PanelNum = 1;
                break;
            case PublicConstance.BFbutton_HomePanel:
                Homemenu_PanelNum = 2;
                break;
            case PublicConstance.OFbutton_HomePanel:
                Homemenu_PanelNum = 3;
                break;
            case PublicConstance.Setbutton_HomePanel:
                Homemenu_PanelNum = 4;
                break;
            case PublicConstance.Quitbutton_HomePanel:
                Application.Quit();
                break;
            //farbspiel panel
            case PublicConstance.Tutbutton_FSPanel:
                MyGUI.instance.GameMenuSelectionInput(PublicConstance.FStutScene);
                break;
            case PublicConstance.Anfbutton_FSPanel:
                MyGUI.instance.GameMenuSelectionInput(PublicConstance.FSanfScene);
                break;
            case PublicConstance.Forbutton_FSPanel:
                MyGUI.instance.GameMenuSelectionInput(PublicConstance.FSforScene);
                break;
            case PublicConstance.Expbutton_FSPanel:
                MyGUI.instance.GameMenuSelectionInput(PublicConstance.FSexpScene);
                break;

            //farbspiel panel
            case PublicConstance.Tutbutton_BFPanel:
                MyGUI.instance.GameMenuSelectionInput(PublicConstance.BFtutScene);
                break;
            case PublicConstance.Anfbutton_BFPanel:
                MyGUI.instance.GameMenuSelectionInput(PublicConstance.BFanfScene);
                break;
            case PublicConstance.Forbutton_BFPanel:
                MyGUI.instance.GameMenuSelectionInput(PublicConstance.BFforScene);
                break;
            case PublicConstance.Expbutton_BFPanel:
                MyGUI.instance.GameMenuSelectionInput(PublicConstance.BFexpScene);
                break;

            //farbspiel panel
            case PublicConstance.Tutbutton_OFPanel:
                MyGUI.instance.GameMenuSelectionInput(PublicConstance.OFtutScene);
                break;
            case PublicConstance.Anfbutton_OFPanel:
                MyGUI.instance.GameMenuSelectionInput(PublicConstance.OFanfScene);
                break;
            case PublicConstance.Forbutton_OFPanel:
                MyGUI.instance.GameMenuSelectionInput(PublicConstance.OFforScene);
                break;
            case PublicConstance.Expbutton_OFPanel:
                MyGUI.instance.GameMenuSelectionInput(PublicConstance.OFexpScene);
                break;

            //farbspiel panel
            case PublicConstance.Conbutton_SetPanel:
                break;
            case PublicConstance.Soubutton_SetPanel:
                break;
            case PublicConstance.Verbutton_SetPanel:
                break;
            case PublicConstance.Konbutton_SetPanel:
                break;
            //back to home panel
            case PublicConstance.Backbutton_panels:
                Homemenu_PanelNum = 0;
                break;
        }


    }

}

/// <summary>
/// Partial class especially for the initialization 
/// </summary>
public partial class HomeMenuController : HomemenuApplicationElement
{
    private bool Homemenu_Init()
    {
        this.HomemenuApp.View.DisableAllMenuSteps();
        this.HomemenuApp.View.SetHomemenuStep();


        //if (Dontdestroy.instance.Return_Scene == MyGUI.APPLE_TEST || Dontdestroy.instance.Return_Scene == MyGUI.BALLOON_TEST || Dontdestroy.instance.Return_Scene == MyGUI.PRESSURE_LEVEL_TEST)
        //{
        //    HomemenuApp.Model.HomemenuStep = 2;
        //}
        //else
        //{
        //    HomemenuApp.Model.HomemenuStep = 0;
        //}
        //HomemenuApp.ViewPresenter.HomeMenu_Panels_Init();



        return true;
    }


    private void checkInternet()
    {
        if (this.HomemenuApp.WebRequestManager == null)
        {
            Debug.LogError("webRequestManager is null...");
            return;
        }
        this.HomemenuApp.WebRequestManager.SetWebRequestCallback(this);
        this.HomemenuApp.WebRequestManager.CheckIfServerIsReachable();
    }


}

/// <summary>
/// Partial class especially for communication with IQ-Trial server 
/// </summary>
public partial class HomeMenuController : HomemenuApplicationElement, IWebRequestCallback
{
    public void OnRequestFinished(WebRequestType requestType, long responseCode, string error, string downloadText)
    {
        if ( requestType == WebRequestType.CREATE_NEW_PROBAND )
        {
            onCreateNewProbandOnServerFinished(responseCode, error, downloadText);
        } else if (requestType == WebRequestType.GET_PROBAND_DATA)
        {
            onLoadProbandDataFromServerFinished(responseCode, error, downloadText);
        }
    }

    public void OnServerReachable()
    {
        this.HomemenuApp.Model.ServerReachable = true;
    }

    public void OnServerUnreachable(long responseCode, string error)
    {
        this.HomemenuApp.Model.ServerReachable = false;
        this.HomemenuApp.Dialog.ShowDialog(
            HomemenuEventer.NO_INTERNET_DIALOG,
            DialogRes.NO_INTERNET_DIALOG_HEADLINE,
            DialogRes.NO_INTERNET_DIALOG_MESSAGE,
            DialogRes.NO_INTERNET_DIALOG_POSITIVE_BUTTON,
            DialogRes.NO_INTERNET_DIALOG_NEGATIVE_BUTTON,
            this.HomemenuApp.Eventer);
    }

    private void onCreateNewProbandOnServerFinished(long responseCode, string error, string downloadText)
    {
        if (responseCode == Const.SUCCESS || responseCode == Const.SUCCESS_CREATE)
        {
            Debug.Log("succeed to create a new proband with id: " + downloadText);

            JSONObject jSONObject = new JSONObject(downloadText);

            if (jSONObject != null)
            {
                string idStr = "";
                if (jSONObject.HasField("id"))
                {
                    idStr = jSONObject.GetField("id").str;
                }

                Debug.Log("id: -> " + idStr);

                if (this.HomemenuApp.Model.Gamedatacontainer != null)
                {
                    this.HomemenuApp.Model.Gamedatacontainer.Userdata.ProbandId = idStr;
                    this.HomemenuApp.View.SetNewProbandId(idStr);
                }

            }
            //TODO show this id on the view...
            //If this ID is not ok, it should be able to change as well...
        }
        else
        {
            Debug.Log("failed to create a new proband with id: " + downloadText);
            this.HomemenuApp.Dialog.ShowDialog(HomemenuEventer.NOT_ABLE_TO_CREATE_NEW_PROBAND_BY_SERVER, "Serverfehler", "Es ist nicht möglich, einen neuen Probanden auf dem IQ-Trial-Server anzulegen. Bitte geben Sie eine temporäre ID an.", "OK", "", this.HomemenuApp.Eventer);
            //TODO activate the proband id field to allow the user to input a temporary id 
        }
    }

    private void onLoadProbandDataFromServerFinished(long responseCode, string error, string downloadText)
    {
        if (responseCode == Const.SUCCESS || responseCode == Const.SUCCESS_CREATE)
        {
            Debug.Log("succeed to get proband data by id: " + downloadText);
            try
            {
                JSONObject jSONObject = new JSONObject(downloadText);
                jSONObject = jSONObject.GetField("data");

                if (this.HomemenuApp.Model.Gamedatacontainer != null)
                {
                    if (jSONObject.HasField("id"))
                    {
                        this.HomemenuApp.Model.Gamedatacontainer.Userdata.ProbandId = jSONObject.GetField("id").str;
                    }
                    if (jSONObject.HasField("firstName"))
                    {
                        this.HomemenuApp.Model.Gamedatacontainer.Userdata.GivenName = jSONObject.GetField("firstName").str;
                    }
                    if (jSONObject.HasField("lastName"))
                    {
                        this.HomemenuApp.Model.Gamedatacontainer.Userdata.FamilyName = jSONObject.GetField("lastName").str;
                    }
                    if (jSONObject.HasField("study"))
                    {
                        this.HomemenuApp.Model.Gamedatacontainer.Userdata.Study = jSONObject.GetField("study").str;
                    }
                    if (jSONObject.HasField("tester"))
                    {
                        this.HomemenuApp.Model.Gamedatacontainer.Userdata.TesterId = jSONObject.GetField("tester").str;
                    }

                    //TODO remove this part when adjusting to IQ-Trial server
                    if (jSONObject.HasField("first_name"))
                    {
                        this.HomemenuApp.Model.Gamedatacontainer.Userdata.GivenName = jSONObject.GetField("first_name").str;
                    }
                    if (jSONObject.HasField("last_name"))
                    {
                        this.HomemenuApp.Model.Gamedatacontainer.Userdata.FamilyName = jSONObject.GetField("last_name").str;
                    }
                    if (jSONObject.HasField("email"))
                    {
                        this.HomemenuApp.Model.Gamedatacontainer.Userdata.TesterId = jSONObject.GetField("email").str;
                    }


                }
            }
            catch (Exception e)
            {
                Debug.Log("Unable to parse the web response to a instance of the Game.ServerUserData");
            }

            this.HomemenuApp.View.ShowProbandData();
            this.HomemenuApp.Model.SetNextStepNum();
            this.HomemenuApp.View.SetHomemenuStep();
        }
        else
        {
            Debug.Log("failed to load data from server with proband id: " + downloadText);
            //show dialog to notice user
            this.HomemenuApp.Dialog.ShowDialog(HomemenuEventer.PROBAND_DATA_NOT_FOUND, "Fehleingabe",
                "Die Probandendaten mit der angegebenen ID sind auf dem Server nicht verfügbar.", "Ok", "", this.HomemenuApp.Eventer);
        }
    }


    public void EnableOfflineModus()
    {
        HomemenuApp.Model.offlineModusActivated = true;
        HomemenuApp.Model.testerUserId = "tester offline";
        HomemenuApp.Model.IqTrialUserRole = IqTrialUserRole.ADMIN;
        HomemenuApp.Model.studyId = "Gamification offline";
        HomemenuApp.Model.studyName = "Gamification KNEP";
        HomemenuApp.View.EnablePanel(HomemenuView.FIRST_PANEL);
        HomemenuApp.View.EnableOfflinePanels();
    }
}

