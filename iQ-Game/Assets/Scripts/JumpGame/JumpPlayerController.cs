using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;
using System;
using Score;
using System.Threading;

public partial class JumpPlayerController : JumpAppElement
{
    private const float DISTANCE_FACTOR = 5; // a factor that effects the jumping distance, please do not change
    private const float ENERGY_LIMIT = 8.0f; // a limitation of the collected energy

    public GameObject Stage; // a instance of the stage (parent object)
    public GameObject FinalStage; // the final stage (home of the Gockel)
    public GameObject currentStage; // the current stage
    public GameObject targetStage;    // the next stage 
    public GameObject Particle; // a particle system that rendering the process of force accumulation
    private Collider lastCollisionCollider; // a object that records the collider of current stage 

    public Transform Camera; // the position transform of the camera
    public Transform Head;   // the position transform of the player
    public Transform Body; 
    private Rigidbody playerRigidbody;  // the rigidbody of the player
    public GameObject TouchConsole;

    public JumpPressureLineRenderer PressureLineRenderer;

    public Vector3 camerRelativePosition; // the relative position that the camera has to move after the player jumps to next stage
    public Vector3 nextDirection = new Vector3(1, 0, 0); // the jump direction, default value is FRONT
    public Vector3 lastDirection = new Vector3(1, 0, 0); // the last jump direction, to compare with the next direction
    public Vector3 JumpedDistance; // the jump distance
    public Vector3 gockelStartPos;
    public Vector3 cameraStartPos;
    public float distanceToNextStage; // the distance between the current and next stages
    public float idealPressure; // the ideal pressure to jump to the next stage
    public float totalEnergy; // the total energy accumulated in the peroid of touching the screen, pressing the keyboard or pressuring on the insole....
    private ForceDistances forceDistances;   // the instance of the experiencial values
    private float _stateTime; // the time when the process of force accumulation started

    public int CurrentTaskNo;
    public int jumpNo;
    public int retriesProTask;
    public bool reloading;

    private List<GameObject> DemoStages;

