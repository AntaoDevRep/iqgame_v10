using System.Collections.Generic;
using UnityEngine;

namespace Score
{
    public class BFS_MissionData
    {
        public int Score_iMissionNum { set; get; }
        public int Score_iPressureLevel { set; get; }
        public int Score_iCollectSmiley_Num { set; get; }
        public int Score_iSmiley_Max_Num { set; get; }
        public bool Score_bResult { set; get; }

        public int Score_iResetNum { set; get; }

        public int Score_iCollisionNum { set; get; }


        public List<float> SList_Timeline = new List<float>();
        public List<float> SList_IdealPos = new List<float>();
        public List<float> SList_RealPos = new List<float>();

        public List<float> GetSList_Timeline { get { return this.SList_Timeline; } }
        public List<float> GetSList_IdealPos { get { return this.SList_IdealPos; } }
        public List<float> GetSList_RealPos { get { return this.SList_RealPos; } }


        public Vector3 Ballon_Enter_Position = new Vector3();

        public Vector3 Ballon_Exit_Position = new Vector3();

        public void Mission_Enter_Fun(int MissionNum, Vector3 ballon_enter_pos, int tasklevel, int smiley_maxnum)
        {
            this.Score_iMissionNum = MissionNum;
            this.Ballon_Enter_Position = ballon_enter_pos;
            this.Score_iSmiley_Max_Num = smiley_maxnum;
            this.Score_iPressureLevel = tasklevel;
            this.Score_bResult = false;
            this.Score_iCollisionNum = 0;
            SList_Timeline = new List<float>();
            SList_IdealPos = new List<float>();
            SList_RealPos = new List<float>();
        }

        public void Mission_Exit_Fun(int MissionNum, Vector3 ballon_exit_pos)
        {
            if (this.Score_iMissionNum == MissionNum)
            {
                this.Ballon_Exit_Position = ballon_exit_pos;
                this.Score_bResult = true;
            }
            else
            {
                //wrong input mission num
                //Debug.Log("wrong input mission num.");
            }

        }

        public void Mission_Ideal_RealPos_Record_Update(float frame, float ideal_pos, float real_pos)
        {
            SList_Timeline.Add(frame);
            SList_IdealPos.Add(ideal_pos);
            SList_RealPos.Add(real_pos);
        }

    }



    public class BFS_SmileyMissionData
    {
        public string Smiley_Mission_Name { set; get; }
        public int Smiley_Mission_Number { set; get; }
        public int Smiley_Mission_Pressure_Level { set; get; }
        public bool Smiley_Mission_Success_flag { set; get; }
        public bool Smiley_Mission_FootArea { set; get; }


        public BFS_SmileyMissionData()
        {

            this.Smiley_Mission_Number = 0;
            this.Smiley_Mission_Pressure_Level = 0;
            this.Smiley_Mission_Success_flag = false;
        }

        public void BFS_SmileyMissionData_Init(int number)
        {
            this.Smiley_Mission_Number = number + 1;
            this.Smiley_Mission_Name = this.Smiley_Mission_Number.ToString();

            switch (number)
            {
                case 1:
                case 3:
                case 5:
                case 7:
                case 9:
                case 11:
                    this.Smiley_Mission_Pressure_Level = 1;
                    break;
                case 0:
                case 2:
                case 6:
                case 8:
                    this.Smiley_Mission_Pressure_Level = 2;
                    break;
                case 4:
                case 10:
                    this.Smiley_Mission_Pressure_Level = 3;
                    break;
                default: break;
            }
        }

        public void BFS_SmileyMissionData_success_Update(int number, bool flag)
        {
            if (this.Smiley_Mission_Number == number)
            {
                this.Smiley_Mission_Success_flag = flag;
            }

        }



    }

    public class BFS_Collision_LearningData
    {
        public string Mission_Name { set; get; }
        public int Mission_Number { set; get; }
        public List<bool> Smiley_Mission_Learning_flag = new List<bool>();
        public int Smiley_Mission_Pressure_Level { set; get; }

        public BFS_Collision_LearningData()
        {
            this.Mission_Number = 0;
            this.Smiley_Mission_Pressure_Level = 0;
            this.Smiley_Mission_Learning_flag = new List<bool>();
        }

        public void BFS_Collision_LearningData_Init(int number)
        {
            this.Mission_Number = number + 1;
            this.Mission_Name =  this.Mission_Number.ToString();

            switch (number)
            {
                case 1:
                case 3:
                case 5:
                case 7:
                case 9:
                case 11:
                    this.Smiley_Mission_Pressure_Level = 1;
                    break;
                case 0:
                case 2:
                case 6:
                case 8:
                    this.Smiley_Mission_Pressure_Level = 2;
                    break;
                case 4:
                case 10:
                    this.Smiley_Mission_Pressure_Level = 3;
                    break;
                default: break;
            }
        }

        public void BFS_SmileyMissionData_Learning_Update(int number, bool flag)
        {
            if (this.Mission_Number == number)
            {
                this.Smiley_Mission_Learning_flag.Add(flag);

            }
        }

    }
}


public class Foottypes
{
    public const string Right = "right";
    public const string Left = "left";
}

public class BFS_Missions_Name
{
    public const string m1 = "V1B1A1";
    public const string m2 = "V1B1A2";
    public const string m3 = "V1B1A3";
    public const string m4 = "V1B1A4";
    public const string m5 = "V1B1A5";
    public const string m6 = "V1B1A6";
    public const string m7 = "V1B1A7";
    public const string m8 = "V1B1A8";
    public const string m9 = "V1B1A9";
    public const string m10 = "V1B1A10";
    public const string m11 = "V1B1A11";
    public const string m12 = "V1B1A12";
}


