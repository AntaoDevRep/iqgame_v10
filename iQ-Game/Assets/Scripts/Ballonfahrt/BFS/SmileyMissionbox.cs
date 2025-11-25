using UnityEngine;

public class SmileyMissionbox : BFS_Element
{
    private string Mission_Name { set; get; }
    private int Missions_MaxNumber { set; get; }
    private int Mission_Number { set; get; }
    //private float frame_samping_interval = 0.02f;
    //private float frame_timer = 0.0f;
    //private float frame_record_time = 0.0f;
    //private float balloon_pos_x = 0.0f;
    //private float balloon_ideal_pos_y = 0.0f;
    //private float balloon_real_pos_y = 0.0f;

    public Animator Mission_Animator;

    private void Start()
    {
        this.BfsApp = GameObject.FindObjectOfType<BFS_MainAPP>();
        this.MainApp = GameObject.FindObjectOfType<MainApplication>();

    }

    // Update is called once per frame
    void Update()
    {
    }

    /// <summary>
    /// A method to initialize the variables. Normally, this method will be referenced in the initialization or restarting of skylines.  
    /// </summary>
    /// <param name="mission_number">the number of the related mission</param>
    /// <param name="mission_name">the name of related mission</param>
    /// <param name="missions_maxnum">the total number of missions</param>
    public void SmileyMissionbox_Init(int mission_number, string mission_name, int missions_maxnum)
    {
        this.Mission_Name = mission_name;
        this.Mission_Number = mission_number;
        this.Missions_MaxNumber = missions_maxnum;
        if (Mission_Animator != null)
        {
            Mission_Animator.SetBool("a", false);
        }
        else
        {
            //Debug.Log(this.Mission_Name + " has no Animator.");
        }
    }

    /// <summary>
    /// Unity default event function which occurs when the other object enters into the BoxCollider2D of SmileyMissionbox.
    /// This event function is used to update the smiley mission number automatically...
    /// </summary>
    /// <param name="other">the entered gameobject</param>
    void OnTriggerEnter2D(Collider2D other)
    {
        //start of one smiley mission
        //frame_record_time = 0.0f;
        BfsApp.Controller.SmileyMissionNum = this.Mission_Number;

        if (Mission_Animator != null)
        {
            Mission_Animator.SetBool("a", true);
        }
        else
        {
            //Debug.Log(this.Mission_Name + " has no Animator.");
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        ////duration of one smiley mission
        //frame_record_time += Time.deltaTime;
        //if (frame_timer < frame_samping_interval)
        //{
        //    frame_timer += Time.deltaTime;
        //}
        //else
        //{

        //    BFS_MainApp.BFS_model.bfs_data.BFS_Data_Mission_Framedata_Update(Mission_Name, frame_record_time, balloon_pos_x, balloon_ideal_pos_y, balloon_real_pos_y);
        //    frame_timer = 0.0f;
        //}
    }

    /// <summary>
    /// Unity default event function which occurs when the other object goes out of the BoxCollider2D of SmileyMissionbox.
    /// This event function is used to check the end of skyline automatically...
    /// </summary>
    /// <param name="other"></param>
    void OnTriggerExit2D(Collider2D other)
    {
        //end of one smiley mission
        if (this.Mission_Number == this.Missions_MaxNumber)
        {
            BfsApp.Controller.SmileyMissionNum = -1;//Show the end of the game
        }

        BfsApp.Controller.OnTaskPassed(this.Mission_Number, this.Mission_Name);

        //if the last mission is still not finished, the speed of balloon will be updated according to the player´s performance dynamically.
        //Disable the speed change in order to compare the results.
        //if (this.Mission_Number > 0 && this.Mission_Number <= this.Missions_MaxNumber)
        //{
        //    //save the result to the BFS_Zusammenfassung
        //    //return true: increaase the balloon speed due to the collected smiley num
        //    //return false: set the balloon speed as default
        //    BFS_MainApp.BFS_model.BFS_settingdata.BFS_Settingdata_Speed_Update(BFS_MainApp.BFS_model.bfs_data.BFS_Data_Mission_Result_Checking(this.Mission_Name, BFS_MainApp.BFS_model.bfs_data.bfsGameData.totalRestarts));
        //}

        //enable the dynamically speed in the real test
    }





}
