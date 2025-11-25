using System;
using System.Collections.Generic;
using UnityEngine;


namespace Score
{
    /// <summary>
    /// Ballonspiel Hindernis
    /// Start(Beginn v nach Beendigung von H.),Steuerphase(nach oben),Steuerphase(nach unten),durchs. Überschreitung Ideallinie(Flächenangabe),
    /// </summary>

    public class BallonfahrtData
    {
        //summary parameter of ballon game
        public int Pkuntzahl { get; set; }
        public int Kollisionsnummer { get; set; }
        public float Gesamtbetrag_Abweichungen { get; set; }
        public float MaxAnzahlSammelbarerObekte { get; set; }
        public int GesammelteObjekte { get; set; }
        //Only the decleration with Getter and Setter can be reflected by the (System.Reflection.PropertyInfo info in this.Ballonfahrt_ScoreData.GetType().GetProperties())
        //the decleration like:public int GesammelteObjekte= 0; can not be refected.

        public List<BallonfahrtMissionData> ListofMissionData = new List<BallonfahrtMissionData>();
        //-----Rest Position list of ballon´s route
        public List<Vector3> BallonRestPositions = new List<Vector3>();
        //-----Position list of ballon´s route
        public List<Vector3> BallonPositions = new List<Vector3>();
        //-----Ideal Position list of ballon´s route
        public List<Vector3> BallonIdealPositions = new List<Vector3>();
        //-----Ideal Input value list 
        public List<Vector3> SoleIdealInputs = new List<Vector3>();
        //-----Real Input value list
        public List<Vector3> SoleRealInputs = new List<Vector3>();


        public List<BallonfahrtMissionData> GetMissionList { get { return this.ListofMissionData; } }
        //public List<Vector2> GetBallonPositions { get { return this.BallonPositions; } }
        //public List<Vector2> GetBallonIdealPositions { get { return this.BallonIdealPositions; } }
        //public List<Vector2> GetBallonRestPositions { get { return this.BallonRestPositions; } }

        public BallonfahrtData()
        {
            this.Pkuntzahl = PublicConstance.Int_Null;
            this.Kollisionsnummer = PublicConstance.Int_Null;
            this.Gesamtbetrag_Abweichungen = PublicConstance.Float_Null;
            this.MaxAnzahlSammelbarerObekte = PublicConstance.Float_Null;
            this.GesammelteObjekte = PublicConstance.Int_Null;
            this.BallonRestPositions.Clear();
            this.BallonPositions.Clear();
            this.ListofMissionData.Clear();
        }
        //frame update function 
        public void BallonfahrtData_Update(int MaxNumOfSmiley, Vector3 Vect3_BallonPos, Vector3 Vect3_BallonIdealPos, Vector3 Vect3_BallonIdealInput, Vector3 SoleRealInputValue, string Mission, bool UptoDown_CrossIdealline_flag, bool DowntoUp_CrossIdealline_flag, bool Upedge_Collision_flag, bool Downedge_Collision_flag, /*bool FlyingUp_Control_flag, bool FlyingDown_Control_flag,*/ bool Resetflag, Vector2 ResetPos)
        {
            ////summary parameter updating
            BallonPositions.Add(Vect3_BallonPos);
            BallonIdealPositions.Add(Vect3_BallonIdealPos);
            SoleIdealInputs.Add(Vect3_BallonIdealInput);
            SoleRealInputs.Add(SoleRealInputValue);
            this.MaxAnzahlSammelbarerObekte = MaxNumOfSmiley;

            ///Mission data updating
            if (ListofMissionData.Count == 0)
            {
                //Debug.Log("ListofMissionData is empty! mission data saving is wrong");
            }
            else
            {
                foreach (BallonfahrtMissionData Missiondata in ListofMissionData)
                {
                    if (Missiondata.Hindernis == Mission && Mission != string.Empty)
                    {
                        Missiondata.BallonfahrtMissionData_Frameupdating(Vect3_BallonPos, Vect3_BallonIdealPos, Vect3_BallonIdealInput, SoleRealInputValue, UptoDown_CrossIdealline_flag, DowntoUp_CrossIdealline_flag, Upedge_Collision_flag, Downedge_Collision_flag, /* FlyingUp_Control_flag,  FlyingDown_Control_flag,*/  Resetflag, ResetPos);
                    }
                }
            }


        }