    private bool GockelShouldJump = false;
    // Use this for initialization
    void Start()
    {
      
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void InitPlayer()
    {
        this.forceDistances = new ForceDistances();
        this.playerRigidbody = GetComponent<Rigidbody>();
        this.Particle = GameObject.Find("yellow");

        // set task number to 0
        CurrentTaskNo = 0;
        jumpNo = 0;
        retriesProTask = 0;
        reloading = false;

        //this.JumpApp.View.ChangeScoreText(true, CurrentTaskNo + "/" + (this.JumpApp.Model.TotalTasksNumber + 1));

        // set up player (move its center of mass to the bottom, which increases the jumping stability)
        playerRigidbody.centerOfMass = Vector3.zero;
        Particle.SetActive(false);
        cameraStartPos = Camera.position;
        gockelStartPos = this.gameObject.transform.position;

        // get the current stage and record its collider
        currentStage = Stage;
        lastCollisionCollider = currentStage.GetComponentInChildren<Collider>();

        nextDirection = new Vector3(1, 0, 0);
        lastDirection = new Vector3(1, 0, 0);
        // create the next stage
        lastDirection = nextDirection;
        nextDirection = GetNextDirection(CurrentTaskNo);
        SpawnStage(false);
        rotatoPlayer();
        //rotatoPlayer(GockelFaceToSide.FRONT);

        // get relative distance to move the camera 
        //camerRelativePosition = Camera.position - transform.position;
        camerRelativePosition = Camera.position - currentStage.transform.position;

        // get target distance and related pressure for the player
        distanceToNextStage = GetDistanceToNextStage(nextDirection, this.gameObject, targetStage);
        idealPressure = forceDistances.GetIdealPressure(distanceToNextStage);

        // visualize the target pressure and reset the current pressure
        this.JumpApp.PressureBarController.SetSliderDueToCurrentPressure(0);
        this.JumpApp.PressureBarController.SetRectToIdealPositionByPressure(idealPressure);
        //this.JumpApp.PressureBarController.SetRectToIdealPosition(forceDistances.GetPressurePercent(idealPressure));

        // set final stage position  
        FinalStage.transform.position = new Vector3(0, 1.5f, 0);
        FinalStage.transform.position = forceDistances.GetFinalStagePosition(FinalStage.transform.position, this.JumpApp.Model.TotalTasksNumber);

        // initialize the animations of Gockel
        initGockelAnimator();

        //reset boat
        //this.JumpApp.BoatController.ResetLifeBoot(this.FinalStage);
        this.JumpApp.BoatController.ResetLifeBoot();
    }

    //public void ResetGockelPosition()
    //{
    //    targetStage = Instantiate(Stage);
    //    targetStage.transform.position = gockelStartPos;

    //    this.gameObject.transform.position = gockelStartPos;
    //    Camera.position = cameraStartPos;
    //    //make sure the gockel is not head over heels
    //    Quaternion rotation = this.gameObject.transform.rotation;
    //    rotation.x = 0;
    //    rotation.z = 0;
    //    this.gameObject.transform.rotation = rotation;
    //    //this.gameObject.transform.rotation = new Quaternion(0, 0, 0, 0);
    //    this.rotatoPlayer();
    //    this.EnableGockelsAnimation(GockelAnimation.IDLE);
    //}

    // control the elements with the keyboard "space"
    public void ControlElementsWithKeyboard()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            _stateTime = Time.time;
            Particle.SetActive(true);
            this.EnableGockelsAnimation(GockelAnimation.FLY);
            this.JumpApp.Controller.CurrentStatus = JumpGameStatus.START;
        }
        if (Input.GetKeyUp(KeyCode.Space))
        {
            JumpedDistance = this.gameObject.transform.position;
            totalEnergy = this.JumpApp.Model.SettingData.GetEnergyCollectionSpeed(ControlModus.KEYBOARD_SPACE) * (Time.time - _stateTime);

            //totalEnergy = forceDistances.GetEmpiricalPressure(CurrentTaskNo);
            //Debug.Log(" total energy - > " + totalEnergy);

            this.JumpApp.PressureBarController.SetSliderDueToCurrentPressure(totalEnergy);
            OnJump(totalEnergy);
            Particle.SetActive(false);
            this.JumpApp.Controller.CurrentStatus = JumpGameStatus.REACTION;

            //this.EnableGockelsAnimation(GockelAnimation.FLY);
            //Body.transform.DOScale(0.1f, 1);
            //Head.transform.DOLocalMoveY(0.29f, 0.5f);
            //_currentStage.transform.DOLocalMoveY(0.25f, 0.2f);
            //_currentStage.transform.DOScale(new Vector3(1, 0.5f, 1), 0.2f);
        }
        if (Input.GetKey(KeyCode.Space))
        {
            this.JumpApp.Controller.CurrentStatus = JumpGameStatus.PROCESS;

            totalEnergy = this.JumpApp.Model.SettingData.GetEnergyCollectionSpeed(ControlModus.KEYBOARD_SPACE) * (Time.time - _stateTime);
            this.JumpApp.PressureBarController.SetSliderDueToCurrentPressure(totalEnergy);

            //Body.transform.localScale += new Vector3(1, -1, 1) * 0.05f * Time.deltaTime;
            //Head.transform.localPosition += new Vector3(0, -1, 0) * 0.1f * Time.deltaTime;
            ////The box scales along the axis
            //_currentStage.transform.localScale += new Vector3(0, -1, 0) * 0.15f * Time.deltaTime;
            //_currentStage.transform.localPosition += new Vector3(0, -1, 0) * 0.15f * Time.deltaTime;
        }
    }


    public void ControlByTouch()
    {
        if (Input.touchCount > 0)
        {
            //for(int i = 0; i < Input.touchCount; i++)
            //{
            int i = 0;
            if (Input.GetTouch(i).phase == TouchPhase.Began)
            {
                Debug.Log("a new touch began " + i);
                _stateTime = Time.time;
                Particle.SetActive(true);
                this.EnableGockelsAnimation(GockelAnimation.FLY);
                this.JumpApp.Controller.CurrentStatus = JumpGameStatus.START;
            }
            else if (Input.GetTouch(i).phase == TouchPhase.Stationary)
            {
                this.JumpApp.Controller.CurrentStatus = JumpGameStatus.PROCESS;
                Debug.Log("a finger is touching but not moving " + i);
                totalEnergy = this.JumpApp.Model.SettingData.GetEnergyCollectionSpeed(ControlModus.TOUCH) * (Time.time - _stateTime);
                this.JumpApp.PressureBarController.SetSliderDueToCurrentPressure(totalEnergy);
            }
            else if (Input.GetTouch(i).phase == TouchPhase.Moved)
            {
                this.JumpApp.Controller.CurrentStatus = JumpGameStatus.PROCESS;
                Debug.Log("a finger is moving " + i);
                totalEnergy = this.JumpApp.Model.SettingData.GetEnergyCollectionSpeed(ControlModus.TOUCH) *  (Time.time - _stateTime);
                this.JumpApp.PressureBarController.SetSliderDueToCurrentPressure(totalEnergy);
            }
            else if (Input.GetTouch(i).phase == TouchPhase.Ended)
            {
                this.JumpApp.Controller.CurrentStatus = JumpGameStatus.REACTION;
                JumpedDistance = this.gameObject.transform.position;
                Debug.Log("a touch is stopped " + i);
                totalEnergy = this.JumpApp.Model.SettingData.GetEnergyCollectionSpeed(ControlModus.TOUCH) * (Time.time - _stateTime);
                //this.EnableGockelsAnimation(GockelAnimation.FLY);
                OnJump(totalEnergy);
                Particle.SetActive(false);
            }
        }
    }

    // control the elements with touch events, the energy starts to collect
    public void OnTouchStarted()
    {
        _stateTime = Time.time;
        Particle.SetActive(true);
    }

    // the energy is collecting...
    public void OnTouching()
    {
        totalEnergy = Time.time - _stateTime;
        this.JumpApp.PressureBarController.SetSliderDueToCurrentPressure(totalEnergy);
    }

    // the energy collection is finished
    public void OnTouchStopped(InsoleTouchEventID touchDirection)
    {
        JumpedDistance = this.gameObject.transform.position;
        totalEnergy = Time.time - _stateTime;
        OnJumpWithDirection(totalEnergy, GetJumpDirection(touchDirection));
        Particle.SetActive(false);
    }

    // control the elements with detected pressures from the insole
    // the energy starts to collect
    public void OnPressureMatchStarted()
    {
        Particle.SetActive(true);
        this.EnableGockelsAnimation(GockelAnimation.FLY);

        // reset the pressure line pointer
        //PressureLineRenderer.ResetPressureLine(this.gameObject.transform.position);
    }

    // the energy is collecting...
    public void OnPressureMatchInProcess()
    {
        totalEnergy = this.JumpApp.Model.GetProceedPressure(idealPressure);
        this.JumpApp.PressureDeviIndicator.SetArrowPosDueToPressureRate(totalEnergy/idealPressure);

        this.JumpApp.PressureBarController.SetSliderDueToCurrentPressure(totalEnergy);
        Debug.Log("proceed pressure -> " + this.JumpApp.Model.ProceedPressure +  "ideal pressure -> " + idealPressure + " total Energy -> " + totalEnergy);

        Vector3 gockelPos = this.gameObject.transform.position;
        float pre_matched_precent = totalEnergy / idealPressure;
        if (pre_matched_precent > 0.05f)
        {
            pre_matched_precent = pre_matched_precent - 0.02f;
            Debug.Log("add a distance offset on the pressure indicator"+ pre_matched_precent);
        }
        Vector3 pressurePointedPos = gockelPos + (targetStage.transform.position - gockelPos) * pre_matched_precent;

        // draw a line to next stage according to the current pressure
        //PressureLineRenderer.DrawPressureLine(gockelPos, pressurePointedPos, totalEnergy / idealPressure);
    }

    /// <summary>
    /// check whether the ideal pressures are matched
    /// </summary>
    /// <returns>true: yes, false: no</returns>
    public bool PressuresAreMatched()
    {
        return totalEnergy >= idealPressure;
    }

    // the energy collection is finished
    public void OnPressureMatchEnded()
    {
        //PressureLineRenderer.ResetPressureLine(this.gameObject.transform.position);
        JumpedDistance = this.gameObject.transform.position;
        totalEnergy = this.JumpApp.Model.GetProceedPressure(idealPressure);
        this.JumpApp.View.ShowTotalPressure(totalEnergy);
        //this.EnableGockelsAnimation(GockelAnimation.FLY);

        if (totalEnergy < ForceDistances.Min_Forece)
        {
            if (JumpApp.Controller.gamePhase == GamePhase.TUTORIAL)
            {
                Debug.Log("Total pressure is too small, retry again please ...");
                Particle.SetActive(false);
                this.JumpApp.PracticeController.OnPressuresTooSmall();
                this.JumpApp.PressureBarController.SetSliderDueToCurrentPressure(0);
                this.JumpApp.PressureBarController.SetRectToIdealPositionByPressure(idealPressure);
                return;
            }
            else
            {
                Debug.Log("Total pressure is too small, retry again please ...");
                Particle.SetActive(false);
                this.JumpApp.Controller.OnPressuresTooSmall();
                this.JumpApp.PressureBarController.SetSliderDueToCurrentPressure(0);
                this.JumpApp.PressureBarController.SetRectToIdealPositionByPressure(idealPressure);
                return;
            }
        }


        Debug.Log("Total Pressure " + totalEnergy.ToString());
        OnJumpWithDirection(totalEnergy, nextDirection);
        Particle.SetActive(false);

        GockelShouldJump = true;
        disablePressureIndicator();

        //Invoke("disablePressureIndicator", 0.5f);
        Invoke("CheckGockelJumpProcess", 1.0f);
    }

    private void disablePressureIndicator()
    {
        this.JumpApp.PressureBarController.DisablePressureIndicator();

    }

    /// <summary>
    /// check the flag GockelShouldJump
    /// If it was not reset until this method, it means the Gockel has not jumpped at all
    /// Then reset the flag and enable next jump after one second
    /// </summary>
    private void CheckGockelJumpProcess()
    {
        if (GockelShouldJump)
        {
            // Gockel did not jump because the applied pressure was too small
            // then reset the status flag
            if (JumpApp.Controller.gamePhase == GamePhase.TUTORIAL)
            {
                this.JumpApp.PracticeController.OnGockelJumppedToSameStage();
            }
            else
            {
                this.JumpApp.Controller.OnPlayerStayedInSamePosition();

                // save this untriggered jump ...
                if (jumpNo <= 0)
                {
                    Debug.Log("create the first jump data with id -> " + jumpNo);
                    String direction = GetJumpDirectionString(nextDirection);
                    float targetDistance = GetDistanceToNextStage(nextDirection, this.gameObject, targetStage);
                    //float idealPressure = forceDistances.GetEmpiricalPressure(CurrentTaskNo);
                    Vector3 startStagePos = currentStage.gameObject.transform.position;
                    Vector3 targetStagePos = targetStage.gameObject.transform.position;
                    Vector3 playerPos = this.gameObject.transform.position;
                    this.JumpApp.Model.InitJumpTaskData(jumpNo);
                    this.JumpApp.Model.JumpTaskData.JumpTaskUpdateBySpawnStage(CurrentTaskNo, jumpNo, direction, targetDistance, idealPressure, startStagePos, targetStagePos, playerPos);
                    this.JumpApp.Model.JumpScoreData.UpdateTaskDateList(this.JumpApp.Model.JumpTaskData);
                }
                else
                {
                    string stageName = "SamePosition";
                    //Debug.Log("update last jump data with id-> " + (jumpNo - 1));
                    this.JumpApp.Model.JumpScoreData.JumpTaskUpdateByCollision(CurrentTaskNo, jumpNo - 1, GetJumpedDistance(lastDirection, JumpedDistance), this.retriesProTask, stageName);

                    String direction = GetJumpDirectionString(nextDirection);
                    float targetDistance = GetDistanceToNextStage(nextDirection, this.gameObject, targetStage);
                    //float idealPressure = forceDistances.GetEmpiricalPressure(CurrentTaskNo);
                    Vector3 startStagePos = currentStage.gameObject.transform.position;
                    Vector3 targetStagePos = targetStage.gameObject.transform.position;
                    Vector3 playerPos = this.gameObject.transform.position;
                    this.JumpApp.Model.InitJumpTaskData(jumpNo);
                    this.JumpApp.Model.JumpTaskData.JumpTaskUpdateBySpawnStage(CurrentTaskNo, jumpNo, direction, targetDistance, idealPressure, startStagePos, targetStagePos, playerPos);
                    this.JumpApp.Model.JumpScoreData.UpdateTaskDateList(this.JumpApp.Model.JumpTaskData);
                }
            }
        }
    }

    /**
     * a function that controls the player to jump with direction
     * @params energy: the total energy that determines the jump distance 
     * @params jumpDirection: the next jump direction
     * the expricial values could be found in the class ForceDistances
     * **  **/
    public void OnJumpWithDirection(float energy, Vector3 jumpDirection)
    {
        if (energy > ENERGY_LIMIT)
        {
            Debug.LogError("invalid energy....!");
            return;
        }
        //energy = forceDistances.GetEmpiricalPressure(CurrentTaskNo);

        Debug.Log("jump energy -> " + energy + "  direction -> " + jumpDirection.ToString());

        jumpNo++;

        this.nextDirection = jumpDirection;
        this.playerRigidbody.AddForce((new Vector3(0, 1, 0) + nextDirection) * energy * DISTANCE_FACTOR, ForceMode.Impulse); // FACTOR is 5

        this.JumpApp.Model.JumpScoreData.JumpTaskUpdateByJumping(CurrentTaskNo, jumpNo - 1, energy);

        // record the real energy/pressure before jumping to next stage
        //if (collisionDisabled)
        //{
        ////    Debug.Log("skip to save the real pressure...");
        ////    return;
        ////}
        //collisionDisabled = false;

        //this.JumpApp.Model.JumpTaskData.JumpTaskUpdateByJumping(CurrentTaskNo, energy);
        //this.JumpApp.Model.JumpScoreData.UpdateTaskDateList(this.JumpApp.Model.JumpTaskData);

    }

    // jump only in the front according to the provided energy
    public void OnJump(float energy)
    {
        if (energy > ENERGY_LIMIT)
        {
            Debug.LogError("invalid energy....!");
            return;
        }
        //energy = forceDistances.GetEmpiricalPressure(CurrentTaskNo);
        //Debug.Log("jump energy -> " + energy);
        jumpNo++;


        this.playerRigidbody.AddForce((new Vector3(0, 1, 0) + nextDirection) * energy * DISTANCE_FACTOR, ForceMode.Impulse);

        this.JumpApp.Model.JumpScoreData.JumpTaskUpdateByJumping(CurrentTaskNo, jumpNo - 1, energy);


        //if (collisionDisabled)
        //{
        //    Debug.Log("skip to save the real pressure...");
        //    return;
        ////}

        //collisionDisabled = false;

        //// record the real energy/pressure before jumping to next stage
        //this.JumpApp.Model.JumpTaskData.JumpTaskUpdateByJumping(CurrentTaskNo, energy);
        //this.JumpApp.Model.JumpScoreData.UpdateTaskDateList(this.JumpApp.Model.JumpTaskData);

    }

    /// <summary>
    /// initialize/clone a new stage according to the provided direction and distance in the game
    /// </summary>
    /// <param name="destroyTargetStage">if yes, the current target stage will be distroyed before creating a new one</param>
    public void SpawnStage(bool destroyTargetStage)
    {
        if (destroyTargetStage)
        {
            Destroy(targetStage);
        }

        if (CurrentTaskNo < this.JumpApp.Model.TotalTasksNumber)
        {
            targetStage = Instantiate(Stage);
            // the size of the stage is 1.0f, so the distance should be larger than 1.0f
            // TODO stage.transform.position = _currentStage.transform.position + _direction * Random.Range(1.1f, MaxDistance);
            targetStage.transform.position = currentStage.transform.position + nextDirection * forceDistances.GetEmpiricalDistance(CurrentTaskNo);

            // create new stage with different size
            //var randomScale = Random.Range(0.5f, 1);
            //Stage.transform.localScale = new Vector3(randomScale, 0.5f, randomScale);
            //targetStage.GetComponent<Renderer>().material.color = new Color(Random.Range(0.01f, 1), Random.Range(0.01f, 1), Random.Range(0.01f, 1));
        } else
        {
            targetStage = FinalStage;
        }

        ////record task no, jump no, jump direction, target distance, ideal pressure, start position and target position 
        //String direction = GetJumpDirectionString(nextDirection);
        //float targetDistance = GetDistanceToNextStage(nextDirection, this.gameObject, targetStage);
        //float idealPressure = forceDistances.GetEmpiricalPressure(CurrentTaskNo);
        //Vector3 startStagePos = currentStage.gameObject.transform.position;
        //Vector3 targetStagePos = targetStage.gameObject.transform.position;
        //Vector3 playerPos = this.gameObject.transform.position;
        //this.JumpApp.Model.InitJumpTaskData();
        //this.JumpApp.Model.JumpTaskData.JumpTaskUpdateBySpawnStage(CurrentTaskNo, jumpNo, direction, targetDistance, idealPressure, startStagePos, targetStagePos, playerPos);
    }

    /// <summary>
    /// initialize/clone a new stage according to the provided direction and distance, espectially for the task 5 of the tutorial
    /// </summary>
    /// <param name="direction"></param>
    /// <param name="distance"></param>
    public void SpawnStageForTutorial (JumpDirection direction, float distance)
    {
        Destroy(targetStage);
        targetStage = Instantiate(Stage);
        if (direction == JumpDirection.FRONT)
        {
            targetStage.transform.position = currentStage.transform.position + new Vector3(1, 0, 0) * forceDistances.GetEmpiricalDistance(CurrentTaskNo);
        } else if (direction == JumpDirection.LEFT)
        {
            targetStage.transform.position = currentStage.transform.position + new Vector3(0, 0, 1) * forceDistances.GetEmpiricalDistance(CurrentTaskNo);
        }
        else if (direction == JumpDirection.RIGHT)
        {
            targetStage.transform.position = currentStage.transform.position + new Vector3(0, 0, -1) * forceDistances.GetEmpiricalDistance(CurrentTaskNo);
        } else
        {
            Debug.LogError("SpawnStageForTutorial: Invalid jump direction" + direction);
        }
    }

    void rotatoPlayer()
    {
        //Debug.Log("rotatoPlayer");
        if (lastDirection != nextDirection)
        {
            if ( lastDirection == new Vector3(1, 0, 0) && (nextDirection== new Vector3 (0, 0, 1))){
                // A rotation -90 degrees around the y-axis  face front
                DOTweenModulePhysics.DORotate(this.playerRigidbody, new Vector3(0, 0, 0), 1.5f, RotateMode.Fast);
            }
            else if (lastDirection == new Vector3(1, 0, 0) && (nextDirection == new Vector3(0, 0, -1))){
                // A rotation 90 degrees around the y-axis 
                DOTweenModulePhysics.DORotate(this.playerRigidbody, new Vector3(0, 180, 0), 1.5f, RotateMode.Fast);
            }
            else if (lastDirection == new Vector3(0, 0, 1) && (nextDirection == new Vector3(1, 0, 0))){
                // A rotation 90 degrees around the y-axis 
                DOTweenModulePhysics.DORotate(this.playerRigidbody, new Vector3(0, 90, 0), 1.5f, RotateMode.Fast);
            }
            else if (lastDirection == new Vector3(0, 0, -1) && (nextDirection == new Vector3(1, 0, 0))){
                // A rotation -90 degrees around the y-axis 
                DOTweenModulePhysics.DORotate(this.playerRigidbody, new Vector3(0, 90, 0), 1.5f, RotateMode.Fast);
            }
        }
    }

    public void rotatoPlayer(GockelFaceToSide side)
    {
        Debug.Log("rotatoPlayer GockelFaceToSide " + side.ToString());

        switch (side)
        {
            case GockelFaceToSide.LEFT:
                // rotate to left 
                DOTweenModulePhysics.DORotate(this.playerRigidbody, new Vector3(0, 0, 0), 1.5f, RotateMode.Fast);
                break;
            case GockelFaceToSide.RIGHT:
                // rotate to right 
                DOTweenModulePhysics.DORotate(this.playerRigidbody, new Vector3(0, 180, 0), 1.5f, RotateMode.Fast);
                break;
            case GockelFaceToSide.BACK:
                // rotate to back side 
                DOTweenModulePhysics.DORotate(this.playerRigidbody, new Vector3(0, -90.0f, 0), 1.5f, RotateMode.Fast);
                break;
            case GockelFaceToSide.FRONT:
                // rotate to front 
                DOTweenModulePhysics.DORotate(this.playerRigidbody, new Vector3(0, 90.0f, 0), 1.5f, RotateMode.Fast);
                break;
            default: break;
        }
    }

    // check the collised object with the player
    void OnCollisionEnter(Collision collision)
    {
        //Debug.Log("player is collised with " + collision.gameObject.name);
        GockelShouldJump = false;

        //if (reloading)
        //{
        //    reloading = false;
        //    Debug.Log("gockel has been reloaded ...");
        //    return;
        //}

        if (collision.gameObject.name.Contains("Stage"))
        {
            //Debug.Log("Stage");
            string stageName;
            if (OnJumpToStage(collision))
            {
                stageName = "NextStage";
            }
            else
            {
                stageName = "SameStage";
            }
            Debug.Log("Gockel jumped to the " + stageName);

            if (jumpNo <= 0 )
            {
                Debug.Log("create the first jump data with id -> " + jumpNo);
                String direction = GetJumpDirectionString(nextDirection);
                float targetDistance = GetDistanceToNextStage(nextDirection, this.gameObject, targetStage);
                //float idealPressure = forceDistances.GetEmpiricalPressure(CurrentTaskNo);
                Vector3 startStagePos = currentStage.gameObject.transform.position;
                Vector3 targetStagePos = targetStage.gameObject.transform.position;
                Vector3 playerPos = this.gameObject.transform.position;
                this.JumpApp.Model.InitJumpTaskData(jumpNo);
                this.JumpApp.Model.JumpTaskData.JumpTaskUpdateBySpawnStage(CurrentTaskNo, jumpNo, direction, targetDistance, idealPressure, startStagePos, targetStagePos, playerPos);
                this.JumpApp.Model.JumpScoreData.UpdateTaskDateList(this.JumpApp.Model.JumpTaskData);
            }
            else
            {
                //Debug.Log("update last jump data with id-> " + (jumpNo - 1));
                this.JumpApp.Model.JumpScoreData.JumpTaskUpdateByCollision(CurrentTaskNo, jumpNo - 1, GetJumpedDistance(lastDirection, JumpedDistance), this.retriesProTask, stageName);

                if (this.JumpApp.Controller.gamePhase == GamePhase.GAME)
                {
                    this.JumpApp.Model.UpdateDifficultyLevel(stageName == "NextStage" || stageName == "Home");
                }
                String direction = GetJumpDirectionString(nextDirection);
                float targetDistance = GetDistanceToNextStage(nextDirection, this.gameObject, targetStage);
                //float idealPressure = forceDistances.GetEmpiricalPressure(CurrentTaskNo);
                Vector3 startStagePos = currentStage.gameObject.transform.position;
                Vector3 targetStagePos = targetStage.gameObject.transform.position;
                Vector3 playerPos = this.gameObject.transform.position;
                this.JumpApp.Model.InitJumpTaskData(jumpNo);
                this.JumpApp.Model.JumpTaskData.JumpTaskUpdateBySpawnStage(CurrentTaskNo, jumpNo, direction, targetDistance, idealPressure, startStagePos, targetStagePos, playerPos);
                this.JumpApp.Model.JumpScoreData.UpdateTaskDateList(this.JumpApp.Model.JumpTaskData);
            }

            this.JumpApp.Controller.OnPlayerCollised();
        }
        else if (collision.gameObject.name.Contains("Home"))
        {
            Debug.Log("home");
            OnJumpToHome(collision);
            if (this.JumpApp.Controller.gamePhase == GamePhase.GAME)
            {
                this.JumpApp.Model.UpdateDifficultyLevel(true);
            }
        }
        else if (collision.gameObject.name.Contains("WaterPlane"))
        {
            Debug.Log("ground");
            OnFallOnGround(collision);
            if (JumpApp.Controller.gamePhase == GamePhase.TUTORIAL)
            {
                this.JumpApp.PracticeController.OnGockelFallsIntoWater();
            } 
            //saveJumpData(collision, true);
            //collisionDisabled = true;
            //Debug.Log("update last jump data with id-> " + (jumpNo - 1));
            this.JumpApp.Model.JumpScoreData.JumpTaskUpdateByCollision(CurrentTaskNo, jumpNo - 1, GetJumpedDistance(nextDirection, JumpedDistance), this.retriesProTask, collision.gameObject.name);
        }
        else if (collision.gameObject.name.Contains("Boat"))
        {
            Debug.Log("Gockel collised with the boat...");
        } else
        {
            this.JumpApp.Controller.OnPlayerCollised();
        }
    }


    private bool OnJumpToStage(Collision collision)
    {
        bool nextStage = true;
        // the player jumps to a stage
        if (collision.collider != lastCollisionCollider)
        {   // the player jumps to the next sta´ge 
            //Debug.Log("Jump to the next stage, now create a new stage...");
            nextStage = true;
            // move the last stage out of the view
            currentStage.transform.DOLocalMoveY(-2.0f, 0.2f);
            // rememebr the last stage 
            lastCollisionCollider = collision.collider;
            // change the current stage
            currentStage = collision.gameObject.transform.parent.gameObject;

            //JumpedDistance = currentStage.transform.position - JumpedDistance;
            //record jumped distance
            //this.JumpApp.Model.JumpTaskData.JumpTaskUpdateByCollision(CurrentTaskNo, GetJumpedDistance(nextDirection, JumpedDistance), this.retriesProTask);
            //this.JumpApp.Model.JumpScoreData.UpdateTaskDateList(this.JumpApp.Model.JumpTaskData);

            if (JumpApp.Controller.gamePhase == GamePhase.TUTORIAL)
            {
                CurrentTaskNo = JumpApp.PracticeController.GetNextTaskNumber();
                retriesProTask = 0;
                lastDirection = nextDirection;
                nextDirection = GetNextDirection(CurrentTaskNo);
                JumpApp.PracticeController.JumpDirectionInPractice = GetCurrentJumpDirection();
                this.JumpApp.PracticeController.OnGockelJumppedToNextStage();

                //DemoStages = new List<GameObject>();
                //Vector3 frontVect = new Vector3(1, 0, 0);
                //Vector3 leftVect = new Vector3(0, 0, 1);
                //GameObject frontStage = Instantiate(Stage);
                //frontStage.transform.position = currentStage.transform.position + frontVect * forceDistances.GetEmpiricalDistance(1);
                //DemoStages.Add(frontStage);
                //GameObject leftStage = Instantiate(Stage);
                //leftStage.transform.position = currentStage.transform.position + leftVect * forceDistances.GetEmpiricalDistance(2);
                //DemoStages.Add(leftStage);
            }
            else
            {
                if (CurrentTaskNo == JumpApp.Model.TotalTasksNumber / 2)
                {
                    OnFinishedHalfOfStages();
                }

                CurrentTaskNo++;
                retriesProTask = 0;
                lastDirection = nextDirection;
                nextDirection = GetNextDirection(CurrentTaskNo);
            }

            SpawnStage(false);
            rotatoPlayer();
            MoveCamera();
            this.EnableGockelsAnimation(GockelAnimation.CHEER);
        }
        else
        {
            nextStage = false;
            // the palyer is still on the same stage
            //Debug.Log("Jump to the same stage ...");
            //this.JumpApp.Model.JumpScoreData.UpdateTaskDateList(this.JumpApp.Model.JumpTaskData);
            if (JumpApp.Controller.gamePhase == GamePhase.TUTORIAL)
            {
                this.JumpApp.PracticeController.OnGockelJumppedToSameStage();
            }
        }

        JumpedDistance = this.gameObject.transform.position - JumpedDistance;

        // if the player jumps to a stage, re-calculate & visualize the target distance and ideal pressure
        distanceToNextStage = GetDistanceToNextStage(nextDirection, this.gameObject, targetStage);
        idealPressure = forceDistances.GetIdealPressure(distanceToNextStage);
        this.JumpApp.PressureBarController.SetRectToIdealPositionByPressure(idealPressure);
        //this.JumpApp.PressureBarController.SetRectToIdealPosition(forceDistances.GetPressurePercent(idealPressure));
        this.JumpApp.PressureBarController.SetSliderDueToCurrentPressure(0);

        return nextStage;
    }

    //public void DestroyAllDemoStages()
    //{
    //    if (DemoStages != null && DemoStages.Count < 0)
    //    {
    //        foreach(GameObject demo in DemoStages)
    //        {
    //            Destroy(demo);
    //        }
    //    }
    //}

    private void OnFallOnGround(Collision collision)
    {
        if (!reloading)
        {
            // the player falls down to the ground, restart the game
            //this.JumpApp.View.ChangeCongratulationText(true, "Ups, Gockel ist ins Wasser gefallen, aber die Rettung ist erfolgt ...");
            JumpedDistance = this.gameObject.transform.position - JumpedDistance;
            this.JumpApp.View.enableFallToWaterAudio(true);

            //this.JumpApp.Model.JumpTaskData.JumpTaskUpdateByCollision(CurrentTaskNo, GetJumpedDistance(nextDirection, JumpedDistance), this.retriesProTask);
            //this.JumpApp.Model.JumpScoreData.UpdateTaskDateList(this.JumpApp.Model.JumpTaskData);

            //this.JumpApp.Model.SaveScoreData();
            // move the boat to the near of the current stage
            //Vector3 boat_traget_pos = this.currentStage.transform.localPosition;
            //boat_traget_pos.z = boat_traget_pos.z - 1.1f;
            //boat_traget_pos.y = 1.0f;
            //boat_traget_pos.x = boat_traget_pos.x + 0.6f;
            //this.JumpApp.BoatController.MoveBoatTo(boat_traget_pos, new Vector3(0, 90, 0), 2.0f);

            recordFailureAndContinue();
        }


    }

    private void OnFinishedHalfOfStages()
    {
        this.JumpApp.View.ChangeCongratulationText(true, "Gockel hat die Hälfte des Weges geschafft!");
        //TODO add the audio for this sentence
        this.JumpApp.View.enableHalfOfWayAudio(true);

    }

    private void OnJumpToHome(Collision collision)
    {
        JumpedDistance = this.gameObject.transform.position - JumpedDistance;

        this.JumpApp.View.ChangeCongratulationText(true, "Herzlichen Glückwünsch! Gockel ist sicher nach Hause gekommen.");
        DOTweenModulePhysics.DORotate(this.playerRigidbody, new Vector3(0, 0, 0), 1.5f, RotateMode.Fast);
        //DOTweenModulePhysics.DOMoveX(this.playerRigidbody, 20.7f, 7.0f, false);
        //DOTweenModulePhysics.DOMoveZ(this.playerRigidbody, 2.1f, 7.0f, false);
        this.JumpApp.Controller.isPaused = true;
        this.EnableGockelsAnimation(GockelAnimation.CHEER);

        //this.JumpApp.Model.JumpTaskData.JumpTaskUpdateByCollision(CurrentTaskNo, GetJumpedDistance(nextDirection, JumpedDistance), this.retriesProTask);
        //this.JumpApp.Model.JumpScoreData.UpdateTaskDateList(this.JumpApp.Model.JumpTaskData);

        CurrentTaskNo++;
        retriesProTask = 0;
        //this.JumpApp.View.ChangeScoreText(true, CurrentTaskNo + "/" + (this.JumpApp.Model.TotalTasksNumber + 1));


        //Debug.Log("update last jump data with id-> " + (jumpNo - 1));
        this.JumpApp.Model.JumpScoreData.JumpTaskUpdateByCollision(CurrentTaskNo, jumpNo - 1, GetJumpedDistance(nextDirection, JumpedDistance), this.retriesProTask, collision.gameObject.name);
      
        //this.JumpApp.Model.JumpScoreData.deleteInvalidJumpData();
        // save the game data
        this.JumpApp.Model.SaveScoreData();
        this.JumpApp.Controller.OnGockelReachedHome();
    }

    public JumpDirection GetCurrentJumpDirection()
    {
        if (nextDirection == new Vector3(0, 0, 1))
        {   // left or right
            return JumpDirection.LEFT;
        }
        else if (nextDirection == new Vector3(0, 0, -1))
        {   // left or right
            return JumpDirection.RIGHT;
        }
        else
        {
            return JumpDirection.FRONT;
        }
    }

    public string GetFootIndicatorDirection()
    {
        if (nextDirection == new Vector3(0, 0, 1))
        {   // left or right
            return "left";
        }
        else if (nextDirection == new Vector3(0, 0, -1))
        {   // left or right
            return "right";
        }
        else
        {
            return "both";
        }
    }

    // get the next direction due to the task number
    private Vector3 GetNextDirection(int nextTaskNo)
    {
        if ( forceDistances != null)
        {
            switch (forceDistances.GetNextJumpDirection(nextTaskNo))
            {
                case JumpDirection.FRONT:
                    return new Vector3(1, 0, 0);
                case JumpDirection.LEFT:
                    return new Vector3(0, 0, 1);
                case JumpDirection.RIGHT:
                    return new Vector3(0, 0, -1);
            }
        } 
        return new Vector3(1, 0, 0);
    }

    // get the next direction according to the touch id
    private Vector3 GetJumpDirection(InsoleTouchEventID insoleTouch)
    {
        switch (insoleTouch)
        {
            case InsoleTouchEventID.BOTH_TOUCHED:
                return new Vector3(1, 0, 0);
            case InsoleTouchEventID.LEFT_INSOLE_TOUCHED:
                return new Vector3(0, 0, 1);
            case InsoleTouchEventID.RIGHT_INSOLE_TOUCHED:
                return new Vector3(0, 0, -1);
        }
        return new Vector3(1, 0, 0);
    }

    // calculatet the distance between the player and the center of next stage
    private float GetDistanceToNextStage(Vector3 vector3, GameObject player, GameObject stage)
    {
        if (vector3 == new Vector3(1, 0, 0)) 
        {   // front
            return Mathf.Abs( player.transform.position.x - stage.transform.position.x) ;
        } else
        {   // left or right
            return Mathf.Abs(player.transform.position.z - stage.transform.position.z);
        }
    }

    void MoveCamera()
    {
        Camera.DOMove(currentStage.transform.position + camerRelativePosition, 1);
    }

    private void recordFailureAndContinue()
    {
        this.reloading = true;

        if (!this.JumpApp.Model.ShouldSkipCurrentStage())
        {
            // move the boat to the near of the current stage
            Vector3 boat_traget_pos = this.currentStage.transform.localPosition;
            boat_traget_pos.z = boat_traget_pos.z - 1.1f;
            boat_traget_pos.y = 1.0f;
            boat_traget_pos.x = boat_traget_pos.x + 0.6f;
            this.JumpApp.BoatController.MoveBoatTo(boat_traget_pos, new Vector3(0, 90, 0), 2.0f);

            //this.JumpApp.Model.RetriesNumber++;
            //this.retriesProTask++;

            //this.JumpApp.View.EnableReloadImage("Ups, Gockel ist ins Wasser gefallen！\nSie haben noch " + (JumpGameModel.MAX_RETRIES - this.JumpApp.Model.RetriesNumber + 1) + " Versuch/e...");
            this.JumpApp.View.EnableFellWaterPanel();
            StartCoroutine(waitForRetry(4.5f));
        }
        else
        {
            // move the boat to the near of the next stage
            Vector3 boat_traget_pos = this.targetStage.transform.localPosition;
            boat_traget_pos.z = boat_traget_pos.z - 1.1f;
            boat_traget_pos.y = 1.0f;
            boat_traget_pos.x = boat_traget_pos.x + 0.6f;
            this.JumpApp.BoatController.MoveBoatTo(boat_traget_pos, new Vector3(0, 90, 0), 2.0f);

            //start at next stage
            this.JumpApp.View.EnableFellWaterPanel();
            StartCoroutine(waitForRetryAtNextStage(4.5f));
            //reloadGame();
        }
    }

    private IEnumerator waitForRetry(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        this.ResetPlayerByRetry();
        this.JumpApp.View.DisableReloadImge();
        this.JumpApp.View.ChangeCongratulationText(false, "");
        this.reloading = false;
        this.JumpApp.View.enableFallToWaterAudio(false);
        this.JumpApp.Controller.OnPlayerReset();

        //this.JumpApp.BoatController.ResetLifeBoot(this.FinalStage);
        //this.JumpApp.BoatController.ResetLifeBoot();
        this.JumpApp.BoatController.ResetLifeBootBasedOnStage(this.currentStage);
        
    }

    private IEnumerator waitForRetryAtNextStage(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        this.ResetPlayerToNextStageByRetry();
        this.JumpApp.View.DisableReloadImge();
        this.JumpApp.View.ChangeCongratulationText(false, "");
        this.reloading = false;
        this.JumpApp.View.enableFallToWaterAudio(false);
        this.JumpApp.Controller.OnPlayerReset();

        //this.JumpApp.BoatController.ResetLifeBoot(this.FinalStage);
        //this.JumpApp.BoatController.ResetLifeBoot();
        this.JumpApp.BoatController.ResetLifeBootBasedOnStage(this.targetStage);
    }

    public void ResetPlayerByRetry()
    {
        Vector3 playerPos = this.currentStage.transform.position;
        playerPos.y = this.gockelStartPos.y + 0.1f;
        this.gameObject.transform.position = playerPos;
        //make sure the gockel is not head over heels
        Quaternion rotation = this.gameObject.transform.rotation;
        rotation.x = 0;
        rotation.z = 0;
        this.gameObject.transform.rotation = rotation;
        //this.gameObject.transform.rotation = new Quaternion(0, 0, 0, 0);
        this.rotatoPlayer();
        this.EnableGockelsAnimation(GockelAnimation.IDLE);
    }

    public void ResetPlayerToNextStageByRetry()
    {
        Vector3 playerPos = this.targetStage.transform.position;
        playerPos.y = this.gockelStartPos.y + 0.1f;
        this.gameObject.transform.position = playerPos;
        //make sure the gockel is not head over heels
        Quaternion rotation = this.gameObject.transform.rotation;
        rotation.x = 0;
        rotation.z = 0;
        this.gameObject.transform.rotation = rotation;
        //this.gameObject.transform.rotation = new Quaternion(0, 0, 0, 0);
        this.rotatoPlayer();
        this.EnableGockelsAnimation(GockelAnimation.IDLE);
    }

    public void reloadGame()
    {
        this.JumpApp.View.EnableFellWaterPanel();
        StartCoroutine(wait(3));
    }

    private IEnumerator wait(int seconds)
    {
        yield return new WaitForSeconds(seconds);
        SceneManager.LoadScene("JumpGame");
    }


}

