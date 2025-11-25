using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GaitEventer : GaitAppElement, IMyDialogCallback
{
    // Start is called before the first frame update
    void Start()
    {
        //this.MainApp = GameObject.FindObjectOfType<MainApplication>();
        //this.GaitMainApp = GameObject.FindObjectOfType<GaitApp>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //public void OnAnalyseStartButtonClicked()
    //{
    //    this.GaitMainApp.View.ChangeRecordControllButtonText(this.GaitMainApp.Model.UpdateGaitAnalysisStatus());
    //    this.GaitMainApp.View.ChangeRobotWalkingStatus();
    //}

    public void OnNextTestButtonClicked()
    {
        this.MainApp.MyPressuresManager.StopPressureCollection();

        if ( this.GaitMainApp.Controller.ActiveRouteController != null )
        {
            if ( this.GaitMainApp.Controller.ActiveRouteController.DataSaved == false )
            {
                this.GaitMainApp.Dialog.ShowDialog(DialogRes.SAVE_DATA_BEFORE_LEAVE_DIALOG,
                    DialogRes.SAVE_DATA_BEFORE_LEAVE_DIALOG_HEADLINE,
                    DialogRes.SAVE_DATA_BEFORE_LEAVE_DIALOG_MESSAGE,
                    DialogRes.SAVE_DATA_BEFORE_LEAVE_DIALOG_POSITIVE_BUTTON,
                    DialogRes.SAVE_DATA_BEFORE_LEAVE_DIALOG_NEGATIVE_BUTTON,
                    this);
            } else
            {
                MainApp.MyMenuManager.OnLoadNextSceneButtonClicked();
                //MyGUI.instance.loadTest(MyGUI.REACTION_TEST_SCENE);
            }
        }
    }

    //public void OnSaveDateButtonClicked()
    //{
    ////    this.GaitMainApp.View.RobotWalks = false;
    ////    this.GaitMainApp.Model.SaveSensorDataToFile();

    ////    this.GaitMainApp.View.RecordControllButton.GetComponentInChildren<Image>().sprite = this.GaitMainApp.View.StartButtonSprite;
    //}

    //public void OnPhaseMarkingToggleSelected(int number)
    //{
    //    this.GaitMainApp.View.ChangePhaseToggle(number);
    //    this.GaitMainApp.Model.ScenePhaseNumber = number;

    //    this.MainApp.My_Data_Receiver.showToastByPlugin("Die Markierung " + number + " wurde hinzugefügt.", 1);
    //}


    ///**
    // * a method that show the route panel depending on the selected toggles in the "select route view"
    // */
    //public void OnRouteToggleSelected(bool on)
    //{
    //    if ( on)
    //    {
    //    }

    //    Debug.Log("OnRouteToggleSelected  " + on);


    //    //this.GaitMainApp.View.ChangeShowedRoute(index);
    //    //Debug.Log(" OnRouteToggleSelected " + index);
    //}

    public void OnRouteSelectionFinishedButtonClicked()
    {
        this.GaitMainApp.View.RemoveEventsToToggles();
        this.GaitMainApp.View.SetRouteSelectionPanel(false);
        this.GaitMainApp.Controller.ActiveRouteController.SetRightButtonPanel(true);
        this.GaitMainApp.Controller.ActiveRouteController.SetRouteAnimation(this.GaitMainApp.Model.ScenePhaseNumber);
        this.GaitMainApp.Controller.ActiveRouteController.SetRoutePhaseTimeCost(this.GaitMainApp.Model.ScenePhaseNumber);
        this.GaitMainApp.Controller.ActiveRouteController.DisableAllPhaseMarkingToggles();
    }

    public void OnDialogPositiveButtonClicked(int dialogId)
    {
        if (dialogId == DialogRes.SAVE_DATA_BEFORE_LEAVE_DIALOG)
        {
            this.GaitMainApp.Model.SaveSensorDataToFile();
            MyGUI.instance.loadTest(MyGUI.REACTION_TEST_SCENE);
        }
    }

    public void OnDialogNegativeButtonClicked(int dialogId)
    {
        if (dialogId == DialogRes.SAVE_DATA_BEFORE_LEAVE_DIALOG)
        {
            MyGUI.instance.loadTest(MyGUI.REACTION_TEST_SCENE);
        }
    }
}
