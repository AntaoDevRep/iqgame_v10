using System;
using UnityEngine;

public class Apple : AFS_Element
{
    //private const float APPLE_END_SCALE = 0.8f; // replaced by AFS_App.Afs_model.AppleFinalSize on 10.07.2022
    private const float APPLE_START_SCALE = 0.2f;
    private const float APPLE_FALLING_MASS = 1.0f;

    private Vector3 Init_Position = new Vector3();
    public float Apple_LifeTime = 0.0f;
    public int Apple_Num = 0;
    Vector3 Apple_Init_Position = new Vector3();
    public string Apple_Status = string.Empty;
    public string Car_Status = string.Empty;
    public float Apple_Disable_Time = 0.0f;
    public float Apple_Growing_Time = 0.0f;
    public float Apple_Catched_Time = 0.0f;
    //
    public double Apple_Falling_To_CarPanel_Duration = 0.0f;

    private float falledtime = 0.0f;

    public bool isActive = false;
    private Rigidbody2D Rid_Apple;
    // Use this for initialization
    void Start()
    {
        Rid_Apple = this.GetComponent<Rigidbody2D>();
        Rid_Apple.gravityScale = 0.0f;
        Rid_Apple.mass = 0.0f;

        rotation_angel = 0.0f;
        rotation_flag = true;
        Apple_Init_Position = this.transform.position;
        Apple_Status = "Disable";
        Apple_Disable_Fun();
        this.gameObject.transform.localScale = new Vector3(0.2f, 0.2f, 1.0f);

        Apple_Control_Fun(Apple_Status);

    }

    // Update is called once per frame
    void Update()
    {
        Apple_Control_Fun(Apple_Status);
    }
    //void FixedUpdate()
    //{
    //    Apple_Control_Fun(Apple_Status);
    //}

    public void Apple_Control_Fun(string flag)
    {
        switch (flag)
        {

            case "Disable":
                Apple_LifeTime = 0.0f;
                Apple_Disable_Fun();
                Init_Position = this.transform.position;
                //AFS_App.Afs_viewpresenter.ControlFootSideIndicator(false, "right");
                break;
            case "Growing": //replaced by animation
                Apple_LifeTime += Time.deltaTime;
                Apple_Growing_Fun();
                Apple_Blinking(AFS_App.Afs_model.AppleBlinkingActivated, 0.3f);
                AFS_App.Afs_viewpresenter.ControlFootSideIndicator(AFS_App.Afs_model.FootIndicatorActivated, (AFS_App.Afs_model.Falled_Apple_Num % 2) != 0 ? "left" : "right");
                break;
            case "Falling":
                Apple_LifeTime += Time.deltaTime;
                Apple_Falling_Fun(-0.005f);
                Apple_Blinking(false, 0);
                AFS_App.Afs_viewpresenter.ControlFootSideIndicator(AFS_App.Afs_model.FootIndicatorActivated, (AFS_App.Afs_model.Falled_Apple_Num % 2) != 0 ? "left" : "right");
                break;
            case "Catched":
                //Apple_LifeTime += Time.deltaTime;
                Apple_StayinCar_Fun();
                AFS_App.Afs_viewpresenter.ControlFootSideIndicator(false, "right");
                break;
            case "Destroyed":
                break;
            default:
               break;

        }
        ////Debug.Log("apple: " + this.gameObject.name + " state is" + flag + " gravityScale: " + Rid_Apple.gravityScale + " mass: " + Rid_Apple.mass);

    }

    private void Apple_Disable_Fun()
    {
        this.transform.localScale = new Vector3(APPLE_START_SCALE, APPLE_START_SCALE, 1.0f);
        Apple_Disable_Time += Time.deltaTime;
        Rid_Apple.gravityScale = 0.0f;
        Rid_Apple.mass = 0.0f;
    }

    //______________________________________________________________________________
    float rotation_angel = 0.0f;
    bool rotation_flag = true;

