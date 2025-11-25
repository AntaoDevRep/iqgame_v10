using System;
using System.IO;
using System.Text;
using UnityEngine;


namespace Containter
{
    [Serializable]
    public class BallonfahrtDataHtmlContainer
    {
        private string BallonfahrtScoreHtml_path = "BallonfahrtScoreDataTemplate.html";
        // Use this for initialization
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        public void InsertParameters_HtmlScripts(ref Score.BallonfahrtData Ballonfahrtscoredata)
        {
            var filname1 = System.IO.Path.Combine(Application.persistentDataPath, "Source");
            var filname = System.IO.Path.Combine(filname1, BallonfahrtScoreHtml_path);
            StringBuilder String_Builder = new StringBuilder();
            if (System.IO.File.Exists(filname))
            {
                try
                {

                    string[] AllLines_text = System.IO.File.ReadAllLines(filname);
                    if (AllLines_text != null)
                    {
                        bool Insert_flag = false;
                        foreach (string Line_text in AllLines_text)
                        {
                            if (Line_text == "//Insertdata")
                            {
                                //String_Builder.Append(BallonfahrtData_toHtmlsourcedata(Ballonfahrtscoredata));
                                String_Builder.Append(TransferDatato_Htmlsourcedata(Ballonfahrtscoredata));
                                String_Builder.AppendLine();
                                Insert_flag = true;
                            }
                            else
                            {
                                String_Builder.Append(Line_text);
                                String_Builder.AppendLine();
                            }

                        }
                        if (Insert_flag == false)
                        {
                            //Debug.Log("Ballonfahrt data was failed to insert into score html!");
                        }
                        else
                        {
                            //Debug.Log("Ballonfahrt data was successfully insert into score html!");
                        }
                        var path1 = System.IO.Path.Combine(Application.persistentDataPath, "Scorehtml");
                        string savefilename = path1 + "/" + (System.DateTime.Now.ToString(Const.DEFAULT_DATE_FORMAT)) + " BallonfahrtScoreHtml.html";
                        Directory.CreateDirectory(Directory.GetParent(savefilename).FullName);
                        System.IO.File.WriteAllText(savefilename, String_Builder.ToString());
                        //Debug.Log("Ballonfahrt score data is successfully saved in " + savefilename);
                        //open with chrome
                        //Application.OpenURL(Savefilname);
                    }
                    else
                    {
                        //Debug.Log(filname + " is empty!");
                    }
                }
                catch (Exception ex)
                {
                    //Debug.Log(ex.Message);
                }
            }
            else
            {
                //Debug.Log(filname + "could not be found!!");
            }
        }