// controller of the player´s animations
public partial class JumpPlayerController : JumpAppElement
{
    private Animator gockelAnimator;

    private void initGockelAnimator()
    {
        this.gockelAnimator = this.gameObject.GetComponentInChildren<Animator>();
        this.EnableGockelsAnimation(GockelAnimation.IDLE);
    }


    public void EnableGockelsAnimation(GockelAnimation gockelAnimation)
    {
        try
        {
            this.gockelAnimator.SetInteger("status", (int)gockelAnimation);
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }
}


// controller of recording score data
public partial class JumpPlayerController : JumpAppElement
{
    private String GetJumpDirectionString(Vector3 jumpDirection)
    {
        if (jumpDirection == new Vector3(1, 0, 0))
        {
            return "front";
        } else if (jumpDirection == new Vector3(0, 0, 1))
        {
            return "left";
        }
        else if (jumpDirection == new Vector3(0, 0, -1))
        {
            return "right";
        }
        return "front";
    }

    private float GetJumpedDistance(Vector3 jumpDirection, Vector3 jumpedDistance)
    {
        float distance = 0.0f;
        if (jumpDirection == new Vector3(1, 0, 0))
        {
            distance = Mathf.Abs(jumpedDistance.x);
        }
        else if (jumpDirection == new Vector3(0, 0, 1))
        {
            distance = Mathf.Abs(jumpedDistance.z);
        }
        else if (jumpDirection == new Vector3(0, 0, -1))
        {
            distance = Mathf.Abs(jumpedDistance.z);
        }

        //Debug.Log(" jumped distance " + (float)(Math.Round(distance * 100)) / 100 );
        return distance;
    }
}



public enum GockelAnimation
{
    IDLE = 1, 
    WALK = 2,
    FLY = 3,
    POKPOK = 4,
    PANIC = 5, // 恐慌
    CHEER = 6, // 欢呼
    GETHIT = 7, //
    SHOUT = 8,  //喊
    DIZZY = 9   // 头晕
}

public enum GockelFaceToSide
{
    FRONT,
    BACK,
    LEFT,
    RIGHT
}