using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GaitRouteController : GaitAppElement, IMyDialogCallback
{
    //[Range(0, 1)]
    //[Header("headline of the parameter")]
    //[Tooltip("show when the mouse moves on the parameter")]
    [Header("Button that starts/stops to record the gait data")]
    public Button StartButton;
    public Button StopButton;
    [Header("List of toggles that marks the position")]
    public List<Toggle> RouteMarkingToggles;
    [Header("Right panel that contains buttons: save, retry and change route")]
    public GameObject RightButtonPanel;
    [Header("Animation Controller")]
    public Animator RouteAnimator;
    [Header("List of time cost texts")]
    public List<Text> PhaseTimeCostTexts;
    public Text CurrentPhaseTimeCostText = null;
    public float PhaseTimeCost = 0.0f;
    private bool stopped = false;
    public bool DataSaved = true;



    // Start is called before the first frame update
    void Start()
    {
        this.MainApp = GameObject.FindObjectOfType<MainApplication>();
        this.GaitMainApp = GameObject.FindObjectOfType<GaitApp>();
        this.RouteAnimator = this.gameObject.GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        UpdatePhaseTimeCost();
    }

    public void SetRightButtonPanel(bool enable)
    {
        if ( RightButtonPanel != null)
        {
            RightButtonPanel.SetActive(enable);
        }
    }

    public void SetRouteAnimation(int step)
    {
        if (this.RouteAnimator != null)
        {
            this.RouteAnimator.SetInteger("Step", step);
        }
    }

    public void SetRoutePhaseTimeCost(int step)
    {
        if (step < 0 || step > PhaseTimeCostTexts.Count)
        {
            Debug.Log("wrong step number ");
            return;
        }
        if (PhaseTimeCostTexts == null || PhaseTimeCostTexts.Count == 0)
        {
            Debug.Log("invalid PhaseTimeCosts list ");
            return;
        }

        foreach(Text cost in PhaseTimeCostTexts)
        {
            cost.gameObject.SetActive(PhaseTimeCostTexts.IndexOf(cost) < step);
        }

        if (step >0 && step <= PhaseTimeCostTexts.Count)
        {
            CurrentPhaseTimeCostText = PhaseTimeCostTexts[step-1];
        }
    }

    public void UpdatePhaseTimeCost()
    {
        if (CurrentPhaseTimeCostText != null)
        {
            PhaseTimeCost += Time.deltaTime;
            CurrentPhaseTimeCostText.text = PhaseTimeCost.ToString("0 Sek.");
        }
    }

    public void DisableAllPhaseMarkingToggles()
    {
        if (RouteMarkingToggles != null && RouteMarkingToggles.Count > 0)
        {
            foreach (Toggle toggle in RouteMarkingToggles)
            {
                if (toggle.isOn)
                {
                    toggle.isOn = false;
                }
                if (toggle.interactable)
                {
                    toggle.interactable = false;
                }
            }
        }
        if (StopButton.interactable)
        {
            StopButton.interactable = false;
        }
    }

    private void ResetRoutePhaseMarkingToggles()
    {
        // reset all phase marking toggles
        if (RouteMarkingToggles != null && RouteMarkingToggles.Count > 0)
        {
            foreach (Toggle toggle in RouteMarkingToggles)
            {
                //toggle.isOn = true;
                toggle.interactable = true;
            }
        }

        StopButton.interactable = true;

    }

    private void ClosePhaseTimeCosts()
    {
        // reset PhaseTimeCost
        this.CurrentPhaseTimeCostText = null;
        this.PhaseTimeCost = 0.0f;

        if (PhaseTimeCostTexts != null && PhaseTimeCostTexts.Count > 0)
        {
            foreach (Text text in PhaseTimeCostTexts)
            {
                text.gameObject.SetActive(false);
            }
        }
    }

    /**********Events********************************************************/

    public void OnChangeRouteButtonClicked()
    {
        this.DisableAllPhaseMarkingToggles();
        this.GaitMainApp.Model.ScenePhaseNumber = 0;
        this.GaitMainApp.View.RobotWalks = false;

        this.GaitMainApp.View.SetRouteSelectionPanel(true);
        this.GaitMainApp.View.AddEventsToToggles();
        this.GaitMainApp.View.SetRouteByNo(this.GaitMainApp.Model.SceneId - 1);
        this.SetRouteAnimation(-1); // set to idle mode
        this.ResetRoutePhaseMarkingToggles();
        this.ClosePhaseTimeCosts();

        //this.GaitMainApp.View.SetActivedRoute(this.GaitMainApp.Model.SceneId - 1);
        this.GaitMainApp.Model.ResetModelBeforeStartOrRetry();
        this.SetRightButtonPanel(false);
    }

    public void OnSaveRecordingButtonClicked()
    {
        this.GaitMainApp.View.RobotWalks = false;
        this.SetRouteAnimation(-1); // set to idle mode
        this.GaitMainApp.Model.SaveSensorDataToFile();
        //if (this.GaitMainApp.Model.SaveSensorDataToFile())
        //{
        //    // show dialog to inform the finish of data saving...
        //    this.GaitMainApp.Dialog.ShowDialog(DialogRes.GAIT_DATA_SAVED_DIALOG,
        //        DialogRes.GAIT_DATA_SAVED_DIALOG_HEADLINE,
        //        DialogRes.GAIT_DATA_SAVED_DIALOG_MESSAGE,
        //        DialogRes.GAIT_DATA_SAVED_DIALOG_POSITIVE_BUTTON,
        //        DialogRes.GAIT_DATA_SAVED_DIALOG_NEGATIVE_BUTTON,
        //        this);
        //}
        //else
        //{
        //    this.GaitMainApp.Dialog.ShowDialog(DialogRes.GAIT_DATA_NOT_SAVED_DIALOG,
        //        DialogRes.GAIT_DATA_NOT_SAVED_DIALOG_HEADLINE,
        //        DialogRes.GAIT_DATA_NOT_SAVED_DIALOG_MESSAGE,
        //        DialogRes.GAIT_DATA_NOT_SAVED_DIALOG_POSITIVE_BUTTON,
        //        DialogRes.GAIT_DATA_NOT_SAVED_DIALOG_NEGATIVE_BUTTON,
        //        this);
        //}
        this.DataSaved = true;
    }

    public void OnRetryRecordingButtonClicked()
    {
        this.GaitMainApp.View.RobotWalks = false;
        this.GaitMainApp.Model.ResetModelBeforeStartOrRetry();
        this.GaitMainApp.Model.ScenePhaseNumber = 0;
        this.SetRouteAnimation(this.GaitMainApp.Model.ScenePhaseNumber); // set to idle mode

        this.DisableAllPhaseMarkingToggles();
        this.ClosePhaseTimeCosts();
        this.stopped = false;
    }

    public void OnRouteStartButtonClicked()
    {
        if (this.stopped)
        {
            //use "retry" button
            Debug.Log("please use retry button to repeat the test...");
            this.GaitMainApp.Dialog.ShowDialog(DialogRes.USE_RETRY_BY_REPEAT_DIALOG,
            DialogRes.USE_RETRY_BY_REPEAT_DIALOG_HEADLINE,
            DialogRes.USE_RETRY_BY_REPEAT_DIALOG_MESSAGE,
            DialogRes.USE_RETRY_BY_REPEAT_DIALOG_POSITIVE_BUTTON,
            DialogRes.USE_RETRY_BY_REPEAT_DIALOG_NEGATIVE_BUTTON,
            this);
            return;
        }

        if (this.GaitMainApp.Model.RobotShouldWalk())
        {
            Debug.Log("is already started...");
        } else
        {
            this.GaitMainApp.Model.ScenePhaseNumber = 1;
            Debug.Log("Marking " + this.GaitMainApp.Model.ScenePhaseNumber + " was added to the analysis...");

            this.GaitMainApp.Model.UpdateGaitAnalysisStatus(true);
            this.GaitMainApp.View.ChangeRobotWalkingStatus();

            this.ResetRoutePhaseMarkingToggles();
            this.SetRouteAnimation(this.GaitMainApp.Model.ScenePhaseNumber);
            this.SetRoutePhaseTimeCost(this.GaitMainApp.Model.ScenePhaseNumber);
            this.DataSaved = false;
        }
    }

    public void OnRouteStopButtonClicked()
    {
        this.GaitMainApp.Model.ScenePhaseNumber = 0;
        this.GaitMainApp.Model.UpdateGaitAnalysisStatus(false);
        this.GaitMainApp.View.ChangeRobotWalkingStatus();
        this.SetRouteAnimation(-1); // set to idle mode

        // reset PhaseTimeCost
        this.CurrentPhaseTimeCostText = null;
        this.PhaseTimeCost = 0.0f;
        this.stopped = true;
    }

    public void OnRouteMarkingToggleSelected(int number)
    {
        if (this.GaitMainApp.Model.RobotShouldWalk())
        {
            if (RouteMarkingToggles != null && RouteMarkingToggles.Count > 0 && number >= 2)
            {
                RouteMarkingToggles[number - 2].interactable = false;
            }
            this.GaitMainApp.Model.ScenePhaseNumber = number;
            this.SetRouteAnimation(number);
            this.PhaseTimeCost = 0.0f;
            this.SetRoutePhaseTimeCost(number);

            //this.MainApp.My_Data_Receiver.showToastByPlugin("Die Markierung " + number + " wurde hinzugefügt.", number);
            Debug.Log("Marking " + this.GaitMainApp.Model.ScenePhaseNumber + " was added to the analysis...");
        } else
        {
            Debug.Log("ignore this event of the marking toggle...");
            // show dialog to let user click on "Start" button firstly...
            //this.GaitMainApp.Dialog.ShowDialog(DialogRes.CLICK_START_BEFORE_ADD_MARK_DIALOG,
            //    DialogRes.CLICK_START_BEFORE_ADD_MARK_DIALOG_HEADLINE,
            //    DialogRes.CLICK_START_BEFORE_ADD_MARK_DIALOG_MESSAGE,
            //    DialogRes.CLICK_START_BEFORE_ADD_MARK_DIALOG_POSITIVE_BUTTON,
            //    DialogRes.CLICK_START_BEFORE_ADD_MARK_DIALOG_NEGATIVE_BUTTON,
            //    this);
        }


    }

    public void OnDialogPositiveButtonClicked(int dialogId)
    {

    }

    public void OnDialogNegativeButtonClicked(int dialogId)
    {

    }
}