    private void Apple_Growing_Fun()
    {
        Rid_Apple.mass = 0.0f;

        float right_shake_max_angle = 25.0f;
        float left_shake_max_angle = -25.0f;

        ////first calculate the time duration during the apple falls to the carriage panel.
        //if (this.Apple_Num >= 0 && this.Apple_Num < AFS_App.Afs_model.AFS_Scoredata.MissionData_List.Count)
        //{
        //    //Calculate the Apple_Falling_To_CarPanel_Duration time and save to mission data 
        //    Apple_Falling_To_CarPanel_Duration = Math.Sqrt(2.0f * (this.transform.position.y - AFS_App.Afs_model.Carriage_plane.transform.position.y) / (AFS_App.Afs_model.AppleFalling_Speed_Parameter * 9.8f));
        //}
        ////
        //if (Apple_Growing_Time >= AFS_App.Afs_model.EachAppleTaskDurationThreshold - Apple_Falling_To_CarPanel_Duration)
        //{
        //    //Debug.Log(this.gameObject.name.ToString() + "Growing mature at " + Apple_LifeTime);
        //    Apple_Status = "Falling";
        //    //save the parameters into the apple mission data
        //    AFS_App.Afs_model.AFS_Scoredata.MissionData_List[this.Apple_Num].AFS_MissionData_Growing_End(this.Apple_Num, this.Apple_LifeTime, Convert.ToSingle(Apple_Falling_To_CarPanel_Duration));
        //}

        //first calculate the time duration during the apple falls to the carriage panel.
        if (this.Apple_Num >= 0 && this.Apple_Num < AFS_App.Afs_model.AFS_Scoredata.MissionData_List.Count)
        {
            //Calculate the Apple_Falling_To_CarPanel_Duration time and save to mission data 
            Apple_Falling_To_CarPanel_Duration = Math.Sqrt(2.0f * (this.transform.position.y - AFS_App.Afs_model.Carriage_plane.transform.position.y) / (AFS_App.Afs_model.AppleFallingSpeed * 9.8f));
        }
        if (Apple_Growing_Time >= AFS_App.Afs_model.AppleGrowingTimeDuration)
        {
            //Debug.Log(this.gameObject.name.ToString() + "Growing mature at " + Apple_LifeTime);
            Apple_Status = "Falling";
            //save the parameters into the apple mission data
            AFS_App.Afs_model.AFS_Scoredata.MissionData_List[this.Apple_Num].AFS_MissionData_Growing_End(this.Apple_Num, this.Apple_LifeTime, Convert.ToSingle(Apple_Falling_To_CarPanel_Duration));
        }
        else
        {
            Apple_Growing_Time += Time.deltaTime;
            ////Debug.Log(this.gameObject.name.ToString() + "Growing  at " + Apple_LifeTime);
            if (rotation_flag == true)
            {
                if (rotation_angel >= left_shake_max_angle && rotation_angel <= right_shake_max_angle)
                {
                    rotation_angel += Time.deltaTime * 30.0f;
                }
                else if (rotation_angel > right_shake_max_angle)
                {
                    rotation_flag = false;
                    rotation_angel = right_shake_max_angle;
                }
            }
            else
            {
                if (rotation_angel >= left_shake_max_angle && rotation_angel <= right_shake_max_angle)
                {
                    rotation_angel -= Time.deltaTime * 30.0f;
                }
                else if (rotation_angel < left_shake_max_angle)
                {
                    rotation_flag = true;
                    rotation_angel = left_shake_max_angle;
                }
            }
            this.transform.localScale = new Vector3(APPLE_START_SCALE + Apple_Growing_Time / 5.0f * (AFS_App.Afs_model.AppleFinalSize - APPLE_START_SCALE), APPLE_START_SCALE + Apple_Growing_Time / 5.0f * (AFS_App.Afs_model.AppleFinalSize - APPLE_START_SCALE), 1.0f);
            this.transform.rotation = Quaternion.Euler(0, 0, rotation_angel);


            //when falling, save the input data 
            Car_Status = AFS_App.Afs_model.AFS_Scoredata.MissionData_List[this.Apple_Num].AFS_MissionData_Reation_Update(this.Apple_Num, this.Apple_LifeTime, AFS_App.Afs_CarController.Car.transform.position, AFS_App.Afs_model.Apples_List[AFS_App.Afs_model.Falling_Apple_Number].gameObject.transform.position, AFS_App.Afs_model.ReactionPhase1_Percent);

            // check whetehr too long time has been taken to bring the car to the ideal area after the first reaction
            AFS_App.Afs_model.IsReactionTimeOverLimit(this.Apple_Num, this.Apple_LifeTime);
        }

        falledtime = 0.0f;
    }


