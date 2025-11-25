using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HomemenuUserLoginInManager : HomemenuApplicationElement, IWebRequestCallback, IMyDialogCallback
{
    private const int USER_ACCESS_DATA_IS_EMPTY = 11;
    private const int USER_ACCESS_DATA_IS_INVALID = 12;
    private const int LOGIN_IN_ERROR = 13;

    [Header("GameObjects in the Login In Panel")]
    public Dropdown UserRoleDropDown;
    public InputField UserNameInputField;
    public InputField PasswordInputField;
    public Button LoginInButton;
    public Dropdown SelectedInsoleDropDown;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Init()
    {
        UserNameInputField.text = "";
        PasswordInputField.text = "";
        HomemenuApp.Model.IqTrialUserRole = IqTrialUserRole.TESTER;
        SelectedInsoleDropDown.value = 0; // use thorsis insole as default
    }


    // a sub method that will be called if the web request to login in to the server is finished
    private void onLoginInToServerFinished(long responseCode, string error, string downloadText)
    {
        //bool testPurposeActivited = false;
        //HomemenuApp.View.EnablePanel(HomemenuView.FIRST_PANEL);
        //return;
        if (responseCode == Const.SUCCESS || responseCode == Const.SUCCESS_CREATE)
        {
            Debug.Log("succeed to get proband data by id: " + downloadText);
            try
            {
                JSONObject jSONObject = new JSONObject(downloadText);
                if (jSONObject.HasField("_id"))
                {
                    JSONObject userId = jSONObject.GetField("_id");
                    if (userId != null)
                    {
                        HomemenuApp.Model.testerUserId = userId.str;
                    }
                    else
                    {
                        HomemenuApp.Model.testerUserId = "-";
                    }

                    JSONObject studies = jSONObject.GetField("studies");
                    if (studies.IsArray)
                    {
                        for (int i = 0; i < studies.Count; i++)
                        {
                            JSONObject study = studies.list[i];
                            JSONObject studyId = study.GetField("study");
                            //JSONObject studyName = study.GetField("name");
                            if (studyId.str == "5d515ea10bbd0383db56f603"|| studyId.str == "iq-game")
                            {
                                JSONObject role = study.GetField("role");
                                HomemenuApp.Model.IqTrialUserRole = IqTrialUserRoleManager.GetRoleFromString(role.str);
                                Debug.Log(" the user is registered to study: Gamification KNEP " + role.str);
                                HomemenuApp.View.EnablePanel(HomemenuView.FIRST_PANEL);

                                HomemenuApp.Model.studyId = studyId.str;
                                HomemenuApp.Model.studyName = "Gamification KNEP";
                                break;
                            }
                        }
                    }
                } else
                {
                    Debug.LogError("No user ID was found in returned object...");
                }
            }
            catch (Exception e)
            {
                Debug.Log("Unable to parse the web response to a instance of the Game.ServerUserData");
            }
        }
        else if (responseCode == Const.ILLEGAL_ARGUMENTS_PROVIDED)
        {
            //testPurposeActivited = true;
            this.HomemenuApp.Dialog.ShowDialog(USER_ACCESS_DATA_IS_INVALID, "Fehleingabe", "Ihr Benutzername oder Passwort ist ungültig.", "Ok", "", this);
        }
        else
        {
            //testPurposeActivited = true;
            this.HomemenuApp.Dialog.ShowDialog(LOGIN_IN_ERROR, "Fehleingabe", "Bei der Anmeldung am Server tritt ein Fehler auf.", "Ok", "", this);

            Debug.Log("failed to login in the server: " + downloadText);
            //show dialog to notice user
            //this.HomemenuApp.Dialog.ShowDialog(PROBAND_DATA_NOT_FOUND, "Fehleingabe", "Die Probandendaten mit der angegebenen ID sind auf dem Server nicht verfügbar.", "Ok", "", this);
        }

        //if (testPurposeActivited)
        //{
        //    HomemenuApp.Model.IqTrialUserRole = IqTrialUserRole.ADMIN;
        //    Debug.Log(" the user is supposed to login ");
        //    HomemenuApp.View.EnablePanel(HomemenuView.FIRST_PANEL);
        //    string studyId = "test purpose";
        //    string userId = "test user";
        //    // save the study ID to Game data container
        //    if (HomemenuApp.Model.Gamedatacontainer == null)
        //    {
        //        Debug.LogError("Unable to save the studyID (" + studyId.ToString() + ") of user (" + userId + ") to Gamedatacontainer. because it is null!! ");
        //        HomemenuApp.Model.studyId = studyId;
        //    }
        //    else
        //    {
        //        HomemenuApp.Model.Gamedatacontainer.Userdata.Study = studyId;
        //        HomemenuApp.Model.studyId = studyId;
        //        Debug.Log("The studyID of user (" + userId + ") was saved to Gamedatacontainer. " + studyId);
        //    }

        //}

    }

    public void OnUserLoginInButtonClicked()
    {
        string inputedUserName = UserNameInputField.text;
        string inputedPassword = PasswordInputField.text;

        if ( inputedUserName == null || inputedUserName == "" || inputedPassword == null || inputedPassword == "")
        {
            this.HomemenuApp.Dialog.ShowDialog(USER_ACCESS_DATA_IS_EMPTY, "Fehleingabe", "Bitte geben Sie Ihre gültigen Zugangsdaten an.", "Ok", "", this);
            return;
        }

        this.HomemenuApp.WebRequestManager.SetWebRequestCallback(this);
        this.HomemenuApp.WebRequestManager.LoginInToServer(inputedUserName, inputedPassword);

        //OnSelectedInsoleChanged();

    }


    public void OnSkipUserLoginButtonClicked()
    {
        if (HomemenuApp.Model.offlineModusActivated)
        {
            HomemenuApp.Controller.EnableOfflineModus();
            return;
        }

        this.HomemenuApp.WebRequestManager.SetWebRequestCallback(this);
        this.HomemenuApp.WebRequestManager.LoginInToServer("antao", "Cheng158!@");

        //HomemenuApp.Model.IqTrialUserRole = IqTrialUserRole.ADMIN;
        //HomemenuApp.View.EnablePanel(HomemenuView.FIRST_PANEL);
        Debug.Log("user skipped first page...");

        //OnSelectedInsoleChanged();
    }


    //deprecated since 25.6.2020
    //public void OnSelectedInsoleChanged()
    //{        
    //    if (SelectedInsoleDropDown.value == 0)
    //    {
    //        MainApp.MyPressuresManager.CurrentPressuresInput = PressuresInput.THORSIS_INSOLE1;
    //        Debug.Log("set to use the Thorsis insole ...");
    //    } else if (SelectedInsoleDropDown.value == 1)
    //    {
    //        MainApp.MyPressuresManager.CurrentPressuresInput = PressuresInput.IEE_INSOLE;
    //        Debug.Log("set to use the IEE insole ...");
    //    }
    //}


    public void OnRequestFinished(WebRequestType requestType, long responseCode, string error, string downloadText)
    {
        if (requestType != WebRequestType.USER_LOGIN_IN)
        {
            Debug.LogError("Wrong call back was set to the " + this.name);
        }
        else
        {
            onLoginInToServerFinished(responseCode, error, downloadText);
        }
    }

    public void OnServerReachable()
    {
    }

    public void OnServerUnreachable(long responseCode, string error)
    {
    }

    public void OnDialogPositiveButtonClicked(int dialogId)
    {
        if (dialogId == USER_ACCESS_DATA_IS_EMPTY)
        {
            // write the next step ...
        }
    }

    public void OnDialogNegativeButtonClicked(int dialogId)
    {
        if (dialogId == USER_ACCESS_DATA_IS_EMPTY)
        {
            // write the next step ...
        }
    }
}