        private string BallonfahrtData_toHtmlsourcedata(Score.BallonfahrtData BallonfahrtScoredata)
        {
            string Ballonfahrt_Htmlsource = string.Empty;
            if (BallonfahrtScoredata == null || BallonfahrtScoredata.ListofMissionData == null /*|| BallonfahrtScoredata.ListofMissionData.Count != 10*/)
            {
                //Debug.Log("BallonfahrtScoredata.ListofMissionData is abnormal!");
            }
            else
            {
                //chart 1: column chart of reaction time
                //add the first data part for the comparison of reaction time
                Ballonfahrt_Htmlsource = "var BallonfahrtDataReactionTime = [{ type: \"column\",	dataPoints: [";
                int linenum = 0;
                foreach (Score.BallonfahrtMissionData BallonfahrtMissiondata in BallonfahrtScoredata.ListofMissionData)
                {
                    linenum++;
                    if (linenum == BallonfahrtScoredata.ListofMissionData.Count)
                    {
                        //last line, does not add ","
                        Ballonfahrt_Htmlsource += "{ label: \"" + linenum.ToString() + "\", x: " + linenum.ToString() + ", y: " + BallonfahrtMissiondata.Html_ReactionTime.ToString() + "}" + "\r\n";
                    }
                    else
                    {
                        Ballonfahrt_Htmlsource += "{ label: \"" + linenum.ToString() + "\", x: " + linenum.ToString() + ", y: " + BallonfahrtMissiondata.Html_ReactionTime.ToString() + "}," + "\r\n";
                    }
                }
                Ballonfahrt_Htmlsource += "]}]" + "\r\n";

                //chart 2: column chart of fluctuation area errors 
                Ballonfahrt_Htmlsource += "var BallonfahrtDataAreaErrors = [{ type: \"column\",	dataPoints: [" + "\r\n";
                linenum = 0;
                foreach (Score.BallonfahrtMissionData BallonfahrtMissiondata in BallonfahrtScoredata.ListofMissionData)
                {
                    linenum++;
                    if (linenum == BallonfahrtScoredata.ListofMissionData.Count)
                    {
                        //last line, does not add ","
                        Ballonfahrt_Htmlsource += "{ label: \"" + linenum.ToString() + "\", x: " + linenum.ToString() + ", y: " + BallonfahrtMissiondata.Html_AreaError.ToString() + "}" + "\r\n";
                    }
                    else
                    {
                        Ballonfahrt_Htmlsource += "{ label: \"" + linenum.ToString() + "\", x: " + linenum.ToString() + ", y: " + BallonfahrtMissiondata.Html_AreaError.ToString() + "}," + "\r\n";
                    }
                }
                Ballonfahrt_Htmlsource += "]}]" + "\r\n";

                //chart 3: column chart of collision number
                Ballonfahrt_Htmlsource += "var BallonfahrtDataCollisionNum = [{ type: \"column\",	dataPoints: [" + "\r\n";
                linenum = 0;
                foreach (Score.BallonfahrtMissionData BallonfahrtMissiondata in BallonfahrtScoredata.ListofMissionData)
                {
                    linenum++;
                    if (linenum == BallonfahrtScoredata.ListofMissionData.Count)
                    {
                        //last line, does not add ","
                        Ballonfahrt_Htmlsource += "{ label: \"" + linenum.ToString() + "\", x: " + linenum.ToString() + ", y: " + BallonfahrtMissiondata.Html_CollisionNum.ToString() + "}" + "\r\n";
                    }
                    else
                    {
                        Ballonfahrt_Htmlsource += "{ label: \"" + linenum.ToString() + "\", x: " + linenum.ToString() + ", y: " + BallonfahrtMissiondata.Html_CollisionNum.ToString() + "}," + "\r\n";
                    }
                }
                Ballonfahrt_Htmlsource += "]}]" + "\r\n";

                //chart 4. column chart of collected smiley num and max smiley num
                Ballonfahrt_Htmlsource += "var BallonfahrtDataSmileyNum = [{ type: \"column\",showInLegend: true, name: \"Max Smiley Num\",	dataPoints: [" + "\r\n";
                linenum = 0;
                foreach (Score.BallonfahrtMissionData BallonfahrtMissiondata in BallonfahrtScoredata.ListofMissionData)
                {
                    linenum++;
                    if (linenum == BallonfahrtScoredata.ListofMissionData.Count)
                    {
                        //last line, does not add ","
                        Ballonfahrt_Htmlsource += "{ label: \"" + linenum.ToString() + "\", x: " + linenum.ToString() + ", y: " + BallonfahrtMissiondata.Html_MaxSmileyNum.ToString() + "}" + "\r\n";
                    }
                    else
                    {
                        Ballonfahrt_Htmlsource += "{ label: \"" + linenum.ToString() + "\", x: " + linenum.ToString() + ", y: " + BallonfahrtMissiondata.Html_MaxSmileyNum.ToString() + "}," + "\r\n";
                    }
                }
                Ballonfahrt_Htmlsource += "]}," + "{ type: \"column\",showInLegend: true, name: \"Collected Smiley Num\", dataPoints: [" + "\r\n";

                linenum = 0;
                foreach (Score.BallonfahrtMissionData BallonfahrtMissiondata in BallonfahrtScoredata.ListofMissionData)
                {
                    linenum++;
                    if (linenum == BallonfahrtScoredata.ListofMissionData.Count)
                    {
                        //last line, does not add ","
                        Ballonfahrt_Htmlsource += "{ label: \"" + linenum.ToString() + "\", x: " + linenum.ToString() + ", y: " + BallonfahrtMissiondata.Html_CollectedSmileyNum.ToString() + "}" + "\r\n";
                    }
                    else
                    {
                        Ballonfahrt_Htmlsource += "{ label: \"" + linenum.ToString() + "\", x: " + linenum.ToString() + ", y: " + BallonfahrtMissiondata.Html_CollectedSmileyNum.ToString() + "}," + "\r\n";
                    }
                }
                Ballonfahrt_Htmlsource += "]}]" + "\r\n";

                //Source data of every mission

                Ballonfahrt_Htmlsource += "var arrBallonfahrtMissionsData = [" + "\r\n";
                linenum = 0;
                foreach (Score.BallonfahrtMissionData BallonfahrtMissiondata in BallonfahrtScoredata.ListofMissionData)
                {
                    linenum++;
                    if (linenum == BallonfahrtScoredata.ListofMissionData.Count) //the last mission data
                    {
                        Ballonfahrt_Htmlsource += "[" + "\r\n";
                        Ballonfahrt_Htmlsource += "{type: \"spline\", dataPoints: [" + "\r\n";
                        int index = 0;
                        foreach (Vector3 IdealPosition in BallonfahrtMissiondata.GetBallonIdealPositionsinMission)
                        {
                            index++;
                            if (index == BallonfahrtMissiondata.GetBallonIdealPositionsinMission.Count)
                            {
                                Ballonfahrt_Htmlsource += "{ label: \"" + index.ToString() + "\", x: " + index.ToString() + ", y: " + (IdealPosition.y + 600.0f).ToString() + "}" + "\r\n";
                            }
                            else
                            {
                                Ballonfahrt_Htmlsource += "{ label: \"" + index.ToString() + "\", x: " + index.ToString() + ", y: " + (IdealPosition.y + 600.0f).ToString() + "}," + "\r\n";
                            }

                        }
                        Ballonfahrt_Htmlsource += "]}," + "\r\n";
                        Ballonfahrt_Htmlsource += "{type: \"spline\", dataPoints: [" + "\r\n";
                        index = 0;
                        foreach (Vector3 RealPosition in BallonfahrtMissiondata.GetBallonPositionsinMission)
                        {
                            index++;
                            if (index == BallonfahrtMissiondata.GetBallonPositionsinMission.Count)
                            {
                                Ballonfahrt_Htmlsource += "{ label: \"" + index.ToString() + "\", x: " + index.ToString() + ", y: " + (RealPosition.y + 600.0f).ToString() + "}" + "\r\n";
                            }
                            else
                            {
                                if (RealPosition.x == BallonfahrtMissiondata.Html_ReactedPosition.x)
                                {
                                    Ballonfahrt_Htmlsource += "{ label: \"" + index.ToString() + "\", x: " + index.ToString() + ", y: " + (RealPosition.y + 600.0f).ToString() + ", markerColor: \"red\", markerType: \"triangle\"" + "}," + "\r\n";
                                }
                                else
                                {
                                    Ballonfahrt_Htmlsource += "{ label: \"" + index.ToString() + "\", x: " + index.ToString() + ", y: " + (RealPosition.y + 600.0f).ToString() + "}," + "\r\n";
                                }
                            }

                        }
                        Ballonfahrt_Htmlsource += "]}" + "\r\n";


                        Ballonfahrt_Htmlsource += "]" + "\r\n";
                    }
                    else
                    {
                        Ballonfahrt_Htmlsource += "[" + "\r\n";
                        Ballonfahrt_Htmlsource += "{type: \"spline\", dataPoints: [" + "\r\n";
                        int index = 0;
                        foreach (Vector3 IdealPosition in BallonfahrtMissiondata.GetBallonIdealPositionsinMission)
                        {
                            index++;
                            if (index == BallonfahrtMissiondata.GetBallonIdealPositionsinMission.Count)
                            {
                                Ballonfahrt_Htmlsource += "{ label: \"" + index.ToString() + "\", x: " + index.ToString() + ", y: " + (IdealPosition.y + 600.0f).ToString() + "}" + "\r\n";
                            }
                            else
                            {
                                Ballonfahrt_Htmlsource += "{ label: \"" + index.ToString() + "\", x: " + index.ToString() + ", y: " + (IdealPosition.y + 600.0f).ToString() + "}," + "\r\n";
                            }

                        }
                        Ballonfahrt_Htmlsource += "]}," + "\r\n";
                        Ballonfahrt_Htmlsource += "{type: \"spline\", dataPoints: [" + "\r\n";
                        index = 0;
                        foreach (Vector3 RealPosition in BallonfahrtMissiondata.GetBallonPositionsinMission)
                        {
                            index++;
                            if (index == BallonfahrtMissiondata.GetBallonPositionsinMission.Count)
                            {
                                Ballonfahrt_Htmlsource += "{ label: \"" + index.ToString() + "\", x: " + index.ToString() + ", y: " + (RealPosition.y + 600.0f).ToString() + "}" + "\r\n";
                            }
                            else
                            {
                                if (RealPosition.x == BallonfahrtMissiondata.Html_ReactedPosition.x)
                                {
                                    Ballonfahrt_Htmlsource += "{ label: \"" + index.ToString() + "\", x: " + index.ToString() + ", y: " + (RealPosition.y + 600.0f).ToString() + ", markerColor: \"red\", markerType: \"triangle\"" + "}," + "\r\n";
                                }
                                else
                                {
                                    Ballonfahrt_Htmlsource += "{ label: \"" + index.ToString() + "\", x: " + index.ToString() + ", y: " + (RealPosition.y + 600.0f).ToString() + "}," + "\r\n";
                                }
                            }

                        }
                        Ballonfahrt_Htmlsource += "]}" + "\r\n";
                        Ballonfahrt_Htmlsource += "]," + "\r\n";
                    }


                }
                Ballonfahrt_Htmlsource += "]" + "\r\n";
                Ballonfahrt_Htmlsource += "//End of inserting data" + "\r\n";
            }
            return Ballonfahrt_Htmlsource;
        }






