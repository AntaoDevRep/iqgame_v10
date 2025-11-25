using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Containter
{
    [Serializable]
    public class DataContainter
    {
        public List<Sole.SoleData> Soledata_SaveList = new List<Sole.SoleData>();
        public List<Score.FBS_ScoreData> Farbspiel_ScoreDataList = new List<Score.FBS_ScoreData>();
        public Score.BallonfahrtData Ballonfahrt_ScoreData = new Score.BallonfahrtData();
        /// <summary>
        /// public constructer, which is need for deserialization
        /// </summary>
        public DataContainter()
        {

        }










        /// <summary>
        /// Initialization of soledata list             
        /// </summary>
        public bool DataContainter_SoledataInit(List<Sole.SoleData> Soledata_List)
        {
            this.Soledata_SaveList = Soledata_List;
            return true;
        }
        /// <summary>
        /// Initialization of score data of farbspiel
        /// </summary>
        public bool DataContainter_FabspieldataInit(List<Score.FBS_ScoreData> Farbspiel_ScoredataList)
        {
            this.Farbspiel_ScoreDataList = Farbspiel_ScoredataList;
            return true;
        }
        /// <summary>
        /// Initialization of score data of ballonfahrt
        /// </summary>
        public bool DataContainter_BallonfahrtdataInit(Score.BallonfahrtData Ballonfahrt_Scoredata)
        {
            this.Ballonfahrt_ScoreData = Ballonfahrt_Scoredata;
            return true;
        }
        /// <summary>
        /// Save sole data list into csv files
        /// </summary>
        public bool DataContainter_SavetoCSV()
        {
            //firstly, check the saving possibilities of data. if not, throw a exception.
            if (this.Soledata_SaveList == null)
                throw new ArgumentNullException("Soledata is empty to save！");
            //secondly, build the attributes of the data file
            System.Text.StringBuilder sb = new StringBuilder();
            foreach (System.Reflection.PropertyInfo info in this.Soledata_SaveList[0].GetType().GetProperties())
            {
                // only the public elements like GetfEnvironmentTemperature,GetfCurrentSoleTemperature
                if (info.Name != "GetlSensorDataList")
                {
                    sb.Append(info.Name);
                    sb.Append(",");
                    //Debug.Log(info.Name);
                }
            }

            foreach (Sole.SoleSensorData Solesensordata in this.Soledata_SaveList[0].GetlSensorDataList)
            {
                foreach (System.Reflection.PropertyInfo info in Solesensordata.GetType().GetProperties())
                {
                    // only the public elements like GetfEnvironmentTemperature,GetfCurrentSoleTemperature
                    if (info.Name == "Get_sSensorID")
                    {
                        object value = info.GetValue(Solesensordata, null);
                        string SensorID = value.ToString();
                        sb.Append(SensorID + "Pre");
                        sb.Append(",");
                        sb.Append(SensorID + "Tem");
                        sb.Append(",");
                    }
                }

            }
            sb.AppendLine();

            //thirdly, build the string line of values of the data file
            foreach (Sole.SoleData Soledata in this.Soledata_SaveList)
            {
                foreach (System.Reflection.PropertyInfo info in Soledata.GetType().GetProperties())
                {
                    // only the public elements like GetfEnvironmentTemperature,GetfCurrentSoleTemperature
                    if (info.Name != "GetlSensorDataList")
                    {
                        object value = info.GetValue(Soledata, null);
                        sb.Append(value);
                        sb.Append(",");
                    }
                }

                foreach (Sole.SoleSensorData Solesensordata in Soledata.GetlSensorDataList)
                {
                    foreach (System.Reflection.PropertyInfo info in Solesensordata.GetType().GetProperties())
                    {
                        // only the public elements like GetfEnvironmentTemperature,GetfCurrentSoleTemperature
                        if (info.Name == "Get_iSensorValue")
                        {
                            object value = info.GetValue(Solesensordata, null);
                            sb.Append(value);
                            sb.Append(",");
                        }
                        if (info.Name == "Get_fSensorTemperature")
                        {
                            object value = info.GetValue(Solesensordata, null);
                            sb.Append(value);
                            sb.Append(",");
                        }
                    }

                }
                sb.AppendLine();
            }
            //lastly, save the data into the csv file
            var path1 = System.IO.Path.Combine(Application.persistentDataPath, "Soledata");
            string CSV_filename = "/" + System.DateTime.Now.ToShortTimeString() + ".csv";
            XmlIO.Save<String>(path1 + CSV_filename, sb.ToString());
            return true;
        }


        public bool FarbspielScoredata_SavetoCSV()
        {
            //firstly, check the saving possibilities of data. if not, throw a exception.
            if (this.Farbspiel_ScoreDataList == null)
                throw new ArgumentNullException("Farbspiel_ScoreDataList is empty to save！");
            //secondly, build the attributes of the data file
            System.Text.StringBuilder sb = new StringBuilder();
            sb.Append("Bericht des Farbspiel");
            sb.Append(",");
            sb.AppendLine();
            sb.Append("Rekordzeit");
            sb.Append(",");
            sb.AppendLine();
            sb.Append(Time.time);
            sb.Append(",");
            sb.AppendLine();
            sb.AppendLine();

            sb.Append("Signal");
            sb.Append(",");
            sb.Append("Ruhephase ");
            sb.Append(",");
            sb.Append("Typ");
            sb.Append(",");
            sb.Append("Get Order  ");
            sb.Append(",");
            sb.Append("Reaktionszeit ");
            sb.Append(",");
            sb.Append("Match Oder");
            sb.Append(",");
            sb.Append("Bearbeitungszeit");
            sb.Append(",");
            sb.Append("Solve Order");
            sb.Append(",");
            sb.Append("Match");
            sb.Append(",");
            sb.Append("MissMatch");
            sb.Append(",");
            sb.AppendLine();
            int ordernum = 0;
            foreach (Score.FBS_ScoreData Commanddata in this.Farbspiel_ScoreDataList)
            {
                //sigal
                ordernum++;
                sb.Append(ordernum);
                sb.Append(",");
                //Ruhephase
                sb.Append(5);
                sb.Append(",");
                foreach (System.Reflection.PropertyInfo info in Commanddata.GetType().GetProperties())
                {
                    // only the public elements like GetfEnvironmentTemperature,GetfCurrentSoleTemperature
                    if (info.Name == "Type")
                    {
                        //Get Order
                        object value = info.GetValue(Commanddata, null);
                        sb.Append(value);
                        sb.Append(",");
                    }
                    if (info.Name == "Time_frame0")
                    {
                        //Get Order
                        object value = info.GetValue(Commanddata, null);
                        sb.Append(value);
                        sb.Append(",");
                        //Debug.Log(value);
                    }
                    if (info.Name == "Time_Reaction")
                    {
                        //Reaktionszeit
                        object value = info.GetValue(Commanddata, null);
                        sb.Append(value);
                        sb.Append(",");
                        //Debug.Log(value);
                    }
                    if (info.Name == "GetTime_frameS")
                    {
                        //Match Oder
                        object value = info.GetValue(Commanddata, null);
                        sb.Append(value);
                        sb.Append(",");
                        //Debug.Log(value);
                    }
                    if (info.Name == "GetTime_Duration")
                    {
                        //Bearbeitungszeit
                        object value = info.GetValue(Commanddata, null);
                        sb.Append(value);
                        sb.Append(",");
                        //Debug.Log(value);
                    }
                    if (info.Name == "GetTime_frameE")
                    {
                        //Solve Order
                        object value = info.GetValue(Commanddata, null);
                        sb.Append(value);
                        sb.Append(",");
                        //Debug.Log(value);
                    }
                    if (info.Name == "ReqiuredTime")
                    {
                        //Match
                        object value = info.GetValue(Commanddata, null);
                        sb.Append(value);
                        sb.Append(",");
                        //Debug.Log(value);
                    }
                    if (info.Name == "GetTime_Missed")
                    {
                        //MissMatchhttp://msdn.microsoft.com/en-us/library/system.datetime%28VS.80%29.aspx
                        object value = info.GetValue(Commanddata, null);
                        sb.Append(value);
                        sb.Append(",");
                        //Debug.Log(value);
                    }
                }
                sb.AppendLine();
            }
            //lastly, save the data into the csv file
            var path1 = System.IO.Path.Combine(Application.persistentDataPath, "Farbspiel");
            string CSV_filename = "/" + System.DateTime.Now.ToShortTimeString() + ".csv";
            XmlIO.Save<String>(path1 + CSV_filename, sb.ToString());
            return true;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool BallonfahrtScoredata_SavetoCSV()
        {
            //firstly, check the saving possibilities of data. if not, throw a exception.
            if (this.Ballonfahrt_ScoreData == null)
                throw new ArgumentNullException("Ballonfahrt_ScoreData is empty to save！");
            //secondly, build the attributes of the data file
            System.Text.StringBuilder sb_Headline = new StringBuilder();
            System.Text.StringBuilder sb_PhaseParameter = new StringBuilder();
            System.Text.StringBuilder sb_Input = new StringBuilder();
            System.Text.StringBuilder sb_Reaktionzeit = new StringBuilder();
            System.Text.StringBuilder sb_Ergebnis = new StringBuilder();
            System.Text.StringBuilder sb_PhaseRoute = new StringBuilder();
            //------line 1: Headline
            sb_Headline.Append("Bericht des Ballonspiel");
            sb_Headline.Append(",");
            sb_Headline.AppendLine();
            //------line 2: Record time
            sb_Headline.Append(System.DateTime.Now.ToShortTimeString());
            sb_Headline.Append(",");
            sb_Headline.AppendLine();
            //------line 3-4: Summary parameters and values of score data of ballon game
            foreach (System.Reflection.PropertyInfo info in this.Ballonfahrt_ScoreData.GetType().GetProperties())
            {
                //Debug.Log(info.Name);
                if (info.Name == "GetMissionList")
                {

                }
                else if (info.Name == "BallonRestPositions")
                {

                }
                else if (info.Name == "BallonPositions")
                {

                }
                else if (info.Name == "BallonIdealPositions")
                {

                }
                else
                {
                    sb_Headline.Append(info.Name);
                    sb_Headline.Append(",");
                }
            }
            sb_Headline.Append(",");
            sb_Headline.AppendLine();

            foreach (System.Reflection.PropertyInfo info in this.Ballonfahrt_ScoreData.GetType().GetProperties())
            {
                if (info.Name == "GetMissionList")
                {

                }
                else if (info.Name == "BallonRestPositions")
                {

                }
                else if (info.Name == "BallonPositions")
                {

                }
                else if (info.Name == "BallonIdealPositions")
                {

                }
                else
                {
                    object value = info.GetValue(Ballonfahrt_ScoreData, null);
                    sb_Headline.Append(value);
                    sb_Headline.Append(",");
                }
            }
            sb_Headline.Append(",");
            sb_Headline.AppendLine();

            sb_PhaseParameter.Append(sb_Headline);
            sb_PhaseParameter.AppendLine();
            sb_Input.Append(sb_Headline);
            sb_Input.AppendLine();
            sb_Reaktionzeit.Append(sb_Headline);
            sb_Reaktionzeit.AppendLine();
            sb_Ergebnis.Append(sb_Headline);
            sb_Ergebnis.AppendLine();
            sb_PhaseRoute.Append(sb_Headline);
            sb_PhaseRoute.AppendLine();

            if (this.Ballonfahrt_ScoreData.GetMissionList.Count == 0 || this.Ballonfahrt_ScoreData.GetMissionList == null)
            {
                //Debug.Log("ListofMissionData is empty, can be saved to csv file");
            }
            else
            {
                //------line ...: Mission score data parameters and values of ballon game
                foreach (System.Reflection.PropertyInfo info in this.Ballonfahrt_ScoreData.ListofMissionData[0].GetType().GetProperties())
                {
                    if (info.Name != "GetBallonPositionsinMission" && info.Name != "GetBallonIdealPositionsinMission")
                    {
                        if (info.Name == "Hindernis")
                        {
                            sb_PhaseParameter.Append(info.Name);
                            sb_PhaseParameter.Append(",");
                            sb_Reaktionzeit.Append(info.Name);
                            sb_Reaktionzeit.Append(",");
                            sb_Ergebnis.Append(info.Name);
                            sb_Ergebnis.Append(",");
                        }
                        else if (info.Name == "ReaktionszeitRechtsvorne" || info.Name == "ReaktionszeitRechtshinten")
                        {
                            sb_Reaktionzeit.Append(info.Name);
                            sb_Reaktionzeit.Append(",");
                        }
                        else if (info.Name == "IstAnstiegRechtsvorne" || info.Name == "IstAbstiegRechtshinten" || info.Name == "SollAnstiegRechtsvorne" || info.Name == "SollAbstiegRechtshinten" || info.Name == "KollisionenAufgabeAufsteigen" || info.Name == "KollisionenAufgabeAbsteigen" || info.Name == "KollisionenAufgabeHalten" || info.Name == "FehlerfreiAufgabeAufsteigen" || info.Name == "FehlerfreiAufgabeAbsteigen" || info.Name == "GeschwindigkeitBallon" || info.Name == "Ballonszurückstellen")
                        {
                            sb_Ergebnis.Append(info.Name);
                            sb_Ergebnis.Append(",");
                        }
                        else
                        {
                            sb_PhaseParameter.Append(info.Name);
                            sb_PhaseParameter.Append(",");
                        }
                    }
                }
                sb_PhaseParameter.Append(",");
                sb_PhaseParameter.AppendLine();
                sb_Reaktionzeit.Append(",");
                sb_Reaktionzeit.AppendLine();
                sb_Ergebnis.Append(",");
                sb_Ergebnis.AppendLine();
                foreach (Score.BallonfahrtMissionData Missiondata in this.Ballonfahrt_ScoreData.ListofMissionData)
                {
                    foreach (System.Reflection.PropertyInfo info in Missiondata.GetType().GetProperties())
                    {
                        if (info.Name != "GetBallonPositionsinMission" && info.Name != "GetBallonIdealPositionsinMission")
                        {
                            if (info.Name == "Hindernis")
                            {
                                object value = info.GetValue(Missiondata, null);
                                sb_PhaseParameter.Append(value);
                                sb_PhaseParameter.Append(",");
                                sb_Reaktionzeit.Append(value);
                                sb_Reaktionzeit.Append(",");
                                sb_Ergebnis.Append(value);
                                sb_Ergebnis.Append(",");
                            }
                            else if (info.Name == "ReaktionszeitRechtsvorne" || info.Name == "ReaktionszeitRechtshinten")
                            {
                                object value = info.GetValue(Missiondata, null);
                                sb_Reaktionzeit.Append(value);
                                sb_Reaktionzeit.Append(",");
                            }
                            else if (info.Name == "IstAnstiegRechtsvorne" || info.Name == "IstAbstiegRechtshinten" || info.Name == "SollAnstiegRechtsvorne" || info.Name == "SollAbstiegRechtshinten" || info.Name == "KollisionenAufgabeAufsteigen" || info.Name == "KollisionenAufgabeAbsteigen" || info.Name == "KollisionenAufgabeHalten" || info.Name == "FehlerfreiAufgabeAufsteigen" || info.Name == "FehlerfreiAufgabeAbsteigen" || info.Name == "GeschwindigkeitBallon" || info.Name == "Ballonszurückstellen")
                            {
                                object value = info.GetValue(Missiondata, null);
                                sb_Ergebnis.Append(value);
                                sb_Ergebnis.Append(",");
                            }
                            else
                            {
                                object value = info.GetValue(Missiondata, null);
                                sb_PhaseParameter.Append(value);
                                sb_PhaseParameter.Append(",");
                            }

                        }
                    }
                    sb_PhaseParameter.Append(",");
                    sb_PhaseParameter.AppendLine();
                    sb_Reaktionzeit.Append(",");
                    sb_Reaktionzeit.AppendLine();
                    sb_Ergebnis.Append(",");
                    sb_Ergebnis.AppendLine();
                }

                //record the route/ideal positions of ballon
                sb_PhaseRoute.Append(",");
                sb_PhaseRoute.AppendLine();
                sb_PhaseRoute.Append("Positions von Ballon ");
                sb_PhaseRoute.AppendLine();
                sb_PhaseRoute.Append("Hindernis ");
                sb_PhaseRoute.Append(",");
                sb_PhaseRoute.Append("Positions ");
                sb_PhaseRoute.Append(",");
                sb_PhaseRoute.Append(",");
                sb_PhaseRoute.AppendLine();

                foreach (Score.BallonfahrtMissionData Missiondata in this.Ballonfahrt_ScoreData.ListofMissionData)
                {
                    //real positions GetBallonPositionsinMission
                    sb_PhaseRoute.Append(Missiondata.Hindernis.ToString() + " Real-X");
                    sb_PhaseRoute.Append(",");
                    foreach (Vector2 position in Missiondata.GetBallonPositionsinMission)
                    {
                        sb_PhaseRoute.Append((position.x - Missiondata.GetBallonPositionsinMission[0].x).ToString());
                        sb_PhaseRoute.Append(",");
                    }
                    sb_PhaseRoute.Append(",");
                    sb_PhaseRoute.AppendLine();

                    sb_PhaseRoute.Append(Missiondata.Hindernis.ToString() + " Real-Y");
                    sb_PhaseRoute.Append(",");
                    foreach (Vector2 position in Missiondata.GetBallonPositionsinMission)
                    {
                        sb_PhaseRoute.Append(position.y.ToString());
                        sb_PhaseRoute.Append(",");
                    }
                    sb_PhaseRoute.Append(",");
                    sb_PhaseRoute.AppendLine();

                    //real positions GetBallonIdealPositionsinMission
                    //sb.Append(Missiondata.Hindernis.ToString() + "Ideal-X");
                    //sb.Append(", ");
                    //foreach (Vector2 position in Missiondata.GetBallonIdealPositionsinMission)
                    //{
                    //    sb.Append(position.x.ToString());
                    //    sb.Append(", ");
                    //}
                    //sb.Append(", ");
                    //sb.AppendLine();

                    sb_PhaseRoute.Append(Missiondata.Hindernis.ToString() + " Ideal-Y");
                    sb_PhaseRoute.Append(",");
                    foreach (Vector2 position in Missiondata.GetBallonIdealPositionsinMission)
                    {
                        sb_PhaseRoute.Append(position.y.ToString());
                        sb_PhaseRoute.Append(",");
                    }
                    sb_PhaseRoute.Append(",");
                    sb_PhaseRoute.AppendLine();
                    sb_PhaseRoute.AppendLine();
                }
                sb_PhaseRoute.Append(",");
                sb_PhaseRoute.AppendLine();



            }
            //lastly, save the data into the csv file
            try
            {
                var path1 = System.IO.Path.Combine(Application.persistentDataPath, "Ballonfahrt");
                string CSV_filename_1 = "/" + System.DateTime.Now.ToShortTimeString() + "PhaseParameter.csv";
                XmlIO.Save<String>(path1 + CSV_filename_1, sb_PhaseParameter.ToString());
                string CSV_filename_2 = "/" + System.DateTime.Now.ToShortTimeString() + "Reaktionzeit.csv";
                XmlIO.Save<String>(path1 + CSV_filename_2, sb_Reaktionzeit.ToString());
                string CSV_filename_3 = "/" + System.DateTime.Now.ToShortTimeString() + "Ergebnis.csv";
                XmlIO.Save<String>(path1 + CSV_filename_3, sb_Ergebnis.ToString());
                string CSV_filename_4 = "/" + System.DateTime.Now.ToShortTimeString() + "PhaseRoute.csv";
                XmlIO.Save<String>(path1 + CSV_filename_4, sb_PhaseRoute.ToString());
                return true;
            }
            catch (System.Exception MyreceiverException)
            {
                //Debug.Log(MyreceiverException);
                return false;
            }

        }

    }


}
