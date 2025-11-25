using System.Collections.Generic;
using UnityEngine;

namespace Score
{
    public class AFS_MissionData
    {
        public int Score_Apple_Num { set; get; }
        public string Apple_Status { set; get; }
        public float Apple_Growing_Start_Time { set; get; }
        public float Score_Apple_Growing_End_Time { set; get; }

        public float TotalStartTime { set; get; } // the totally start time between different tasks

        public float Mission_Start_Time { set; get; }     //the time when user starts to concentrate on this apple, before this time user was busy with catching the prevoius apple 
        public string Score_S_Tasktype { set; get; }  //left move or right move?
        //public float S_Reaction_Start_Time { set; get; }  //the same with Mission_Start_Time, but minus the Mission_Start_Time, so it is alwazys 0
        public float Score_First_ReationTime { set; get; }//the reaction  time when car moves ?% of whole distance
        public float Score_Match_Target_Time { set; get; }    //the time when the user controls the car arriving into the right area which can catch the falling apple
        public float Score_Match_Target_Max_Time { set; get; }//the time when the apple falling to the Horizontal plane of the car. After this time point, it´s impossible to catch the apple any more. so it is max match time   
        public float Match_Target_Min_Time { set; get; }//the time when the car arrives into the right area with the maximal speed, which means no reaction is included. So it´s a ideal time.
        public float Score_Apple_Falling_End_Time { set; get; }

        public float Score_Full_Reaction_Time { set; get; }    //the time when the user makes the right reaction  time when car moved the whole distance
        public int Score_Match_ErrorNum { set; get; }       //the number which the car runs out of the right area after first time entered into the area.



        public int _iDruck { set; get; }
        public string Score_sDruck { set; get; }

        public float Score_fDruckHaltenszeit { set; get; }
        public float Score_fDruckHaltenspercent { set; get; }
        public bool Score_bDruckHalten { set; get; }
        public float Score_fDruckHaltenPTI { set; get; }

        private List<double> carriageXPositionArray { set; get; }
        public double ScoreStandardDeviationInIdealArea { set; get; }

        public float ScoreOverIdealPressureTime { set; get; }
        public float ScoreUnderIdealPressureTime { set; get; }

        public float Score_fRichtung { set; get; }
        public bool Score_bRichtung { set; get; }

        public float Score_fReaktionszeit { set; get; }
        public bool Score_bReaktionszeit { set; get; }

        public bool Score_bApfelgefangen { set; get; }

        public bool Score_bKoordination { set; get; }
        public float Score_fErgebnis { set; get; }
        public bool Score_bErgebnis { set; get; }

        public Vector3 TargetAppleLocation { set; get; }

        //parameters about car position
        public float Score_Car_StartPosition_X { set; get; }
        public float Score_Car_TargetPosition_X { set; get; }
        public float Car_TargetPosition_LeftEdge_X { set; get; }
        public float Car_TargetPosition_RightEdge_X { set; get; }

        //list data
        public List<float> GetSList_Timeline { set; get; }
        public List<Vector3> GetSList_AppleRoute { set; get; }  //x,y,z of apple
        public List<Vector3> GetSList_Carroute { set; get; }    //x,y,z of car


        private bool error_recorded_flag = false;
        private float Positionsave_Interval = 0.0f;

        public AFS_MissionData()
        {

        }

        public void AFS_MissionData_Init(int apple_num, float growing_start_time)
        {
            this.Score_Apple_Num = apple_num;
            this.Apple_Growing_Start_Time = growing_start_time;
            this.Score_Apple_Growing_End_Time = 0.0f;
            this.Score_Apple_Falling_End_Time = 0.0f;
            this.Score_Full_Reaction_Time = 0.0f;
            this.Score_First_ReationTime = 0.0f;
            this.Score_Match_Target_Time = 0.0f;
            this.Score_Match_Target_Max_Time = 0.0f;
            this.Match_Target_Min_Time = 0.0f;
            this.Score_Match_ErrorNum = 0;
            this._iDruck = 0;
            this.GetSList_Timeline = new List<float>();
            this.GetSList_AppleRoute = new List<Vector3>();
            this.GetSList_Carroute = new List<Vector3>();
            this.ScoreOverIdealPressureTime = 0.0f;
            this.ScoreUnderIdealPressureTime = 0.0f;
            this.Score_fDruckHaltenPTI = 0.0f;
            this.carriageXPositionArray = new List<double>();
            this.ScoreStandardDeviationInIdealArea = -1.0f;

        }

