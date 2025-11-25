using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HomemenuEventer : HomemenuApplicationElement, IMyDialogCallback
{
    public const int INVALID_PROBAND_DATA_DIALOG = 0;
    public const int PROBAND_DATA_NOT_FOUND = 1;
    public const int NO_INTERNET_DIALOG = 2;
    public const int NOT_ABLE_TO_CREATE_NEW_PROBAND_BY_SERVER = 3;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void OnLogoutButtonClicked()
    {
        HomemenuApp.View.EnablePanel(HomemenuView.LOGIN_IN_PANEL);
    }

    public void OnAnoymButtonClicked()
    {
        HomemenuApp.View.EnableAnoymOptionInFristPanel();
    }

    public void OnProbandLogginButtonClicked()
    {
        HomemenuApp.View.EnableLogginOptionInFristPanel();
    }

    public void OnProbandRegisterButtonClicked()
    {
        HomemenuApp.View.EnableRegisterOptionInFristPanel();
    }

    public void OnUseOldCalibrationDataButtonClicked()
    {
        MainApp.MyMenuManager.NextScene = Scenes.GAIT;
        MainApp.MyMenuManager.OnLoadNextSceneButtonClicked();
        //MyGUI.instance.loadTest(MyGUI.GAIT_ANALYSIS_SCENE);
    }

    public void OnStartNewCalibrationDataButtonClicked()
    {
        MainApp.MyMenuManager.NextScene = Scenes.CALIBRATION;
        MainApp.MyMenuManager.OnLoadNextSceneButtonClicked();
        //MyGUI.instance.loadTest(MyGUI.CALIBRATION_SCENE);
    }

    public void OnEnableGaitAnalysisToggleClicked()
    {
        HomemenuApp.View.SetUpGaitAnalysisPanels();
    }













    //---------------------------- Delete codes below --------------------- //

    /**** Events in the InformationCollectionPanel **

    public void OnProbandIdInputtedButtonClicked()
    {
        this.HomemenuApp.Controller.LoadProbandDataFromServer();



        //// go to the next step to confirm the proband info
        //this.HomemenuApp.Model.SetNextStepNum();
        //this.HomemenuApp.View.SetHomemenuStep();





        //if ( ! this.HomemenuApp.View.SearchForProbandData())
        //{
        //    //show dialog to notice user
        //    this.HomemenuApp.Dialog.ShowDialog(PROBAND_DATA_NOT_FOUND, "Fehleingabe",
        //        "Die Probandendaten mit der angegebenen ID sind auf dem Server nicht verfügbar.", "Ok", "", this);
        //};
    }

    public void OnCreatNewProbandIdButtonClicked()
    {
        // go to the next step to create a new proband
        this.HomemenuApp.Model.SetNextStepNum();
        this.HomemenuApp.View.SetHomemenuStep();
        this.HomemenuApp.View.PrepareToCreateNewProband();
    }

    public void OnRequestProbandIdButtonClicked()
    {
        //check the validation of the input data
        if (this.HomemenuApp.View.IsProbandDataValid())
        {
            this.HomemenuApp.View.SaveViewInputToModel();
            //after the input is saved to the Game.PlayerData, connect to Server to get a new id
            this.HomemenuApp.Controller.CreateNewProbandOnServer();
        }
        else
        {
            //show dialog to notice user
            this.HomemenuApp.Dialog.ShowDialog(INVALID_PROBAND_DATA_DIALOG, "Fehleingabe",
                "Ihre Angaben sind unvollständig, bitte stellen Sie sicher, dass alle Felder korrekt ausgefüllt sind. Vielen Dank", "Ok", "", this);
        }
    }

    public void OnProbandIdEndEdit()
    {
        // search for proband data based on inputed
    }

    *** Events in the CheckProbandPanel **
    

    **** Events of navigation buttons ***

    public void OnLastStepButtonClicked()
    {
        this.HomemenuApp.Model.SetLastStepNum();
        this.HomemenuApp.View.SetHomemenuStep();
    }

    public void OnNextStepButtonClicked()
    {
        if (this.HomemenuApp.Model.HomemenuStep == 2)
        {
            this.HomemenuApp.Model.SetNextStepNum();
            this.HomemenuApp.View.SetHomemenuStep();
            this.HomemenuApp.View.ShowProbandInfo();
        }
        else
        {
            this.HomemenuApp.Model.SetNextStepNum();
            this.HomemenuApp.View.SetHomemenuStep();
        }
    }
    */
    public void OnDialogPositiveButtonClicked()
    {
        throw new System.NotImplementedException();
    }

    public void OnDialogNegativeButtonClicked()
    {
        throw new System.NotImplementedException();
    }

    public void OnDialogPositiveButtonClicked(int dialogId)
    {
        switch (dialogId)
        {
            case INVALID_PROBAND_DATA_DIALOG:
                Debug.Log("INVALID_PROBAND_DATA_DIALOG OnDialogPositiveButtonClicked");
                break;
            case NO_INTERNET_DIALOG:
                Debug.Log("NO_INTERNET_DIALOG OnDialogPositiveButtonClicked");
                // set as offline modus          
                HomemenuApp.Controller.EnableOfflineModus();
                break;
            default:break;
        }

    }

    public void OnDialogNegativeButtonClicked(int dialogId)
    {
        switch (dialogId)
        {
            case INVALID_PROBAND_DATA_DIALOG:
                Debug.Log("INVALID_PROBAND_DATA_DIALOG OnDialogNegativeButtonClicked");
                break;
            case NO_INTERNET_DIALOG:
                Debug.Log("NO_INTERNET_DIALOG OnDialogNegativeButtonClicked");
                break;
            default: break;
        }
    }

}
