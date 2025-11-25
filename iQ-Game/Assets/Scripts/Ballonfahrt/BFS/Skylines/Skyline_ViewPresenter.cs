using System.Collections.Generic;
using UnityEngine;

public class Skyline_ViewPresenter : BFS_Element
{
    public GameObject StartLine;
    public GameObject FinishLine;
    public GameObject Downedge;
    public GameObject Upedge;

    public List<GameObject> Missionboxs_GameObjects;
    public List<GameObject> AllSmileysGameObjects;

    public Vector3[] PerfectPositions; //contains the positions of all the smileys.
    public Vector2[] UpEdge_Positions;
    public Vector2[] DownEdge_Positions;

    private BoxCollider2D StartLineCollider2D;
    private EdgeCollider2D UpEdgeCollider2D;
    private EdgeCollider2D DownEdgeCollider2D;
    private EdgeCollider2D FinishLineCollider2D;

    // Use this for initialization
    void Start()
    {
        this.BfsApp = GameObject.FindObjectOfType<BFS_MainAPP>();
        this.MainApp = GameObject.FindObjectOfType<MainApplication>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    /// <summary>
    /// The following method is used to set the skyline, colliders, smileys and so on before starting the game
    /// </summary>
    public void Set_the_Skyline()
    {
        BfsApp.View.SkylineStartPos = StartLine.transform.position;
        BfsApp.View.SkylineEndPos = FinishLine.transform.position;

        //2. Save the positions of up, down and perfect edges.
        StartLineCollider2D = this.StartLine.GetComponentInChildren<BoxCollider2D>();
        UpEdgeCollider2D = this.Upedge.GetComponentInChildren<EdgeCollider2D>();
        DownEdgeCollider2D = this.Downedge.GetComponentInChildren<EdgeCollider2D>();
        FinishLineCollider2D = this.FinishLine.GetComponentInChildren<EdgeCollider2D>();

        this.UpEdge_Positions = UpEdgeCollider2D.points;
        this.DownEdge_Positions = DownEdgeCollider2D.points;

        StartLineCollider2D.isTrigger = false;
        UpEdgeCollider2D.isTrigger = false;
        DownEdgeCollider2D.isTrigger = false;
        FinishLineCollider2D.isTrigger = false;


        //3. Get the positions of smileys and save the smiley instances in one List: AllSmileys_GameObjects
        BFS_Mainsmiley[] MainSmileys = this.gameObject.GetComponentsInChildren<BFS_Mainsmiley>();
        BFS_Subsmiley[] SubSmileys = this.gameObject.GetComponentsInChildren<BFS_Subsmiley>();
        AllSmileysGameObjects.Clear();
        for (int i = 0; i < MainSmileys.Length; i++)
        {
            AllSmileysGameObjects.Add(MainSmileys[i].gameObject);
        }
        for (int j = 0; j < SubSmileys.Length; j++)
        {
            SubSmileys[j].SubSmiley_Init(1);
            AllSmileysGameObjects.Add(SubSmileys[j].gameObject);
        }

        //BubbleSort the Smileys´ Locations 
        for (int i = AllSmileysGameObjects.Count - 1; i > 0; i--)
        {
            for (int j = 0; j < i; j++)
            {
                if (AllSmileysGameObjects[j].transform.position.x > AllSmileysGameObjects[j + 1].transform.position.x)
                {
                    GameObject Bigger_Smiley = AllSmileysGameObjects[j];
                    AllSmileysGameObjects[j] = AllSmileysGameObjects[j + 1];
                    AllSmileysGameObjects[j + 1] = Bigger_Smiley;
                }
            }
        }
        //Then save the sequenced positions of all the smileys in the "PerfectLine_Positions"
        if (AllSmileysGameObjects == null || AllSmileysGameObjects.Count == 0)
        {
            //Debug.LogError("AllSmileys_GameObjects of " + this.gameObject.name + " is empty!");
        }
        else
        {
            this.PerfectPositions = new Vector3[AllSmileysGameObjects.Count];
            foreach (GameObject Smiley in AllSmileysGameObjects)
            {
                this.PerfectPositions[AllSmileysGameObjects.IndexOf(Smiley)] = Smiley.gameObject.transform.position;
            }
        }

        //3. Set the attributes of smiley.
        if (this.Missionboxs_GameObjects == null || this.Missionboxs_GameObjects.Count == 0)
        {
            //Debug.LogError("MainSmileys_GameObjects of " + this.gameObject.name + " is empty!");
        }
        else if (this.Missionboxs_GameObjects.Count == GetSmileyMissionsNum(BfsApp.Controller.gameLevel))
        {
            /* set the variables in every mission depending on their index of Missionboxs_GameObjects */
            foreach (GameObject SmileyMissionBox in this.Missionboxs_GameObjects)
            {
                //set the mission num starting from 1...
                int mission_num = Missionboxs_GameObjects.IndexOf(SmileyMissionBox) + 1;
                int mission_level = 0;
                //the  mission level is different according to the related mission number.
                if (mission_num > 0 && mission_num <= 6)
                {
                    if (this.Missionboxs_GameObjects.Count == Score.BFS_ConstData.SHORT_VERSION_TASKS_NUM)
                    {
                        if (mission_num == 2 || mission_num == 4 || mission_num == 6)
                        {
                            mission_level = 1;
                        }
                        else if (mission_num == 1 || mission_num == 3 || mission_num == 5)
                        {
                            mission_level = 2;
                        }
                        else
                        {
                            //Debug.LogError("Wrong Mission Number: is" + mission_num);
                            mission_level = 0;

                        }

                    }
                    else
                    {
                        if (mission_num == 2 || mission_num == 4 || mission_num == 6)
                        {
                            mission_level = 1;
                        }
                        else if (mission_num == 1 || mission_num == 3)
                        {
                            mission_level = 2;
                        }
                        else if (mission_num == 5)
                        {
                            mission_level = 3;
                        }
                        else
                        {
                            //Debug.LogError("Wrong Mission Number: is" + mission_num);
                            mission_level = 0;

                        }
                    }


                }
                else if (mission_num > 6 && mission_num <= 12)
                {
                    if (mission_num == 2 || mission_num == 4 || mission_num == 6 || mission_num == 8 || mission_num == 10 || mission_num == 12)
                    {
                        mission_level = 1;
                    }
                    else if (mission_num == 1 || mission_num == 3 || mission_num == 7 || mission_num == 9)
                    {
                        mission_level = 2;
                    }
                    else if (mission_num == 5 || mission_num == 11)
                    {
                        mission_level = 3;
                    }
                    else
                    {
                        //Debug.LogError("Wrong Mission Number: is" + mission_num);
                        mission_level = 0;

                    }
                }
                else if (mission_num > 12 && mission_num <= 24)
                {
                    if (mission_num - 12 == 2 || mission_num - 12 == 4 || mission_num - 12 == 6 || mission_num - 12 == 8 || mission_num - 12 == 10 || mission_num - 12 == 12)
                    {
                        mission_level = 1;
                    }
                    else if (mission_num - 12 == 1 || mission_num - 12 == 3 || mission_num - 12 == 7 || mission_num - 12 == 9)
                    {
                        mission_level = 2;
                    }
                    else if (mission_num - 12 == 5 || mission_num - 12 == 11)
                    {
                        mission_level = 3;
                    }
                    else
                    {
                        //Debug.LogError("Wrong Mission Number: is" + mission_num);
                        mission_level = 0;

                    }
                }
                else if (mission_num > 24 && mission_num <= 36)
                {
                    if (mission_num - 24 == 2 || mission_num - 24 == 4 || mission_num - 24 == 6 || mission_num - 24 == 8 || mission_num - 24 == 10 || mission_num - 24 == 12)
                    {
                        mission_level = 1;
                    }
                    else if (mission_num - 24 == 1 || mission_num - 24 == 3 || mission_num - 24 == 7 || mission_num - 24 == 9)
                    {
                        mission_level = 2;
                    }
                    else if (mission_num - 24 == 5 || mission_num - 24 == 11)
                    {
                        mission_level = 3;
                    }
                    else
                    {
                        //Debug.LogError("Wrong Mission Number: is" + mission_num);
                        mission_level = 0;

                    }
                }
                else
                {
                    //Debug.LogError("Wrong Mission Number: is" + mission_num);

                }
                //After the mission number and level are calculated, initialize the variables in the SmileyMissionbox and BFS_Mainsmiley
                SmileyMissionBox.GetComponent<SmileyMissionbox>().SmileyMissionbox_Init(mission_num, mission_num.ToString(), this.Missionboxs_GameObjects.Count);
                SmileyMissionBox.GetComponentInChildren<BFS_Mainsmiley>().MainSmiley_Init_func(mission_num, this.Missionboxs_GameObjects.Count, 10, mission_level, BfsApp.Model.BFS_settingdata.Getinsole_controlmode());
                int index = 0;
                foreach (BFS_Subsmiley subSmiley in SmileyMissionBox.GetComponentsInChildren<BFS_Subsmiley>())
                {
                    index++;
                    subSmiley.setSubSmileyBelongedMission(mission_num, mission_num.ToString(), index, this.Missionboxs_GameObjects.Count);
                }
            }
        }
        else
        {
            //Debug.LogError("MainSmileys_GameObjects of " + this.gameObject.name + " is abnormal! The main smileys number is " + this.Missionboxs_GameObjects.Count);
        }

    }


    /// <summary>
    /// get the smiley missions number according to the game level
    /// </summary>
    /// <param name="gameLevel"></param>
    /// <returns></returns>
    private int GetSmileyMissionsNum(Game.Level gameLevel)
    {
        int missionsNum = 0;
        switch (gameLevel)
        {
            case Game.Level.shortV:
                missionsNum = Score.BFS_ConstData.SHORT_VERSION_TASKS_NUM;
                break;
            case Game.Level.middleV:
                missionsNum = Score.BFS_ConstData.MIDDLE_VERSION_TASKS_NUM;
                break;
            case Game.Level.longV:
                missionsNum = Score.BFS_ConstData.LONG_VERSION_TASKS_NUM;
                break;
            case Game.Level.extraV:
                missionsNum = Score.BFS_ConstData.EXTRA_VERSION_TASKS_NUM;
                break;
            default:
                //Debug.LogError("wrong game level in BFS_VIEW");
                break;
        }
        return missionsNum;
    }


    /// <summary>
    /// Get the reset position of the ballon after it collised with the obstacles
    /// </summary>
    /// <param name="balloonCollisedPos"></param>
    /// <returns>vector3 reset position </returns>
    public Vector3 GetBalloonResetPos(Vector3 balloonCollisedPos)
    {
        Debug.Log(" try to find a reset position for the collision point: " + balloonCollisedPos);
        Vector3 resetPos = balloonCollisedPos;
        if (PerfectPositions == null || PerfectPositions.Length == 0)
        {
            Debug.LogError("PerfectPositions of the current selected skyline is null ... ");
        }

        if (balloonCollisedPos.x <= PerfectPositions[0].x)
        {
            resetPos.y = PerfectPositions[0].y ;
        } else if (balloonCollisedPos.x >= PerfectPositions[PerfectPositions.Length - 1].x)
        {
            resetPos.y = PerfectPositions[PerfectPositions.Length - 1].y ;
        } else
        {
            for (int i = 0; i < PerfectPositions.Length - 1; i++)
            {
                if ( balloonCollisedPos.x >= PerfectPositions[i].x && balloonCollisedPos.x <= PerfectPositions[i+1].x)
                {
                    resetPos.y = (PerfectPositions[i + 1].y + PerfectPositions[i].y) / 2.0f;
                    Debug.Log("found a reset point between  " + PerfectPositions[i] + "  and  " + PerfectPositions[i + 1] + "  is  " + resetPos);
                }
            }
        }

        return resetPos/* - new Vector3(1.1f, 0, 0)*/;
    }

    /// <summary>
    /// Destroy smileys if they are located before the reset position of the balloon after it collised with obstacles
    /// </summary>
    /// <param name="balloonResetPos"></param>
    public void DestroySmileysAfterReset(Vector3 balloonResetPos)
    {
        if (AllSmileysGameObjects == null || AllSmileysGameObjects.Count == 0)
        {
            Debug.LogError("AllSmileysGameObjects is null in Skyline_ViewPresenter!");
            return;
        }

        foreach(GameObject smiley in AllSmileysGameObjects)
        {
            if (smiley != null && smiley.transform.position.x < balloonResetPos.x)
            {
                Debug.Log("destroy smiley after reset -> " + smiley.transform.position);
                Destroy(smiley);
            }
        }
    }
}
