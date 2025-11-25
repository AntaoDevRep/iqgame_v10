using System;
using System.Collections.Generic;
using UnityEngine;

namespace Score
{
    public class BallonfahrtMissionData
    {
        //----------Phase Parameters
        //Hindernis
        public string Hindernis { get; set; }
        //Startposition(Ballon)
        public Vector2 StartpositionBallon = new Vector2();
        public float fStartpositionBallon { get { return this.StartpositionBallon.y; } }
        //Endposition(Ballon)
        public Vector2 EndpositionBallon = new Vector2();
        public float fEndpositionBallon { get { return this.EndpositionBallon.y; } }
        //Position Optimum-Hindernis
        public Vector2 OptimumpositionBallon = new Vector2();
        public float fOptimumpositionBallon { get { return this.OptimumpositionBallon.y; } }

        //durchschnittlicher Anstieg
        public float DurchschnittlicherAnstieg { get; set; }
        //Soll-Anstieg
        public float SollAnstieg { get; set; }
        //Steuerphase (nach oben)
        public bool SteuerphaseOben { get; set; }
        //Steuerphase (nach unten)
        public bool SteuerphaseUnten { get; set; }
        //durchs. Überschreitung Idealllinie (Flächenangabe)
        public bool UeberschreitungIdealllinie { get; set; }
        //durchs. Unterschreitung Ideallinie (Flächenangabe)
        public bool UnterschreitungIdealllinie { get; set; }
        //Anzahl der Überschreitungen
        public int AnzahlUeberschreitungen { get; set; }
        //Anzahl der Unterschreitungen
        public int AnzahlUnterschreitungen { get; set; }
        //list of ÜberschreitungIdealllinie and Unterschreitung
        private List<Vector3> ÜberschreitungIdealllinie_List = new List<Vector3>();
        private List<Vector3> UnterschreitungIdealllinie_List = new List<Vector3>();

        //Gesamtbetrag der Abweichungen (total)
        public float GesamtbetragAbweichungen { get; set; }

        //Startzeit
        public float Startzeit { get; set; }
        //Endzeit
        public float Endzeit { get; set; }
        //Bearbeitungszeit
        public float Bearbeitungszeit { get; set; }
        //Durchschnitssgeschwindigkeit d. Ballons
        public float DurchschnitssgeschwindigkeitBallons { get; set; }

        //----------Reaktionzeit Parameters

        //Reaktionszeit Rechts vorne
        public float ReaktionszeitRechtsvorne { get; set; }
        //Reaktionszeit Rechts hinten
        public float ReaktionszeitRechtshinten { get; set; }

        //----------Ist-Anstieg/Abstieg Parameters
        // Rechts vorne
        public bool IstAnstiegRechtsvorne { get; set; }
        // Rechts hinten
        public bool IstAbstiegRechtshinten { get; set; }
        ////Links vorne
        //public float IstAnstiegLinksvorne   { get ;set; }
        ////Links hinten
        //public float IstAnstiegLinkshinten   { get ;set; }

        //----------Soll-Anstieg/Abstieg Parameters
        // Rechts vorne
        public float SollAnstiegRechtsvorne { get; set; }
        // Rechts hinten
        public float SollAbstiegRechtshinten { get; set; }
        ////Links vorne(P-Soll)
        //public float SollAbstiegLinksvorne   { get ;set; }
        ////Links hinten(P-Soll)
        //public float SollAbstiegLinkshinten   { get ;set; }


        //Fehlerfrei / Kollisionen perfect/collised
        public int KollisionenAufgabeAufsteigen { get; set; }
        public int KollisionenAufgabeAbsteigen { get; set; }
        public int KollisionenAufgabeHalten { get; set; }

        public bool FehlerfreiAufgabeAufsteigen { get; set; }
        public bool FehlerfreiAufgabeAbsteigen { get; set; }

        private int UpedgeCollisionNum = PublicConstance.Int_Null;
        private int DownedgeCollisionNum = PublicConstance.Int_Null;
        //Geschwindigkeit Ballon
        public float GeschwindigkeitBallon { get { return this.DurchschnitssgeschwindigkeitBallons; } }

        //Zurückstellen von Ballon 
        public int Ballonszurückstellen { get; set; }

        //-----Position list of ballon
        private List<Vector3> BallonPositionsinMission = new List<Vector3>();
        public List<Vector3> GetBallonPositionsinMission { get { return this.BallonPositionsinMission; } }
        //-----Ideal Position list of ballon
        private List<Vector3> BallonIdealPositionsinMission = new List<Vector3>();
        public List<Vector3> GetBallonIdealPositionsinMission { get { return this.BallonIdealPositionsinMission; } }
        //-----Ideal Input of sole
        private List<Vector3> SoleIdealInputinMission = new List<Vector3>();
        public List<Vector3> GetSoleIdealInputinMission { get { return this.SoleIdealInputinMission; } }
        //-----Real Input of sole
        private List<Vector3> SoleRealInputinMission = new List<Vector3>();
        public List<Vector3> GetSoleRealInputinMission { get { return this.SoleRealInputinMission; } }

