using System.Collections.Generic;
using UnityEngine;

public class BFS_MissionTrigger : BFS_Element
{

    public BoxCollider2D Mission_BoxCollider2D;
    public BFS_MoveClouds Clouds_Controller;
    public Animator Mission_Animator;


    [SerializeField] //only effect with one line
    private int SmileyMaxNum = 0;
    [SerializeField]
    private BFS_Mainsmiley[] main_smileys;
    [SerializeField]
    private BFS_Subsmiley[] sub_smileys;
    [SerializeField]






    private int[] MissionLevels = { 1, 2, 3, 1, 2, 3 };


    public int MissionNum;
    public int MissionLevel;
    public int Smiley_MaxNum = 9;
    public int Collision_Num = 0;
    public List<GameObject> Smiley_list = new List<GameObject>();

    private float Route_Save_Timer = 0.0f;
    // Use this for initialization
    public int Mission_DifficultyLevel = 0;
    public float Mission_Ballonspeed = 0.0f;


    public bool Mission_Succeed_Flag = true;




    void Start()
    {

    }









    public void Mission_Start(int Missionnum, int Difficluty_Level, int Total_missions_num)
    {
        this.MissionNum = Missionnum; //(1~6)
        Mission_Animator = this.gameObject.GetComponentInChildren<Animator>();
        main_smileys = this.gameObject.GetComponentsInChildren<BFS_Mainsmiley>();
        sub_smileys = this.gameObject.GetComponentsInChildren<BFS_Subsmiley>();
        if (Mission_Animator != null)
        {
            Mission_Animator.SetBool("a", false);
        }
        if (MissionNum == 0) //start mission
        {
            Mission_BoxCollider2D = this.GetComponent<BoxCollider2D>();
            Mission_BoxCollider2D.enabled = false;

        }
        else if (MissionNum == 7) //end mission
        {
            Mission_BoxCollider2D = this.GetComponent<BoxCollider2D>();
            Mission_BoxCollider2D.enabled = false;

        }
        else if (MissionNum >= 1 && MissionNum < 7) //1,2,3,4,5,6
        {
            Mission_BoxCollider2D = this.GetComponent<BoxCollider2D>();
            Mission_BoxCollider2D.enabled = true;
            Mission_BoxCollider2D.isTrigger = true;

            Clouds_Controller = this.GetComponentInChildren<BFS_MoveClouds>();

            MissionLevel = MissionLevels[MissionNum - 1];
            Mission_DifficultyLevel = Difficluty_Level;
        }


    }


    public void Mission_Init()
    {
        int smiley_number, smiley_level;


        //Init or reset the smileys.
        for (int index = 0; index < main_smileys.Length; index++)
        {
            if (index == 0)
            {
                smiley_number = this.MissionNum * 2 - 1;
                smiley_level = this.MissionLevel < 2 ? 2 : this.MissionLevel; //the first smiley: its level is same as the mission level.
            }
            else if (index == 1)
            {
                smiley_number = this.MissionNum * 2;
                smiley_level = 1;                 //the second smiley is always set as the level 1.


            }
            else
            {
                smiley_number = 0;
                smiley_level = 0;
                //Debug.Log("wrong smiley number and level.");

            }
            //     main_smileys[index].Smiley_mission_score_init(this.MissionNum, 10, smiley_level, smiley_number, BFS_MainApp.BFS_model.BFS_settingdata.Getinsole_controlmode());
            //     main_smileys[index].Smiley_Reset_func();

        }

        foreach (BFS_Subsmiley sub_smiley in sub_smileys)
        {
            sub_smiley.setBelongedMissionNum(this.MissionNum);
            sub_smiley.SubSmiley_represented_Score = 1;
            //    sub_smiley.Smiley_Reset_func();
        }
        this.SmileyMaxNum = this.main_smileys.Length + this.sub_smileys.Length;

    }



    public void MissionSetActive(bool activeflag, int level, int Total_missions_num)
    {
        if (activeflag == true)
        {
            //Here all the elements should be initialized.
            if (MissionNum > 0 && MissionNum < Total_missions_num - 1)
            {
                Mission_Init();
            }

        }
        else
        {

        }
    }



    /// <summary>
    /// 
    /// </summary>
    /// <param name="coll"></param>
    public void OnCollisionEnter2D(Collision2D coll)
    {
        //Debug.Log(coll.gameObject.name + " enter collision with " + this.gameObject.name);

    }
    public void OnCollisionExit2D(Collision2D coll)
    {
        //Debug.Log(coll.gameObject.name + " exit collision with " + this.gameObject.name + this.MissionNum);
    }


    public void OnTriggerEnter2D(Collider2D other)
    {
        if (Mission_Animator != null)
        {
            Mission_Animator.SetBool("a", true);
        }

        BfsApp.Controller.SmileyMissionNum = this.MissionNum;
        //Debug.Log(other.gameObject.name + " enter trigger with " + this.gameObject.name + this.MissionNum);


        //if (this.MissionNum != 0 && this.MissionNum != 10)
        //{
        //    BFS_MainApp.BFS_model.BFS_Scoredata.BFS_Mission_Init(this.MissionNum - 1, other.gameObject.transform.position, this.MissionLevel, this.Smiley_MaxNum);
        //}

    }

    public void OnTriggerStay2D(Collider2D other)
    {
        if (this.MissionNum != 0 && this.MissionNum != 10)
        {
            if (Route_Save_Timer >= 1.0f)
            {
                //BFS_MainApp.BFS_model.BFS_Scoredata.BFS_MissionDataList[this.MissionNum - 1].Mission_Ideal_RealPos_Record_Update(BFS_MainApp.MainApp.My_Data_Receiver.iTimeInGame, this.Get_Ideal_Position_Inworldspce(BFS_MainApp.BFS_ballon.gameObject.transform.position).y, BFS_MainApp.BFS_ballon.gameObject.transform.position.y);
                Route_Save_Timer = 0.0f;
            }
            else
            {
                Route_Save_Timer += Time.deltaTime;
            }
        }




        ////Debug.Log(other.gameObject.name + " stay trigger with " + this.gameObject.name);
    }


    public void OnTriggerExit2D(Collider2D other)
    {
        //BFS_MainApp.BFS_Skycontroller.Level_changed_flag = false;

        //Debug.Log(other.gameObject.name + " exit trigger with " + this.gameObject.name + this.MissionNum);

        //if (this.MissionNum != 0 && this.MissionNum != 10)
        //{
        //    BFS_MainApp.BFS_model.BFS_Scoredata.BFS_MissionDataList[this.MissionNum - 1].Mission_Exit_Fun(this.MissionNum - 1, other.gameObject.transform.position);
        //}


        //BFS_MainApp.BFS_Skycontroller.Skyline_Update(BFS_MainApp.BFS_model.CurrentMissionNum, this.Mission_Succeed_Flag); //---


    }

}
