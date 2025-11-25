using System;
using UnityEngine;

public class BFS_Mainsmiley : BFS_Element
{
    //The mission number of this main smiley
    private int MainSmiley_belonged_Mission;
    //The represented score of this main smiley 
    private int MainSmiley_represented_Score;
    //The required pressure level to collect this main smiley.
    private int MainSmiley_PreLevel;
    //The total number of all the main smiley missions.
    private int MainSmiley_MissionsTotalNum;
    //The mission name of this main smiley
    private string MainSmiley_Mission_Name;
    //A bool value whether this main smiley is collected successfully or not.
    private bool MainSmiley_Successflag;
    //A bool value whether there was restarting or correcting during the mission with this main smiley.
    private bool MainSmiley_LearningFlag;
    //The control foot when he or she collects this smiley.
    private Score.FootArea MainSmiley_controlFoot;
    //A private value to show whether this main smiley is collected or not. 
    //This value is used to make sure this main smiley is only collected and recorded as successfully collected once!!!
    private bool Smiley_Collected_Flag = false;

    //Public Stuff for reference.
    public SpriteRenderer SpriteRenderer_MainSmiley;
    public SmileyMissionbox Smiley_Mission_Box;
    public string GetBelongedMissionNumber() { return MainSmiley_Mission_Name; }

    float RotatedNum_Coin = 0;
    // Use this for initialization
    void Start()
    {
        this.BfsApp = GameObject.FindObjectOfType<BFS_MainAPP>();
        this.MainApp = GameObject.FindObjectOfType<MainApplication>();

        SpriteRenderer_MainSmiley = this.gameObject.GetComponentInChildren<SpriteRenderer>();
        SpriteRenderer_MainSmiley.enabled = true;
        this.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (!MainApp.MyMenuManager.WasPaused)
        {
            if (ShowGetSmiley)
            {
                ShowGetSmileyEffect();
            }
        }
    }


    //void FixUpdate()
    //{
    //    SmileyAutomaticRotation();
    //}


    /// <summary>
    /// deprecated the smiley rotation
    /// </summary>
    public void SmileyAutomaticRotation()
    {
        if (RotatedNum_Coin > 70)
        {
            RotatedNum_Coin = -70;
        }
        else
        {
            RotatedNum_Coin += Time.deltaTime * 20;
        }
        this.transform.rotation = Quaternion.Euler(0, RotatedNum_Coin, 0);
    }


    /// <summary>
    /// Reset/Init method of BFS_Mainsmiley. It inits all the variables in the BFS_Mainsmiley according to the mission number.
    /// </summary>
    /// <param name="belongedmission">the associated mission number</param>
    /// <param name="score">the represented score</param>
    /// <param name="level">the mission required pressure level</param>
    /// <param name="foot">the control foot when he or she plays the game.</param>
    public void MainSmiley_Init_func(int belongedmission, int missionsTotalNum, int score, int level, Score.FootArea foot)
    {
        this.MainSmiley_belonged_Mission = belongedmission;
        this.MainSmiley_represented_Score = score;
        this.MainSmiley_PreLevel = level;
        this.MainSmiley_MissionsTotalNum = missionsTotalNum;
        this.MainSmiley_Mission_Name = belongedmission.ToString();
        this.MainSmiley_controlFoot = foot;
        this.MainSmiley_LearningFlag = false;
        this.MainSmiley_Successflag = false;
        if (SpriteRenderer_MainSmiley == null)
        {
            //Debug.Log("Main smiley has no SpriteRenderer");
        }
        else
        {
            SpriteRenderer_MainSmiley.enabled = true;
        }

        Smiley_Collected_Flag = false;

    }

    public void OnCollisionEnter2D(Collision2D coll)
    {
        // BFS_MainApp.BFS_model.BFS_Scoredata.BFS_MissionDataList[this.Belonged_MissionNum - 1].Score_iCollectSmiley_Num++;
        // BFS_MainApp.BFS_model.BFS_Scoredata.BFS_Smiley_CollectUpdate();
        //Debug.Log("Collect a main smiley belongs to mission " + this.MainSmiley_belonged_Mission + "get score: " + this.MainSmiley_represented_Score);
        // Destroy(this.gameObject);
    }
    public void OnCollisionExit2D(Collision2D coll)
    {

    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (Smiley_Collected_Flag == false)
        {
            //Debug.Log("Collect a main smiley belongs to mission " + this.MainSmiley_belonged_Mission + "get score: " + this.MainSmiley_represented_Score);

            //BFS_MainApp.BFS_model.BFS_Scoredata.BFS_Smiley_ScoreUpdate(this.MainSmiley_represented_Score);

            BfsApp.Controller.OnSmileyCollected(this.MainSmiley_represented_Score);

            //BfsApp.Model.BFS_Scoredata.updateCollectedSmileyScore(this.MainSmiley_represented_Score);

            this.MainSmiley_Successflag = true;

            //Update the result of smiley mission
            try
            {
                if (MainSmiley_belonged_Mission > 0 && MainSmiley_belonged_Mission <= MainSmiley_MissionsTotalNum)
                {
                    BfsApp.Model.bfs_data.BFS_Data_Mission_Result_Update(this.MainSmiley_Mission_Name, true);

                    float distanceX = other.gameObject.transform.position.x - this.gameObject.transform.position.x;
                    float distanceY = other.gameObject.transform.position.y - this.gameObject.transform.position.y;
                    //Debug.Log(this.gameObject.name + " to  " + other.gameObject.name + "  distance x: " + distanceX + "  distance y:  " + distanceY);
                    float distance = Mathf.Sqrt(distanceX * distanceX + distanceY * distanceY);
                    //Debug.Log("distance " + distance);
                    BfsApp.Model.bfs_data.BFS_Data_Mission_Main_Smiley_Collected(this.MainSmiley_Mission_Name, distanceX, distanceY);

                }

                //BFS_MainApp.BFS_model.BFS_Scoredata.BFS_SmileyMissionDataList[this.MainSmiley_belonged_Mission - 1].BFS_SmileyMissionData_success_Update(this.MainSmiley_belonged_Mission, this.MainSmiley_Successflag);

            }
            catch (Exception exp)
            {
                //Debug.Log(exp);
            }

            //Make sure the result is only recorded once...
            Smiley_Collected_Flag = true;

        }

        //SpriteRenderer_MainSmiley.enabled = false;


        ShowGetSmiley = true;
        GetSmileyEffectSpeedX = 2.0f;
        GetSmileyEffectSpeedY = 4.0f;
    }

    void OnTriggerExit2D(Collider2D other)
    {



    }


    public bool ShowGetSmiley = false;
    public float GetSmileyEffectSpeedX;
    public float GetSmileyEffectSpeedY;
    private Vector3 SmileyPos;

    private void ShowGetSmileyEffect()
    {
        SmileyPos = this.gameObject.transform.position;
        Vector3 scale = this.gameObject.transform.localScale;
        if (SmileyPos.y < 4.32f)
        {
            SmileyPos.y += Time.deltaTime * GetSmileyEffectSpeedY;
            SmileyPos.x += Time.deltaTime * GetSmileyEffectSpeedX;
            scale.y -= 0.015f;
            scale.x -= 0.015f;
            this.gameObject.transform.position = SmileyPos;
            this.gameObject.transform.localScale = scale;
        }
        else
        {
            Destroy(this.gameObject);
        }
    }
}