        //-----Rest Position list of ballon´s route in mission
        private List<Vector2> BallonRestPositionsinMission = new List<Vector2>();
        //-----Abweichungen vector2(x: position.x; y: Abweichungen(diviations))
        private List<Vector2> BallonsAbweichungenList = new List<Vector2>();

        //parameters for Html report
        public float Html_ReactionTime { get; set; }
        public float Html_MaxSmileyNum { get; set; }
        public float Html_CollectedSmileyNum { get; set; }
        public float Html_CollisionNum { get; set; }
        public float Html_AreaError { get; set; }
        public Vector2 Html_ReactedPosition { get; set; }





        /********************************************************************/
        public BallonfahrtMissionData(string mission, float frame, Vector2 BollonStartPosition)
        {

            this.Hindernis = mission;
            this.Startzeit = frame;
            this.StartpositionBallon = BollonStartPosition;

            /*******************/
            //Initialization of other parameters


        }

        public void BallonfahrtMissionData_Frameupdating(Vector3 Vect3_BallonPos, Vector3 Vect3_BallonIdealPos, Vector3 Vect3_BallonIdealInput, Vector3 SoleRealInputValue, bool UptoDown_CrossIdealline_flag, bool DowntoUp_CrossIdealline_flag, bool Upedge_Collision_flag, bool Downedge_Collision_flag, /*bool FlyingUp_Control_flag, bool FlyingDown_Control_flag,*/ bool Resetflag, Vector2 ResetPos)
        {
            BallonPositionsinMission.Add(Vect3_BallonPos);
            BallonIdealPositionsinMission.Add(Vect3_BallonIdealPos);
            SoleIdealInputinMission.Add(Vect3_BallonIdealInput);
            SoleRealInputinMission.Add(SoleRealInputValue);
            if (UptoDown_CrossIdealline_flag == true && Resetflag != true)
            {
                this.AnzahlUnterschreitungen++;
            }

            if (DowntoUp_CrossIdealline_flag == true && Resetflag != true)
            {
                this.AnzahlUeberschreitungen++;
            }
            Vector2 AbweichungenVector = new Vector2(Vect3_BallonPos.x, Vect3_BallonIdealPos.y - Vect3_BallonPos.y);
            BallonsAbweichungenList.Add(AbweichungenVector);



            if (Upedge_Collision_flag == true)
            {
                this.UpedgeCollisionNum++;
            }

            if (Downedge_Collision_flag == true)
            {
                this.DownedgeCollisionNum++;
            }

            //if (FlyingUp_Control_flag == true)
            //{
            //    this.SteuerphaseOben++;
            //}

            //if (FlyingDown_Control_flag == true)
            //{
            //    this.SteuerphaseUnten++;
            //}




            if (Resetflag == true)
            {
                this.Ballonszurückstellen++;
                BallonRestPositionsinMission.Add(ResetPos);
            }
        }




