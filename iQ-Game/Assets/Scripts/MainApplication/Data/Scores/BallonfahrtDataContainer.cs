using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace Containter
{
    [Serializable]
    public class BallonfahrtDataContainer
    {
        private Score.BallonfahrtData Ballonfahrt_ScoreData = new Score.BallonfahrtData();
        private List<Sole.SoleData> soledatalist = new List<Sole.SoleData>();


        public BallonfahrtDataContainer()
        {

        }

        public bool BallonfahrtDataContainer_Manager(Score.BallonfahrtData Ballonfahrtscoredata, List<Sole.SoleData> Soledata_list)
        {
            this.Ballonfahrt_ScoreData = Ballonfahrtscoredata;
            this.soledatalist = Soledata_list;
            if (Inputdata_SavetoCSV() == true && BallonfahrtScoredata_SavetoCSV() == true)
            {
                return true;
            }
            else
            {
                return false;
            }

        }


        private bool Inputdata_SavetoCSV()
        {
            if (this.soledatalist == null || this.soledatalist.Count == 0)
            {
                throw new ArgumentNullException(" this.soledatalist is empty to save！");
            }
            System.Text.StringBuilder sb = new StringBuilder();
            sb.Append("SoledataNum");
            sb.Append(",");
            sb.Append("Timeframe");
            sb.Append(",");
            int i = 0;
            while (this.soledatalist[i].GetlSensorDataList == null || this.soledatalist[i].GetlSensorDataList.Count != 18)
            {
                i++;
            }
            foreach (Sole.SoleSensorData Solesensordata in this.soledatalist[i].GetlSensorDataList)
            {
                foreach (System.Reflection.PropertyInfo info in Solesensordata.GetType().GetProperties())
                {
                    // only the public elements like GetfEnvironmentTemperature,GetfCurrentSoleTemperature
                    if (info.Name == "Get_sSensorID")
                    {
                        object value = info.GetValue(Solesensordata, null);
                        string SensorID = value.ToString();
                        sb.Append(SensorID);
                        sb.Append(",");
                    }
                }

            }
            sb.AppendLine();

            //thirdly, build the string line of values of the data file
            int soledatnum = 0;
            foreach (Sole.SoleData Soledata in this.soledatalist)
            {
                soledatnum++;
                sb.Append(soledatnum);
                sb.Append(",");
                sb.Append(Soledata.GetiTimeStamp.ToString());
                sb.Append(",");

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
                    }

                }
                sb.AppendLine();//it´s the same with sb.Append("\r\n");
            }
            try
            {
                var path1 = System.IO.Path.Combine(Application.persistentDataPath, "Ballonfahrt");
                string CSV_filename = "/" + (System.DateTime.Now.ToString()).Replace(":", "") + "InputSoledatafile.csv";
                string _path = path1 + CSV_filename;
                Directory.CreateDirectory(Directory.GetParent(_path).FullName);
                //System.IO.File.WriteAllText(_path, sb.ToString());
                Stream Filestream = new FileStream(_path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
                StreamWriter SW = new StreamWriter(Filestream);
                SW.Write(sb);
                SW.Close();
                //Debug.Log("Input sole data saves in " + _path);
                //System.IO.File.WriteAllText(path1 + CSV_filename, sb.ToString());
                return true;
            }
            catch (Exception ep)
            {

                //Debug.Log(ep);
                return false;
            }
        }


        private bool BallonfahrtScoredata_SavetoCSV()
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
            sb_Headline.Append((System.DateTime.Now.ToString()).Replace(":", ""));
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
                    foreach (Vector3 position in Missiondata.GetBallonPositionsinMission)
                    {
                        sb_PhaseRoute.Append((position.x - Missiondata.GetBallonPositionsinMission[0].x).ToString());
                        sb_PhaseRoute.Append(",");
                    }
                    sb_PhaseRoute.Append(",");
                    sb_PhaseRoute.AppendLine();

                    sb_PhaseRoute.Append(Missiondata.Hindernis.ToString() + " Real-Y");
                    sb_PhaseRoute.Append(",");
                    foreach (Vector3 position in Missiondata.GetBallonPositionsinMission)
                    {
                        sb_PhaseRoute.Append(position.y.ToString());
                        sb_PhaseRoute.Append(",");
                    }
                    sb_PhaseRoute.Append(",");
                    sb_PhaseRoute.AppendLine();

                    //real positions GetBallonIdealPositionsinMission
                    //sb.Append(Missiondata.Hindernis.ToString() + "Ideal-X");
                    //sb.Append(",");
                    //foreach (Vector2 position in Missiondata.GetBallonIdealPositionsinMission)
                    //{
                    //    sb.Append(position.x.ToString());
                    //    sb.Append(",");
                    //}
                    //sb.Append(",");
                    //sb.AppendLine();

                    sb_PhaseRoute.Append(Missiondata.Hindernis.ToString() + " Ideal-Y");
                    sb_PhaseRoute.Append(",");
                    foreach (Vector3 position in Missiondata.GetBallonIdealPositionsinMission)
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
                string CSV_filename_1 = "/" + (System.DateTime.Now.ToString(Const.DEFAULT_DATE_FORMAT)) + " PhaseParameter.csv";
                XmlIO.Save<String>(path1 + CSV_filename_1, sb_PhaseParameter.ToString());
                string CSV_filename_2 = "/" + (System.DateTime.Now.ToString(Const.DEFAULT_DATE_FORMAT)) + " Reaktionzeit.csv";
                XmlIO.Save<String>(path1 + CSV_filename_2, sb_Reaktionzeit.ToString());
                string CSV_filename_3 = "/" + (System.DateTime.Now.ToString(Const.DEFAULT_DATE_FORMAT)) + " Ergebnis.csv";
                XmlIO.Save<String>(path1 + CSV_filename_3, sb_Ergebnis.ToString());
                string CSV_filename_4 = "/" + (System.DateTime.Now.ToString(Const.DEFAULT_DATE_FORMAT)) + " PhaseRoute.csv";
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