        public void BallonfahrtData_Smileface_Update(int addednum, string Mission)
        {
            this.GesammelteObjekte += addednum;

            if (ListofMissionData.Count == 0)
            {
                //Debug.Log("ListofMissionData is empty! mission data saving is wrong");
            }
            else
            {
                foreach (BallonfahrtMissionData Missiondata in ListofMissionData)
                {
                    if (Missiondata.Hindernis == Mission)
                    {
                        Missiondata.Html_CollectedSmileyNum++;
                    }
                }
            }
        }

        public void Ballonfahrtdate_ScoreUpdate(Vector3[] SmileyPositions)
        {
            this.Pkuntzahl = Convert.ToInt32(this.GesammelteObjekte / this.MaxAnzahlSammelbarerObekte * 100);
            if (ListofMissionData.Count != 0)
            {
                float Sum = PublicConstance.Float_Null;
                foreach (Score.BallonfahrtMissionData Missiondata in ListofMissionData)
                {
                    Sum += Missiondata.GesamtbetragAbweichungen;
                }
                this.Gesamtbetrag_Abweichungen = Sum / ListofMissionData.Count;
            }

            //update max smiley num of related mission
            if (ListofMissionData.Count != 0)
            {
                foreach (Score.BallonfahrtMissionData Missiondata in ListofMissionData)
                {
                    foreach (Vector3 Vector3Pos in SmileyPositions)
                    {
                        if (Vector3Pos.x >= Missiondata.StartpositionBallon.x && Vector3Pos.x < Missiondata.EndpositionBallon.x)
                        {
                            Missiondata.Html_MaxSmileyNum++;
                        }

                    }

                }
            }
            //update the area error of every mission


        }
        public void Ballonfahrtdate_Ballonfahrt_CollisionNumUpdate(bool Collisionflag, string Mission)
        {
            if (Collisionflag == true)
            {
                this.Kollisionsnummer++;
            }
            else
            {
                this.Kollisionsnummer = 0;
            }
            //update collision num of every mission
            if (ListofMissionData.Count == 0)
            {
                //Debug.Log("ListofMissionData is empty! mission data saving is wrong");
            }
            else
            {
                foreach (BallonfahrtMissionData Missiondata in ListofMissionData)
                {
                    if (Missiondata.Hindernis == Mission)
                    {
                        Missiondata.Html_CollisionNum++;
                    }
                }
            }

        }
        /// <summary>
        /// Trigger fun.  to test the start of every mission
        /// </summary>
        /// <param name="num"></param>
        /// <param name="frame"></param>
        /// <param name="BollonstartY"></param>
        /// It initializes a new BallonfahrtMissionData with the first parts of parameters like:
        /// MissionNum,MissionStartFrame, MissionBallonStart_Y ...
        public void Ballonfahrtdate_MissionTriggerUpdate(string mission, float frame, Vector2 BollonStartPosition)
        {

            BallonfahrtMissionData BallonfahrtMissionData1 = new BallonfahrtMissionData(mission, frame, BollonStartPosition);
            ListofMissionData.Add(BallonfahrtMissionData1);
        }

        public void Ballonfahrtdate_MissionColliderUpdate(string mission, float frame, Vector2 BollonendPosition, Vector2 BollonIdealPosition)
        {
            if (ListofMissionData.Count == 0)
            {
                //Debug.Log("ListofMissionData is empty! mission data saving is wrong");
            }
            else
            {
                foreach (BallonfahrtMissionData Missiondata in ListofMissionData)
                {
                    if (Missiondata.Hindernis == mission)
                    {
                        Missiondata.BallonfahrtMissionData_MissionColliderUpdate(frame, BollonendPosition, BollonIdealPosition);
                    }
                }
            }
        }


        public void BallonfahrtData_BallonTriggerUpdate(string mission, string CrossDirection, Vector2 Positions, float frame)
        {
            if (ListofMissionData.Count == 0)
            {
                //Debug.Log("ListofMissionData is empty! mission data saving is wrong");
            }
            else
            {
                foreach (BallonfahrtMissionData Missiondata in ListofMissionData)
                {
                    if (Missiondata.Hindernis == mission)
                    {
                        Missiondata.BallonfahrtData_BallonTriggerUpdate(CrossDirection, Positions, frame);
                    }
                }
            }

        }



    }
}