        public void BallonfahrtMissionData_MissionColliderUpdate(float frame, Vector2 BollonendPosition, Vector2 BollonIdealPosition)
        {
            this.OptimumpositionBallon = BollonIdealPosition;
            this.EndpositionBallon = BollonendPosition;

            if (this.OptimumpositionBallon.y > this.StartpositionBallon.y)
            {
                this.SteuerphaseOben = true;
                this.SteuerphaseUnten = false;
            }
            else if (this.OptimumpositionBallon.y < this.StartpositionBallon.y)
            {
                this.SteuerphaseUnten = true;
                this.SteuerphaseOben = false;
            }
            this.Endzeit = frame;
            this.Bearbeitungszeit = this.Endzeit - this.Startzeit;
            this.DurchschnittlicherAnstieg = (this.EndpositionBallon.y - this.StartpositionBallon.y) / (this.EndpositionBallon.x - this.StartpositionBallon.x);
            this.SollAnstieg = (this.OptimumpositionBallon.y - this.StartpositionBallon.y) / (this.OptimumpositionBallon.x - this.StartpositionBallon.x);
            this.DurchschnitssgeschwindigkeitBallons = (this.EndpositionBallon.x - this.StartpositionBallon.x) / this.Bearbeitungszeit;
            //calculateing of GesamtbetragAbweichungen
            float AbweichungenSum = PublicConstance.Float_Null;
            if (BallonsAbweichungenList.Count != 0)
            {
                foreach (Vector2 AbweichungenVector2 in BallonsAbweichungenList)
                {
                    AbweichungenSum += Mathf.Abs(AbweichungenVector2.y);
                }
            }
            this.GesamtbetragAbweichungen = AbweichungenSum / BallonsAbweichungenList.Count;
            //calculating of Reaktionzeit
            if (SteuerphaseUnten == true && SteuerphaseOben == false)
            {
                //Aufgabe Absteigen
                //fly down to reach the ideal line
                if (UnterschreitungIdealllinie_List.Count != 0)
                {
                    this.ReaktionszeitRechtshinten = UnterschreitungIdealllinie_List[0].x;
                }
                //calculating of Soll-Anstieg or Abstieg
                this.IstAbstiegRechtshinten = true;
                this.IstAnstiegRechtsvorne = false;
                this.SollAbstiegRechtshinten = this.SollAnstieg;
                //calculating of KollisionenAufgabeAbsteigen
                this.KollisionenAufgabeAbsteigen = this.UpedgeCollisionNum + this.DownedgeCollisionNum;
                if (this.KollisionenAufgabeAbsteigen == 0)
                {
                    this.FehlerfreiAufgabeAbsteigen = true;
                }
                else
                {
                    this.FehlerfreiAufgabeAbsteigen = false;
                }
            }
            else if (SteuerphaseUnten == false && SteuerphaseOben == true)
            {
                //Aufgabe Aufsteigen
                //fly up to reach the ideal line
                if (ÜberschreitungIdealllinie_List.Count != 0)
                {
                    this.ReaktionszeitRechtsvorne = ÜberschreitungIdealllinie_List[0].x;
                }
                //calculating of Soll-Anstieg or Abstieg
                this.IstAnstiegRechtsvorne = true;
                this.IstAbstiegRechtshinten = false;
                this.SollAnstiegRechtsvorne = this.SollAnstieg;
                //calculating of KollisionenAufgabeAufsteigen
                this.KollisionenAufgabeAufsteigen = this.UpedgeCollisionNum + this.DownedgeCollisionNum;
                if (this.KollisionenAufgabeAufsteigen == 0)
                {
                    this.FehlerfreiAufgabeAufsteigen = true;
                }
                else
                {
                    this.FehlerfreiAufgabeAufsteigen = false;
                }
            }
            else
            {
                //Aufgabe Halten
                this.KollisionenAufgabeHalten = this.UpedgeCollisionNum + this.DownedgeCollisionNum;
            }

            CalculatingParametersForHtmlReport();


        }
        public void BallonfahrtData_BallonTriggerUpdate(string CrossDirection, Vector2 Positions, float frame)
        {
            if (CrossDirection == "updown")
            {
                this.UnterschreitungIdealllinie = true;
                this.AnzahlUnterschreitungen++;
                Vector3 UnterschreitungIdealllinie_Position = new Vector3(frame, Positions.x, Positions.y);
                this.UnterschreitungIdealllinie_List.Add(UnterschreitungIdealllinie_Position);

            }
            else if (CrossDirection == "downup")
            {
                this.AnzahlUeberschreitungen++;
                this.UeberschreitungIdealllinie = true;
                Vector3 ÜberschreitungIdealllinie_Position = new Vector3(frame, Positions.x, Positions.y);
                this.ÜberschreitungIdealllinie_List.Add(ÜberschreitungIdealllinie_Position);
            }
            else
            {

            }



        }


        private void Initialization()
        {


        }





        private void CalculatingParametersForHtmlReport()
        {
            if (this.BallonIdealPositionsinMission != null && this.BallonPositionsinMission != null && this.BallonIdealPositionsinMission.Count != 0 && this.BallonPositionsinMission.Count != 0)
            {
                //calculate the reaction position and time
                if (BallonIdealPositionsinMission[0].y > this.BallonPositionsinMission[0].y)
                {
                    //this a mission needs to fly up
                    int index = 0;
                    foreach (Vector2 RealPosition in BallonPositionsinMission)
                    {
                        index++;
                        if (index != BallonPositionsinMission.Count)
                        {
                            if (RealPosition.y < BallonPositionsinMission[index].y)
                            {
                                this.Html_ReactedPosition = BallonPositionsinMission[index];
                                this.Html_ReactionTime = BallonPositionsinMission[index].z - BallonPositionsinMission[0].z;
                                break;
                            }
                        }

                    }
                }
                else
                {
                    //this a mission needs to fly down
                    int index = 0;
                    foreach (Vector2 RealPosition in BallonPositionsinMission)
                    {
                        index++;
                        if (index != BallonPositionsinMission.Count)
                        {
                            if (RealPosition.y > BallonPositionsinMission[index].y)
                            {
                                this.Html_ReactedPosition = BallonPositionsinMission[index];
                                this.Html_ReactionTime = BallonPositionsinMission[index].z - BallonPositionsinMission[0].z;
                                break;
                            }
                        }

                    }
                }
                //update the area error of every mission
                int indexer = 0;
                float SArea_Ideal = PublicConstance.Float_Null;
                float SArea_Real = PublicConstance.Float_Null;
                foreach (Vector2 RealPosition in BallonPositionsinMission)
                {
                    indexer++;
                    if (indexer != BallonPositionsinMission.Count)
                    {
                        if (RealPosition.x >= this.Html_ReactedPosition.x)
                        {
                            SArea_Ideal += (BallonIdealPositionsinMission[indexer - 1].y + BallonIdealPositionsinMission[indexer].y) * (BallonIdealPositionsinMission[indexer].x - BallonIdealPositionsinMission[indexer - 1].x) / 2;
                            SArea_Real += (RealPosition.y + BallonPositionsinMission[indexer].y) * (BallonPositionsinMission[indexer].x - RealPosition.x) / 2;
                        }
                    }
                }
                this.Html_AreaError = Mathf.Abs(SArea_Ideal - SArea_Real);

            }

        }
    }
}