        public void AFS_MissionData_Growing_End(int apple_num, float growing_end_time, float expectedfallingtime)
        {
            if (this.Score_Apple_Num == apple_num)
            {
                //right input
                this.Score_Apple_Growing_End_Time = growing_end_time;
                this.Score_Match_Target_Max_Time = growing_end_time + expectedfallingtime - this.Mission_Start_Time;
                ////Debug.Log("apple" + this.Score_Apple_Num + "Growing end at" + this.Score_Apple_Growing_End_Time + ", be saved in " + this.ToString());
                ////Debug.Log("apple" + this.Score_Apple_Num + "expected falling duration is " + this.Score_Match_Target_Max_Time.ToString());
            }
            else
            {
                //wrong input
                ////Debug.Log("apple" + this.Score_Apple_Num + "receives the wrong input of Growing end time: " + this.Score_Apple_Growing_End_Time + ", can not be saved in " + this.ToString());
            }
        }



        public void AfsMissionStart(float totalStartTime, int apple_num, float reaction_start_time, float car_start_x, Vector3 applePos, float car_x_width, float Carspeed_Unit)
        {
            if (this.Score_Apple_Num == apple_num)
            {
                this.TotalStartTime = totalStartTime;
                this.TargetAppleLocation = applePos;
                //right input
                this.Mission_Start_Time = reaction_start_time;
                this.Score_Car_StartPosition_X = car_start_x;
                this.Score_Car_TargetPosition_X = applePos.x;
                this.Match_Target_Min_Time = (Mathf.Abs(Score_Car_StartPosition_X - Score_Car_TargetPosition_X)) / Carspeed_Unit * 0.02f;
                this.Car_TargetPosition_LeftEdge_X = applePos.x - 0.5f * car_x_width;
                this.Car_TargetPosition_RightEdge_X = applePos.x + 0.5f * car_x_width;
                if (this.Score_Car_StartPosition_X > this.Score_Car_TargetPosition_X)
                {
                    this.Score_S_Tasktype = "left";
                }
                else
                {
                    this.Score_S_Tasktype = "right";
                }

                if (Mathf.Abs(Score_Car_StartPosition_X - Score_Car_TargetPosition_X) <= 0.7f)
                {
                    this._iDruck = 0;
                    this.Score_sDruck = "null D.";
                }
                else if (Mathf.Abs(Score_Car_StartPosition_X - Score_Car_TargetPosition_X) > 0.7f && Mathf.Abs(Score_Car_StartPosition_X - Score_Car_TargetPosition_X) <= 2.9f)
                {
                    this._iDruck = 1;
                    this.Score_sDruck = "leichter D.";
                }
                else if (Mathf.Abs(Score_Car_StartPosition_X - Score_Car_TargetPosition_X) > 2.9f && Mathf.Abs(Score_Car_StartPosition_X - Score_Car_TargetPosition_X) <= 5.1f)
                {
                    this._iDruck = 2;
                    this.Score_sDruck = "maessiger D.";
                }
                else
                {
                    this._iDruck = 3;
                    this.Score_sDruck = "hoher D.";
                }




                ////Debug.Log("apple" + this.Score_Apple_Num + "reacted at" + reaction_start_time + ", be saved in " + this.ToString());
            }
            else
            {
                //wrong input
                ////Debug.Log("apple" + this.Score_Apple_Num + "receives the wrong input of reaction start time: " + reaction_start_time + ", can not be saved in " + this.ToString());
            }
        }