    //______________________________________________________________________________
    private void Apple_Falling_Fun(float speed)
    {
        Rigidbody2D Rid_Apple = this.GetComponent<Rigidbody2D>();
        Rid_Apple.mass = APPLE_FALLING_MASS;
        Rid_Apple.gravityScale = AFS_App.Afs_model.AppleFallingSpeed;
        //  Rid_Apple.AddForce(new Vector2(0.0f, speed));
        //Animator Apple_Ani_Controller = this.GetComponent<Animator>();
        //Apple_Ani_Controller.SetInteger("Status", 2);
        this.gameObject.transform.localScale = new Vector3(AFS_App.Afs_model.AppleFinalSize, AFS_App.Afs_model.AppleFinalSize, 1.0f);
        float Speed = Rid_Apple.velocity.magnitude;
        falledtime += Time.deltaTime;

        //when falling, save the input data 
        Car_Status = AFS_App.Afs_model.AFS_Scoredata.MissionData_List[this.Apple_Num].AFS_MissionData_Reation_Update(this.Apple_Num, this.Apple_LifeTime, AFS_App.Afs_CarController.Car.transform.position, AFS_App.Afs_model.Apples_List[AFS_App.Afs_model.Falling_Apple_Number].gameObject.transform.position, AFS_App.Afs_model.ReactionPhase1_Percent);

        // check whetehr too long time has been taken to bring the car to the ideal area after the first reaction
        AFS_App.Afs_model.IsReactionTimeOverLimit(this.Apple_Num, this.Apple_LifeTime);
    }


    private void Apple_StayinCar_Fun()
    {
        this.gameObject.transform.localScale = new Vector3(AFS_App.Afs_model.AppleFinalSize, AFS_App.Afs_model.AppleFinalSize, 1.0f);
        if (Apple_Catched_Time < 0.3f)
        {
            //this.gameObject.SetActive(false);

            Rigidbody2D Rid_Apple = this.GetComponent<Rigidbody2D>();
            Rid_Apple.mass = APPLE_FALLING_MASS;
            Rid_Apple.gravityScale = AFS_App.Afs_model.AppleFallingSpeed;
            Rid_Apple.AddForce(new Vector2(0.0f, 0.0f));
            Apple_Catched_Time += Time.deltaTime;
        }
        else
        {
            Apple_Destroy(0.0f);
            //this.gameObject.SetActive(false);
            //Init_Position.z = 500.0f;
            //this.gameObject.transform.position = Init_Position;
        }
        Animator Apple_Ani_Controller = this.GetComponent<Animator>();
        //Apple_Ani_Controller.SetInteger("Status", 3);
    }
    private void Apple_Destroy(float delay)
    {
        Animator Apple_Ani_Controller = this.GetComponent<Animator>();
        //Apple_Ani_Controller.SetInteger("Status", 4);
        Destroy(this.gameObject, delay);
        this.Apple_Status = "Destroyed";
        Rid_Apple.gravityScale = 0.0f;
        Rid_Apple.mass = 0.0f;
        AFS_App.Afs_model.AFS_Scoredata.MissionData_List[this.Apple_Num].AFS_MissionData_Destroy_fun(this.Apple_Status);
        //
        AFS_App.Afs_model.GameStatus = "Reset";
        AFS_App.Afs_model.Apple_Wait_Time = 0.0f;

        if (this.Apple_Num == AFS_App.Afs_model.Apples_Total_SetNumber - 1)
        {
            AFS_App.Afs_controller.OnAllTasksFinished();




        }
    }


    private float blinked_time = 0;
    /// <summary>
    /// make apple blinking to remind the player where the next apple falls
    /// </summary>
    /// <param name="activated">is blinking activated?</param>
    /// <param name="blinking_interval">time interval of blinking</param>
    private void Apple_Blinking(bool activated, float blinking_interval)
    {
        if (activated)
        {
            blinked_time += Time.deltaTime;
            if (blinked_time> blinking_interval)
            {
                blinked_time = 0;
                if (this.gameObject.GetComponent<SpriteRenderer>().enabled == true)
                {
                    this.gameObject.GetComponent<SpriteRenderer>().enabled=false;
                } else
                {
                    this.gameObject.GetComponent<SpriteRenderer>().enabled = true;
                }
            }
        } else
        {
            this.gameObject.GetComponent<SpriteRenderer>().enabled = true;
        }
    }


