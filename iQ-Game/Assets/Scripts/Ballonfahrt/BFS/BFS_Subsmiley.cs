using System;
using UnityEngine;

public class BFS_Subsmiley : BFS_Element
{
    public SpriteRenderer SpriteRenderer_SubSmiley;
    private int SubSmiley_belonged_Mission;
    private int SubSmiley_In_Mission_No;
    public int SubSmiley_represented_Score;
    private int MainSmiley_MissionsTotalNum;
    private string Smiley_Mission_Name;
    public bool Smiley_Collected_Flag = false;
    public void setBelongedMissionNum(int num) { this.SubSmiley_belonged_Mission = num; }
    public string GetBelongedMissionName() { return SubSmiley_belonged_Mission.ToString(); }

    float RotatedNum_Coin = 0;
    // Use this for initialization
    void Start()
    {
        this.BfsApp = GameObject.FindObjectOfType<BFS_MainAPP>();
        this.MainApp = GameObject.FindObjectOfType<MainApplication>();

        this.SpriteRenderer_SubSmiley = this.gameObject.GetComponentInChildren<SpriteRenderer>();

        this.SpriteRenderer_SubSmiley.enabled = true;
        this.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
        //  this.gameObject.GetComponentInChildren<SpriteRenderer>().enabled = true;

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


    public void SubSmiley_Init(int score)
    {
        if (this.SpriteRenderer_SubSmiley == null)
        {
            //Debug.Log("Sub smiley has no SpriteRenderer");
        }
        else
        {
            this.SpriteRenderer_SubSmiley.enabled = true;
        }
        this.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;

        this.SubSmiley_represented_Score = score;
        Smiley_Collected_Flag = false;
    }

    public void setSubSmileyBelongedMission(int mission, string missionName, int index, int missionsTotalNum)
    {
        this.SubSmiley_belonged_Mission = mission;
        this.SubSmiley_In_Mission_No = index;
        this.MainSmiley_MissionsTotalNum = missionsTotalNum;
        this.Smiley_Mission_Name = missionName;

        //Debug.Log("set mission number to a sub smiley :  " + this.SubSmiley_belonged_Mission);
    }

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


    public void Smiley_Reset_func(int score)
    {
        if (this.SpriteRenderer_SubSmiley == null)
        {
            //Debug.Log("Sub smiley has no SpriteRenderer");
        }
        else
        {
            this.SpriteRenderer_SubSmiley.enabled = true;
        }
        this.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;

        this.SubSmiley_represented_Score = score;
        Smiley_Collected_Flag = false;

    }

    public void OnCollisionEnter2D(Collision2D coll)
    {
        // BFS_MainApp.BFS_model.BFS_Scoredata.BFS_MissionDataList[this.Belonged_MissionNum - 1].Score_iCollectSmiley_Num++;
        // BFS_MainApp.BFS_model.BFS_Scoredata.BFS_Smiley_CollectUpdate();
        //Debug.Log("Collect the " + SubSmiley_In_Mission_No + " st sub smiley belongs to mission " + this.SubSmiley_belonged_Mission + "get score: " + this.SubSmiley_represented_Score);
        //  Destroy(this.gameObject);

    }
    public void OnCollisionExit2D(Collision2D coll)
    {

    }


    void OnTriggerEnter2D(Collider2D other)
    {
        //this.gameObject.GetComponentInChildren<SpriteRenderer>().enabled = false;
        if (Smiley_Collected_Flag == false)
        {
            try
            {
                BfsApp.Controller.OnSmileyCollected(this.SubSmiley_represented_Score);

                if (this.SubSmiley_belonged_Mission > 0 && this.SubSmiley_belonged_Mission <= MainSmiley_MissionsTotalNum)
                {
                    float distanceX = other.gameObject.transform.position.x - this.gameObject.transform.position.x;
                    float distanceY = other.gameObject.transform.position.y - this.gameObject.transform.position.y;
                    //Debug.Log(this.gameObject.name + " to  " + other.gameObject.name + "  distance x: " + distanceX + "  distance y:  " + distanceY);
                    float distance = Mathf.Sqrt(distanceX * distanceX + distanceY * distanceY);
                    //Debug.Log("distance " + distance);
                    BfsApp.Model.bfs_data.BFS_Data_Mission_Sub_Smiley_Collected(Smiley_Mission_Name, SubSmiley_In_Mission_No, distanceX, distanceY);

                }

                //BFS_MainApp.BFS_model.BFS_Scoredata.BFS_SmileyMissionDataList[this.MainSmiley_belonged_Mission - 1].BFS_SmileyMissionData_success_Update(this.MainSmiley_belonged_Mission, this.MainSmiley_Successflag);

            }
            catch (Exception exp)
            {
                //Debug.Log(exp);
            }

            Smiley_Collected_Flag = true;
        }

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