        public string AFS_MissionData_Reation_Update(int apple_num, float reaction_update_time, Vector3 CarPosition, Vector3 ApplePosition, float reaction_phase1_percent)
        {
            string carStatus = "Reacting";
            if (this.Score_Apple_Num == apple_num)
            {
                if (Positionsave_Interval >= 0.2f)
                {
                    this.GetSList_Timeline.Add(reaction_update_time - Mission_Start_Time);
                    this.GetSList_AppleRoute.Add(ApplePosition);
                    this.GetSList_Carroute.Add(CarPosition);
                    Positionsave_Interval = 0.0f;
                }
                else
                {
                    Positionsave_Interval += Time.deltaTime;
                }
                //check the full reaction (car moves into the target zone/band)
                if (this.Score_Match_Target_Time == 0.0f)
                {
                    if (CarPosition.x > this.Car_TargetPosition_LeftEdge_X && CarPosition.x < this.Car_TargetPosition_RightEdge_X)
                    {
                        this.Score_Match_Target_Time = reaction_update_time - Mission_Start_Time;
                        this.Score_Full_Reaction_Time = reaction_update_time - Mission_Start_Time;
                        this.ScoreOverIdealPressureTime = 0.0f;
                        this.ScoreUnderIdealPressureTime = 0.0f;

                        //////Debug.Log("apple test fristly matches at " + this.Score_Match_Target_Time);
                        carStatus = "Matched";
                    }
                }
                //check the first reaction (car moves more than 10% of the target distance)
                if (this.Score_Full_Reaction_Time == 0.0f && this.Score_First_ReationTime == 0.0f)
                {
                    if ((Mathf.Abs(CarPosition.x - this.Score_Car_StartPosition_X)) / (Mathf.Abs(this.Score_Car_TargetPosition_X - this.Score_Car_StartPosition_X)) > reaction_phase1_percent)
                    {
                        this.Score_First_ReationTime = reaction_update_time - this.Mission_Start_Time;
                        //////Debug.Log("apple test reactes at " + this.Score_First_ReationTime);
                        carStatus = "Reacted";
                    }
                }
                //check the errors
                if (this.Score_Match_Target_Time != 0.0f)
                {

                    if (error_recorded_flag == false && (CarPosition.x > this.Car_TargetPosition_RightEdge_X || CarPosition.x < this.Car_TargetPosition_LeftEdge_X))
                    {
                        this.Score_Match_ErrorNum++;
                        error_recorded_flag = true;
                        //////Debug.Log("apple test error registers during halten  " + this.Score_fDruckHaltenszeit);
                    }
                    else if (error_recorded_flag == true && (CarPosition.x <= this.Car_TargetPosition_RightEdge_X && CarPosition.x >= this.Car_TargetPosition_LeftEdge_X))
                    {
                        error_recorded_flag = false;
                    }
                    // save the time of error and right keeping phases
                    if (this.Score_S_Tasktype.Equals("left"))
                    {
                        if (CarPosition.x < this.Car_TargetPosition_LeftEdge_X)
                        {
                            carStatus = "Over_Ideal_Pre";
                            // too left 
                            this.ScoreOverIdealPressureTime += Time.deltaTime;
                            //////Debug.Log("apple test over ideal area  " + this.ScoreOverIdealPressureTime);
                        }
                        else if (CarPosition.x > this.Car_TargetPosition_RightEdge_X)
                        {
                            carStatus = "Below_Ideal_Pre";
                            // too right
                            this.ScoreUnderIdealPressureTime += Time.deltaTime;
                            //////Debug.Log("apple test under ideal area  " + this.ScoreUnderIdealPressureTime);
                        }
                        else
                        {
                            carStatus = "Ideal_Pressure";
                            //the car stays in the waiting area
                            Score_fDruckHaltenszeit += Time.deltaTime;
                            //////Debug.Log("apple test stays ideal area  " + this.Score_fDruckHaltenszeit);
                            this.Score_fDruckHaltenPTI += Mathf.Abs(CarPosition.x - ApplePosition.x) * Time.deltaTime;
                        }
                    }
                    else if (this.Score_S_Tasktype.Equals("right"))
                    {
                        if (CarPosition.x < this.Car_TargetPosition_LeftEdge_X)
                        {
                            carStatus = "Below_Ideal_Pre";
                            // too left 
                            this.ScoreUnderIdealPressureTime += Time.deltaTime;
                            //////Debug.Log("apple test under ideal area  " + this.ScoreUnderIdealPressureTime);
                        }
                        else if (CarPosition.x > this.Car_TargetPosition_RightEdge_X)
                        {
                            carStatus = "Over_Ideal_Pre";
                            // too right
                            this.ScoreOverIdealPressureTime += Time.deltaTime;
                            //////Debug.Log("apple test over ideal area  " + this.ScoreOverIdealPressureTime);
                        }
                        else
                        {
                            carStatus = "Ideal_Pressure";
                            //the car stays in the waiting area
                            Score_fDruckHaltenszeit += Time.deltaTime;
                            //////Debug.Log("apple test stays ideal area  " + this.Score_fDruckHaltenszeit);
                            this.Score_fDruckHaltenPTI += Mathf.Abs(CarPosition.x - ApplePosition.x) * Time.deltaTime;
                        }
                    }

                    //if (CarPosition.x > this.Car_TargetPosition_LeftEdge_X)
                    //{
                    //    Score_fDruckHaltenszeit += Time.deltaTime;
                    //}
                    this.carriageXPositionArray.Add(CarPosition.x);
                }
            }
            return carStatus;
        }

        public bool IsReactionTimeOverLimit(int apple_num, float reaction_update_time)
        {
            if (this.Score_Apple_Num == apple_num)
            {
                if (this.Score_First_ReationTime >0 && this.Score_Full_Reaction_Time==0 && (reaction_update_time - Mission_Start_Time > 2.0f))
                {
                    return true;
                }
            }
            return false;
        }