    /// <summary>
    /// fun to return the time when apple first contact with car or ground, which means the start of next apple task´s reaction
    /// </summary>
    /// <returns></returns>
    private float Apple_Falldown_Eventer()
    {
        //save the parameters into the apple mission data
        if (this.Apple_Num >= 0 && this.Apple_Num < AFS_App.Afs_model.AFS_Scoredata.MissionData_List.Count)
        {
            if (this.Apple_Status == "Catched")
            {
                AFS_App.Afs_model.AFS_Scoredata.MissionData_List[this.Apple_Num].AFS_MissionData_Falling_End(this.Apple_Status, this.Apple_Num, this.Apple_LifeTime, true, AFS_App.Afs_model.Threshold_1_ReactionEvaluation, AFS_App.Afs_model.Threshold_2_ReactionEvaluation, AFS_App.Afs_model.Threshold_1_ErrorEvaluation, AFS_App.Afs_model.Threshold_2_ErrorEvaluation, AFS_App.Afs_model.ReactionPhase1_Percent);
                AFS_App.Afs_model.Collect_Apples_Num++;
            }
            else
            {
                AFS_App.Afs_model.AFS_Scoredata.MissionData_List[this.Apple_Num].AFS_MissionData_Falling_End(this.Apple_Status, this.Apple_Num, this.Apple_LifeTime, false, AFS_App.Afs_model.Threshold_1_ReactionEvaluation, AFS_App.Afs_model.Threshold_2_ReactionEvaluation, AFS_App.Afs_model.Threshold_1_ErrorEvaluation, AFS_App.Afs_model.Threshold_2_ErrorEvaluation, AFS_App.Afs_model.ReactionPhase1_Percent);
            }
            AFS_App.Afs_model.UpdateDifficultyLevel(this.Apple_Num, this.Apple_Status == "Catched");
        }

        if ((this.Apple_Num + 1) == AFS_App.Afs_model.Apples_List.Count)
        {
            //all the apples falling down.
            AFS_App.Afs_model.AFS_Scoredata.Apples_Falling_Finish_Flag = true;

        }
        return this.Apple_LifeTime;

    }

    public void OnCollisionEnter2D(Collision2D coll)
    {
        //Debug.Log(this.gameObject.name + "Collision" + coll.gameObject.name);
        if (coll.gameObject.name == "collider inside carriage" && Apple_Status == "Falling")
        {
            //the apple is collised with carriage, it means the user catches the apple
            Apple_Status = "Catched";
            Apple_Falldown_Eventer();
            //Debug.Log(this.gameObject.name.ToString() + "Falling in car at " + Apple_LifeTime + ". Used " + (Apple_LifeTime - Apple_Growing_Time).ToString());
        }
        else if (coll.gameObject.name == "car" && Apple_Status == "Falling")
        {
            //the apple is collised with car, a confirmation of carriage collision is also necessary 
        }
        else if (coll.gameObject.name.Substring(0, 2) == "ap" && Apple_Status == "Falling")
        {
            //apple collided with other apples
        }
        else
        {
            if (Apple_Status == "Falling")
            {
                //Debug.Log(this.gameObject.name.ToString() + "Falling on the ground at " + Apple_LifeTime + ". Used " + (Apple_LifeTime - Apple_Growing_Time).ToString());
                Apple_Falldown_Eventer();
                //this.gameObject.SetActive(false);
                //Init_Position.z = 500.0f;
                //this.gameObject.transform.position = Init_Position;
                Apple_Destroy(1.0f);
                Apple_Status = "Gound";
                ////Debug.Log(this.transform.position.y);
                ////Debug.Log(this.transform.localPosition.y);
            }
        }
    }
    public void OnTriggerEnter2D(Collider2D other)
    {
        ////Debug.Log(this.gameObject.name + "Trigger" + other.gameObject.name + " at time: " + Apple_LifeTime);
        ////Debug.Log(this.gameObject.name.ToString() + "Falling on the ground at " + Apple_LifeTime + ". Used " + (Apple_LifeTime - Apple_Growing_Time).ToString());
        //Apple_Falldown_Eventer();
        ////this.gameObject.SetActive(false);
        ////Init_Position.z = 500.0f;
        ////this.gameObject.transform.position = Init_Position;
        //Apple_Destroy(1.0f);
        //Apple_Status = "Falling on ground!";
    }
    public void Apple_Animation_GrowingFinish_Event()
    {
        Apple_Status = "Falling";
    }
}