        private string TransferDatato_Htmlsourcedata(Score.BallonfahrtData BallonfahrtScoredata)
        {

            string Ballonfahrt_Htmlsource = string.Empty;
            if (BallonfahrtScoredata == null || BallonfahrtScoredata.ListofMissionData == null /*|| BallonfahrtScoredata.ListofMissionData.Count != 10*/)
            {
                //Debug.Log("BallonfahrtScoredata.ListofMissionData is abnormal!");
            }
            else
            {

                int linenum = 0;
                //chart 1: column chart of reaction time
                //add the first data part for the comparison of reaction time
                Ballonfahrt_Htmlsource = "var BallonfahrtDataReactionTime = [{ type: \"column\",	dataPoints: [";
                linenum = 0;
                foreach (Score.BallonfahrtMissionData BallonfahrtMissiondata in BallonfahrtScoredata.ListofMissionData)
                {
                    linenum++;
                    if (linenum == BallonfahrtScoredata.ListofMissionData.Count)
                    {
                        //last line, does not add ","
                        Ballonfahrt_Htmlsource += "{ label: \"" + linenum.ToString() + "\", x: " + linenum.ToString() + ", y: " + BallonfahrtMissiondata.Html_ReactionTime.ToString() + "}" + "\r\n";
                    }
                    else
                    {
                        Ballonfahrt_Htmlsource += "{ label: \"" + linenum.ToString() + "\", x: " + linenum.ToString() + ", y: " + BallonfahrtMissiondata.Html_ReactionTime.ToString() + "}," + "\r\n";
                    }
                }
                Ballonfahrt_Htmlsource += "]}]" + "\r\n";

                //chart 2: column chart of fluctuation area errors 
                Ballonfahrt_Htmlsource += "var BallonfahrtDataAreaErrors = [{ type: \"column\",	dataPoints: [" + "\r\n";
                linenum = 0;
                foreach (Score.BallonfahrtMissionData BallonfahrtMissiondata in BallonfahrtScoredata.ListofMissionData)
                {
                    linenum++;
                    if (linenum == BallonfahrtScoredata.ListofMissionData.Count)
                    {
                        //last line, does not add ","
                        Ballonfahrt_Htmlsource += "{ label: \"" + linenum.ToString() + "\", x: " + linenum.ToString() + ", y: " + BallonfahrtMissiondata.Html_AreaError.ToString() + "}" + "\r\n";
                    }
                    else
                    {
                        Ballonfahrt_Htmlsource += "{ label: \"" + linenum.ToString() + "\", x: " + linenum.ToString() + ", y: " + BallonfahrtMissiondata.Html_AreaError.ToString() + "}," + "\r\n";
                    }
                }
                Ballonfahrt_Htmlsource += "]}]" + "\r\n";

                //chart 3: column chart of collision number
                Ballonfahrt_Htmlsource += "var BallonfahrtDataCollisionNum = [{ type: \"column\",	dataPoints: [" + "\r\n";
                linenum = 0;
                foreach (Score.BallonfahrtMissionData BallonfahrtMissiondata in BallonfahrtScoredata.ListofMissionData)
                {
                    linenum++;
                    if (linenum == BallonfahrtScoredata.ListofMissionData.Count)
                    {
                        //last line, does not add ","
                        Ballonfahrt_Htmlsource += "{ label: \"" + linenum.ToString() + "\", x: " + linenum.ToString() + ", y: " + BallonfahrtMissiondata.Html_CollisionNum.ToString() + "}" + "\r\n";
                    }
                    else
                    {
                        Ballonfahrt_Htmlsource += "{ label: \"" + linenum.ToString() + "\", x: " + linenum.ToString() + ", y: " + BallonfahrtMissiondata.Html_CollisionNum.ToString() + "}," + "\r\n";
                    }
                }
                Ballonfahrt_Htmlsource += "]}]" + "\r\n";

                //chart 4. column chart of collected smiley num and max smiley num
                Ballonfahrt_Htmlsource += "var BallonfahrtDataSmileyNum = [{ type: \"column\",showInLegend: true, name: \"Max Smiley Num\",	dataPoints: [" + "\r\n";
                linenum = 0;
                foreach (Score.BallonfahrtMissionData BallonfahrtMissiondata in BallonfahrtScoredata.ListofMissionData)
                {
                    linenum++;
                    if (linenum == BallonfahrtScoredata.ListofMissionData.Count)
                    {
                        //last line, does not add ","
                        Ballonfahrt_Htmlsource += "{ label: \"" + linenum.ToString() + "\", x: " + linenum.ToString() + ", y: " + BallonfahrtMissiondata.Html_MaxSmileyNum.ToString() + "}" + "\r\n";
                    }
                    else
                    {
                        Ballonfahrt_Htmlsource += "{ label: \"" + linenum.ToString() + "\", x: " + linenum.ToString() + ", y: " + BallonfahrtMissiondata.Html_MaxSmileyNum.ToString() + "}," + "\r\n";
                    }
                }
                Ballonfahrt_Htmlsource += "]}," + "{ type: \"column\",showInLegend: true, name: \"Collected Smiley Num\", dataPoints: [" + "\r\n";

                linenum = 0;
                foreach (Score.BallonfahrtMissionData BallonfahrtMissiondata in BallonfahrtScoredata.ListofMissionData)
                {
                    linenum++;
                    if (linenum == BallonfahrtScoredata.ListofMissionData.Count)
                    {
                        //last line, does not add ","
                        Ballonfahrt_Htmlsource += "{ label: \"" + linenum.ToString() + "\", x: " + linenum.ToString() + ", y: " + BallonfahrtMissiondata.Html_CollectedSmileyNum.ToString() + "}" + "\r\n";
                    }
                    else
                    {
                        Ballonfahrt_Htmlsource += "{ label: \"" + linenum.ToString() + "\", x: " + linenum.ToString() + ", y: " + BallonfahrtMissiondata.Html_CollectedSmileyNum.ToString() + "}," + "\r\n";
                    }
                }
                Ballonfahrt_Htmlsource += "]}]" + "\r\n";
                //Source data of every mission(Ideal input and real input )
                Ballonfahrt_Htmlsource += "var arrBallonfahrtMissionsData = [" + "\r\n";
                linenum = 0;
                foreach (Score.BallonfahrtMissionData BallonfahrtMissiondata in BallonfahrtScoredata.ListofMissionData)
                {
                    linenum++;
                    if (linenum == BallonfahrtScoredata.ListofMissionData.Count) //the last mission data
                    {
                        Ballonfahrt_Htmlsource += "[" + "\r\n";
                        Ballonfahrt_Htmlsource += "{type: \"spline\",showInLegend: true, name: \"IdealInput\", dataPoints: [" + "\r\n";
                        int index = 0;
                        foreach (Vector3 IdealInput in BallonfahrtMissiondata.GetSoleIdealInputinMission)
                        {
                            index++;
                            if (index == BallonfahrtMissiondata.GetSoleIdealInputinMission.Count)
                            {
                                Ballonfahrt_Htmlsource += "{ label: \"" + index.ToString() + "\", x: " + IdealInput.x.ToString() + ", y: " + (IdealInput.y).ToString() + "}" + "\r\n";
                            }
                            else
                            {
                                Ballonfahrt_Htmlsource += "{ label: \"" + index.ToString() + "\", x: " + IdealInput.x.ToString() + ", y: " + (IdealInput.y).ToString() + "}," + "\r\n";
                            }

                        }
                        Ballonfahrt_Htmlsource += "]}," + "\r\n";
                        Ballonfahrt_Htmlsource += "{type: \"spline\",showInLegend: true, name: \"RealInput\", dataPoints: [" + "\r\n";
                        index = 0;
                        foreach (Vector3 RealInput in BallonfahrtMissiondata.GetSoleRealInputinMission)
                        {
                            index++;
                            if (index == BallonfahrtMissiondata.GetSoleRealInputinMission.Count)
                            {
                                Ballonfahrt_Htmlsource += "{ label: \"" + index.ToString() + "\", x: " + RealInput.x.ToString() + ", y: " + (RealInput.y).ToString() + "}" + "\r\n";
                            }
                            else
                            {
                                Ballonfahrt_Htmlsource += "{ label: \"" + index.ToString() + "\", x: " + RealInput.x.ToString() + ", y: " + (RealInput.y).ToString() + "}," + "\r\n";
                            }

                        }
                        Ballonfahrt_Htmlsource += "]}" + "\r\n";


                        Ballonfahrt_Htmlsource += "]" + "\r\n";
                    }
                    else
                    {
                        Ballonfahrt_Htmlsource += "[" + "\r\n";
                        Ballonfahrt_Htmlsource += "{type: \"spline\",showInLegend: true, name: \"IdealInput\", dataPoints: [" + "\r\n";
                        int index = 0;
                        foreach (Vector3 IdealInput in BallonfahrtMissiondata.GetSoleIdealInputinMission)
                        {
                            index++;
                            if (index == BallonfahrtMissiondata.GetSoleIdealInputinMission.Count)
                            {
                                Ballonfahrt_Htmlsource += "{ label: \"" + index.ToString() + "\", x: " + IdealInput.x.ToString() + ", y: " + (IdealInput.y).ToString() + "}" + "\r\n";
                            }
                            else
                            {
                                Ballonfahrt_Htmlsource += "{ label: \"" + index.ToString() + "\", x: " + IdealInput.x.ToString() + ", y: " + (IdealInput.y).ToString() + "}," + "\r\n";
                            }

                        }
                        Ballonfahrt_Htmlsource += "]}," + "\r\n";
                        Ballonfahrt_Htmlsource += "{type: \"spline\",showInLegend: true, name: \"RealInput\", dataPoints: [" + "\r\n";
                        index = 0;
                        foreach (Vector3 RealInput in BallonfahrtMissiondata.GetSoleRealInputinMission)
                        {
                            index++;
                            if (index == BallonfahrtMissiondata.GetSoleRealInputinMission.Count)
                            {
                                Ballonfahrt_Htmlsource += "{ label: \"" + index.ToString() + "\", x: " + RealInput.x.ToString() + ", y: " + (RealInput.y).ToString() + "}" + "\r\n";
                            }
                            else
                            {
                                Ballonfahrt_Htmlsource += "{ label: \"" + index.ToString() + "\", x: " + RealInput.x.ToString() + ", y: " + (RealInput.y).ToString() + "}," + "\r\n";
                            }

                        }
                        Ballonfahrt_Htmlsource += "]}" + "\r\n";
                        Ballonfahrt_Htmlsource += "]," + "\r\n";
                    }


                }
                Ballonfahrt_Htmlsource += "]" + "\r\n";
                Ballonfahrt_Htmlsource += "//End of inserting data" + "\r\n";
            }
            return Ballonfahrt_Htmlsource;




        }
    }
}