        public void AFS_MissionData_Falling_End(string status, int apple_num, float falling_end_time, bool result, float reaction_thresold_1, float reaction_thresold_2, float error_thresold_1, float error_thresold_2, float reaction_phase1_percent)
        {
            if (this.Score_Apple_Num == apple_num)
            {
                this.Apple_Status = status;
                //right input
                this.Score_Apple_Falling_End_Time = falling_end_time;
                //calculate the halten ergebnis
                //////Debug.Log("Match target time" + this.Score_Match_Target_Time);
                //////Debug.Log("Druck helten zeit :" + this.Score_fDruckHaltenszeit + " / " + (this.Score_Match_Target_Max_Time - this.Score_Match_Target_Time));
                Score_fDruckHaltenspercent = this.Score_fDruckHaltenszeit > (this.Score_Match_Target_Max_Time - this.Score_Match_Target_Time) ? 100.0f : this.Score_fDruckHaltenszeit / (this.Score_Match_Target_Max_Time - this.Score_Match_Target_Time) * 100.0f;
                //////Debug.Log("Score_fDruckHaltenspercent" + this.Score_fDruckHaltenspercent);
                //////Debug.Log("Druck helten zeit :" + this.Score_fDruckHaltenszeit + " / " + (this.Score_Apple_Falling_End_Time - this.Score_Match_Target_Time));
                if (Score_fDruckHaltenspercent > 50.0f)
                {
                    Score_bDruckHalten = true;
                }
                else
                {
                    Score_bDruckHalten = false;
                }

                //calculate the Score_bRichtung
                if (this.Score_Match_Target_Time > 0.0f)
                {
                    this.Score_fRichtung = this.Score_Match_Target_Time;
                    this.Score_bRichtung = true;
                }
                else
                {
                    this.Score_fRichtung = this.Score_Match_Target_Time;
                    this.Score_bRichtung = false;
                }
                //calculate the Score_bReaktionszeit
                if (this.Score_First_ReationTime != 0 && this.Score_Full_Reaction_Time != 0)
                {
                    float firstreaction_percent = this.Score_First_ReationTime / this.Score_Match_Target_Max_Time;
                    if (firstreaction_percent < reaction_thresold_1)
                    {
                        this.Score_bReaktionszeit = true;//good
                        this.Score_fReaktionszeit = this.Score_First_ReationTime;
                    }
                    else
                    {
                        this.Score_fReaktionszeit = this.Score_First_ReationTime;
                        this.Score_bReaktionszeit = false;//bad
                    }
                }
                else
                {
                    this.Score_fReaktionszeit = this.Score_First_ReationTime;
                    this.Score_bReaktionszeit = false;//bad
                }

                //calculate the Score_bApfelgefangen
                this.Score_bApfelgefangen = result;

                //calculate the coordination
                if (this.Score_Match_ErrorNum < error_thresold_1/* && this.S_bMission_Reaktion == true*/)
                {
                    this.Score_bKoordination = true;//good
                }
                else
                {
                    this.Score_bKoordination = false;//bad
                }
                //////Debug.Log("apple" + this.Score_Apple_Num + "falling end at" + this.Score_Apple_Falling_End_Time + ", be saved in " + this.ToString());

                //07.11.2016 change it to Ergebnis der Aufgabe: =Apfelgefangen
                //this.Score_fErgebnis = (this.Score_bReaktionszeit == true ? 0.25f : 0.0f) + (this.Score_bRichtung == true ? 0.25f : 0.0f) + (this.Score_bApfelgefangen == true ? 0.5f : 0.0f);
                //this.Score_bErgebnis = this.Score_fErgebnis >= 0.75f ? true : false;
                this.Score_bErgebnis = this.Score_bApfelgefangen;

                this.Score_bKoordination = this.Score_bErgebnis;

                if (carriageXPositionArray.Count > 0)
                {
                    this.ScoreStandardDeviationInIdealArea = CalculateStdDev(carriageXPositionArray);
                }
                else
                {
                    this.ScoreStandardDeviationInIdealArea = -1.0f;
                }
            }
            else
            {
                //wrong input
                //////Debug.Log("apple" + this.Score_Apple_Num + "receives the wrong input of falling end time: " + this.Score_Apple_Falling_End_Time + ", can not be saved in " + this.ToString());
            }
        }


        public void AFS_MissionData_Destroy_fun(string status)
        {
            this.Apple_Status = status;
        }


        public void AFS_MissionData_Car_Apple_Recording(float frame, Vector3 Apple_Pos, Vector3 Car_Pos)
        {
            this.GetSList_Timeline.Add(frame);
            this.GetSList_AppleRoute.Add(Apple_Pos);
            this.GetSList_Carroute.Add(Car_Pos);
        }
        private double CalculateStdDev(List<double> values)
        {
            double avg = 0;
            double sum = 0;
            double dev = 0;
            double ret = 0;
            if (values.Count > 0)
            {
                foreach (double value in values)
                {
                    sum += value;
                }
                avg = sum / values.Count;
                foreach (double value in values)
                {
                    dev += (value - avg) * (value - avg);
                }
                ret = Mathf.Sqrt((float)(dev / values.Count));
            }
            return ret;
        }
    }
}

